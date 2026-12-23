using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.TabsTestUtils;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/tabs_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TabsUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget Boilerplate(
        Widget? child = null,
        TextDirection textDirection = TextDirection.Ltr,
        ThemeData? theme = null,
        TabBarThemeData? tabBarTheme = null,
        bool? useMaterial3 = null) => new Theme(
        data: theme ?? new ThemeData(useMaterial3: useMaterial3, tabBarTheme: tabBarTheme),
        child: new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(textDirection: textDirection, child: new Material.Material(child: child))));

    private static Widget BuildFrame(
        List<string> tabs,
        string value,
        Key? tabBarKey = null,
        bool secondaryTabBar = false,
        bool isScrollable = false,
        Color? indicatorColor = null,
        TimeSpan? animationDuration = null,
        EdgeInsetsGeometry? padding = null,
        TextDirection textDirection = TextDirection.Ltr,
        TabAlignment? tabAlignment = null,
        TabBarThemeData? tabBarTheme = null,
        Decoration? indicator = null,
        bool? useMaterial3 = null)
    {
        if (secondaryTabBar)
        {
            return Boilerplate(
                useMaterial3: useMaterial3,
                tabBarTheme: tabBarTheme,
                textDirection: textDirection,
                child: new DefaultTabController(
                    animationDuration: animationDuration,
                    initialIndex: tabs.IndexOf(value),
                    length: tabs.Count,
                    child: TabBar.Secondary(
                        key: tabBarKey,
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        isScrollable: isScrollable,
                        indicatorColor: indicatorColor,
                        padding: padding,
                        tabAlignment: tabAlignment)));
        }

        return Boilerplate(
            useMaterial3: useMaterial3,
            tabBarTheme: tabBarTheme,
            textDirection: textDirection,
            child: new DefaultTabController(
                animationDuration: animationDuration,
                initialIndex: tabs.IndexOf(value),
                length: tabs.Count,
                child: new TabBar(
                    key: tabBarKey,
                    tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                    isScrollable: isScrollable,
                    indicatorColor: indicatorColor,
                    padding: padding,
                    tabAlignment: tabAlignment,
                    indicator: indicator)));
    }

    private static Widget BuildLeftRightApp(
        List<string> tabs,
        string value,
        bool automaticIndicatorColorAdjustment = true,
        ThemeData? themeData = null) => new MaterialApp(
        theme: themeData ?? new ThemeData(platform: TargetPlatform.Android),
        home: new DefaultTabController(
            initialIndex: tabs.IndexOf(value),
            length: tabs.Count,
            child: new Scaffold(
                appBar: new AppBar(
                    title: new Text("tabs"),
                    bottom: new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        automaticIndicatorColorAdjustment: automaticIndicatorColorAdjustment)),
                body: new TabBarView(
                    children: [
                        new Center(child: new Text("LEFT CHILD")),
                        new Center(child: new Text("RIGHT CHILD")),
                    ]))));

    [DebugOnlyFact(DisplayName = "indicatorPadding update test")]
    public void IndicatorPaddingUpdateTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regressing test for https://github.com/flutter/flutter/issues/108102
        var tab = new Tab(text: "A");
        var indicatorPadding = EdgeInsets.Only(left: 7.0, right: 7.0);

        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(tabs: [tab], indicatorPadding: indicatorPadding))));

        // Change the indicatorPadding
        tester.PumpWidget(
            Boilerplate(
                child: new DefaultTabController(
                    length: 1,
                    child: new TabBar(tabs: [tab], indicatorPadding: indicatorPadding + EdgeInsets.All(7.0)))),
            duration: TimeSpan.Zero,
            phase: EnginePhase.Build);

        Assert.True(tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>().Last).DebugNeedsPaint);
    }

    [Fact(DisplayName = "tab semantics role test")]
    public void TabSemanticsRoleTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regressing test for https://github.com/flutter/flutter/issues/169175
        // Creates an image semantics node with zero size.
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(tabs: [new Tab(icon: new Semantics(image: true, child: SizedBox.Shrink()))]))));
        Finds.OneWidget(Find.ByType<Tab>());
    }

    [Fact(DisplayName = "Tab sizing - icon")]
    public void TabSizingIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new Material.Material(child: new Tab(icon: new SizedBox(width: 10.0, height: 10.0))))));
        Assert.Equal(new Size(10.0, 46.0), tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "Tab sizing - child")]
    public void TabSizingChild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new Material.Material(child: new Tab(child: new SizedBox(width: 10.0, height: 10.0))))));
        Assert.Equal(new Size(10.0, 46.0), tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "Tab sizing - text")]
    public void TabSizingText()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(fontFamily: "FlutterTest");
        bool material3 = theme.UseMaterial3;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new Material.Material(child: new Tab(text: "x")))));
        Assert.Equal(
            "FlutterTest",
            tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).Text.Style!.FontFamily);
        Assert.Equal(material3 ? new Size(14.25, 46.0) : new Size(14.0, 46.0), tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "Tab sizing - icon and text")]
    public void TabSizingIconAndText()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(fontFamily: "FlutterTest");
        bool material3 = theme.UseMaterial3;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(
                child: new Material.Material(
                    child: new Tab(icon: new SizedBox(width: 10.0, height: 10.0), text: "x")))));
        Assert.Equal(
            "FlutterTest",
            tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).Text.Style!.FontFamily);
        Assert.Equal(material3 ? new Size(14.25, 72.0) : new Size(14.0, 72.0), tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "Tab sizing - icon, iconMargin and text")]
    public void TabSizingIconIconMarginAndText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(fontFamily: "FlutterTest"),
            home: new Center(
                child: new Material.Material(
                    child: new Tab(
                        icon: new SizedBox(width: 10.0, height: 10.0),
                        iconMargin: EdgeInsets.Symmetric(horizontal: 100.0),
                        text: "x")))));
        Assert.Equal(
            "FlutterTest",
            tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).Text.Style!.FontFamily);
        Assert.Equal(new Size(210.0, 72.0), tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "Tab sizing - icon and child")]
    public void TabSizingIconAndChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(fontFamily: "FlutterTest");
        bool material3 = theme.UseMaterial3;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(
                child: new Material.Material(
                    child: new Tab(icon: new SizedBox(width: 10.0, height: 10.0), child: new Text("x"))))));
        Assert.Equal(
            "FlutterTest",
            tester.RenderObject<RenderParagraph>(Find.ByType<RichText>()).Text.Style!.FontFamily);
        Assert.Equal(material3 ? new Size(14.25, 72.0) : new Size(14.0, 72.0), tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "Material2 - Default Tab iconMargin")]
    public void Material2DefaultTabIconMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Tab(icon: new Icon(Icons.House), text: "x"))));

        double GetIconMargin()
        {
            Rect iconRect = tester.GetRect(Find.ByIcon(Icons.House));
            Rect labelRect = tester.GetRect(Find.Text("x"));
            return labelRect.Top - iconRect.Bottom;
        }

        Assert.Equal(10, GetIconMargin());
    }

    [Fact(DisplayName = "Material3 - Default Tab iconMargin")]
    public void Material3DefaultTabIconMargin()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new Tab(icon: new Icon(Icons.House), text: "x"))));

        double GetIconMargin()
        {
            Rect iconRect = tester.GetRect(Find.ByIcon(Icons.House));
            Rect labelRect = tester.GetRect(Find.Text("x"));
            return labelRect.Top - iconRect.Bottom;
        }

        Assert.Equal(2, GetIconMargin());
    }

    [Fact(DisplayName = "Tab color - normal")]
    public void TabColorNormal()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(fontFamily: "FlutterTest");
        bool material3 = theme.UseMaterial3;
        Widget tabBar = new TabBar(
            tabs: [SizedBox.Shrink()],
            controller: CreateTabController(length: 1, vsync: new TestVSync()));
        tester.PumpWidget(new MaterialApp(theme: theme, home: new Material.Material(child: tabBar)));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.Line(
                color: material3 ? theme.ColorScheme.OutlineVariant : MaterialColors.Blue[500]));
    }

    [Fact(DisplayName = "Tab color - match")]
    public void TabColorMatch()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        bool material3 = theme.UseMaterial3;
        Widget tabBar = new TabBar(
            tabs: [SizedBox.Shrink()],
            controller: CreateTabController(length: 1, vsync: new TestVSync()));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(color: new Color(0xff2196f3), child: tabBar)));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.Line(color: material3 ? theme.ColorScheme.OutlineVariant : MaterialColors.White));
    }

    [Fact(DisplayName = "Tab color - transparency")]
    public void TabColorTransparency()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        bool material3 = theme.UseMaterial3;
        Widget tabBar = new TabBar(
            tabs: [SizedBox.Shrink()],
            controller: CreateTabController(length: 1, vsync: new TestVSync()));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(type: MaterialType.Transparency, child: tabBar)));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.Line(
                color: material3 ? theme.ColorScheme.OutlineVariant : MaterialColors.Blue[500]));
    }

    [Fact(DisplayName = "TabBar default selected/unselected label style (primary)")]
    public void TabBarDefaultSelectedUnselectedLabelStylePrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B", "C"];

        const string selectedValue = "A";
        const string unselectedValue = "C";
        tester.PumpWidget(BuildFrame(tabs: tabs, value: selectedValue, useMaterial3: theme.UseMaterial3));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));

        // Test selected label text style.
        RenderParagraph selectedLabel = GetTabText(tester, selectedValue);
        Assert.Equal("Roboto", selectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, selectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.Primary, selectedLabel.Text.Style!.Color);

        // Test unselected label text style.
        RenderParagraph unselectedLabel = GetTabText(tester, unselectedValue);
        Assert.Equal("Roboto", unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, unselectedLabel.Text.Style!.Color);
    }

    [Fact(DisplayName = "TabBar default selected/unselected label style (secondary)")]
    public void TabBarDefaultSelectedUnselectedLabelStyleSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B", "C"];

        const string selectedValue = "A";
        const string unselectedValue = "C";
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: selectedValue,
            secondaryTabBar: true,
            useMaterial3: theme.UseMaterial3));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));

        // Test selected label text style.
        RenderParagraph selectedLabel = GetTabText(tester, selectedValue);
        Assert.Equal("Roboto", selectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, selectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurface, selectedLabel.Text.Style!.Color);

        // Test unselected label text style.
        RenderParagraph unselectedLabel = GetTabText(tester, unselectedValue);
        Assert.Equal("Roboto", unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, unselectedLabel.Text.Style!.Color);
    }

    [Fact(DisplayName = "TabBar default tab indicator (primary)")]
    public void TabBarDefaultTabIndicatorPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];
        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);
        const double indicatorWeightLabel = 3.0;
        const double indicatorWeightTab = 2.0;

        Widget BuildTab(TabBarIndicatorSize? indicatorSize = null) => new MaterialApp(
            home: Boilerplate(
                theme: theme,
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(indicatorSize: indicatorSize, controller: controller, tabs: tabs))));

        // Test default tab indicator (TabBarIndicatorSize.label).
        tester.PumpWidget(BuildTab());

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        // Check tab indicator size and color.
        var rrect = RRect.FromLTRBAndCorners(
            64.75,
            tabBarBox.Size.Height - indicatorWeightLabel,
            135.25,
            tabBarBox.Size.Height,
            topLeft: Radius.Circular(3.0),
            topRight: Radius.Circular(3.0));
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.RRect(color: theme.ColorScheme.Primary, rrect: rrect));

        // Test default tab indicator (TabBarIndicatorSize.tab).
        tester.PumpWidget(BuildTab(indicatorSize: TabBarIndicatorSize.Tab));
        tester.PumpAndSettle();

        tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        double indicatorY = 48 - (indicatorWeightTab / 2.0);
        double indicatorLeft = indicatorWeightTab / 2.0;
        double indicatorRight = 200.0 - (indicatorWeightTab / 2.0);

        // Check tab indicator size and color.
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints
                // Divider.
                .Line(color: theme.ColorScheme.OutlineVariant)
                // Tab indicator.
                .Line(
                    color: theme.ColorScheme.Primary,
                    strokeWidth: indicatorWeightTab,
                    p1: new Offset(indicatorLeft, indicatorY),
                    p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "Material 3 primary tab indicator has a minimum width of 24dp")]
    public void Material3PrimaryTabIndicatorHasAMinimumWidthOf24dp()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "Medium", "Longer Tab"];
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "A", useMaterial3: true));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        RenderBox labelBox = tester.RenderObject<RenderBox>(Find.Text("A"));
        Assert.True(labelBox.Size.Width < 24.0);

        Offset labelCenter = tabBarBox.GlobalToLocal(labelBox.LocalToGlobal(labelBox.Size.Center(Offset.Zero)));
        var expectedIndicator = Rect.FromLTRB(
            labelCenter.Dx - 12.0,
            tabBarBox.Size.Height - 3.0,
            labelCenter.Dx + 12.0,
            tabBarBox.Size.Height);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                color: Theme.Of(tester.Element(Find.ByType<TabBar>())).ColorScheme.Primary,
                rrect: RRect.FromRectAndCorners(
                    expectedIndicator,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    [Fact(DisplayName = "TabBar default tab indicator (secondary)")]
    public void TabBarDefaultTabIndicatorSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];
        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);
        const double indicatorWeight = 2.0;

        // Test default tab indicator.
        tester.PumpWidget(new MaterialApp(
            home: Boilerplate(
                theme: theme,
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: TabBar.Secondary(controller: controller, tabs: tabs)))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        double indicatorY = 48 - (indicatorWeight / 2.0);
        double indicatorLeft = indicatorWeight / 2.0;
        double indicatorRight = 200.0 - (indicatorWeight / 2.0);

        // Check tab indicator size and color.
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints
                // Divider.
                .Line(color: theme.ColorScheme.OutlineVariant)
                // Tab indicator.
                .Line(
                    color: theme.ColorScheme.Primary,
                    strokeWidth: indicatorWeight,
                    p1: new Offset(indicatorLeft, indicatorY),
                    p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar default overlay (primary)")]
    public void TabBarDefaultOverlayPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B"];

        const string selectedValue = "A";
        const string unselectedValue = "B";
        tester.PumpWidget(BuildFrame(tabs: tabs, value: selectedValue, useMaterial3: theme.UseMaterial3));

        RenderObject OverlayColor() =>
            tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));

        gesture.Down(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect().Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));
        gesture.Up();
        tester.PumpAndSettle();

        gesture.MoveTo(tester.GetCenter(Find.Text(unselectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        gesture.MoveTo(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));

        gesture.Down(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect().Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "TabBar default overlay (secondary)")]
    public void TabBarDefaultOverlaySecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B"];

        const string selectedValue = "A";
        const string unselectedValue = "B";
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: selectedValue,
            secondaryTabBar: true,
            useMaterial3: theme.UseMaterial3));

        RenderObject OverlayColor() =>
            tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        gesture.Down(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect().Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.1)));
        gesture.Up();
        tester.PumpAndSettle();

        gesture.MoveTo(tester.GetCenter(Find.Text(unselectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        gesture.Down(tester.GetCenter(Find.Text(selectedValue)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints.Rect().Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.1)));
    }

    [Fact(DisplayName = "TabBar tap selects tab")]
    public void TabBarTapSelectsTab()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "C"));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("A")));
        Assert.NotNull(controller);
        Assert.Equal(2, controller.Index);
        Assert.Equal(2, controller.PreviousIndex);

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "C"));
        tester.Tap(Find.Text("B"));
        tester.Pump();
        Assert.True(controller.IndexIsChanging);
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the animation
        Assert.Equal(1, controller.Index);
        Assert.Equal(2, controller.PreviousIndex);
        Assert.False(controller.IndexIsChanging);

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "C"));
        tester.Tap(Find.Text("C"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(2, controller.Index);
        Assert.Equal(1, controller.PreviousIndex);

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "C"));
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, controller.Index);
        Assert.Equal(2, controller.PreviousIndex);
    }

    [Fact(DisplayName = "Scrollable TabBar tap selects tab")]
    public void ScrollableTabBarTapSelectsTab()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "C", isScrollable: true));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("A")));
        Assert.Equal(2, controller.Index);
        Assert.Equal(2, controller.PreviousIndex);

        tester.Tap(Find.Text("C"));
        tester.PumpAndSettle();
        Assert.Equal(2, controller.Index);

        tester.Tap(Find.Text("B"));
        tester.PumpAndSettle();
        Assert.Equal(1, controller.Index);

        tester.Tap(Find.Text("A"));
        tester.PumpAndSettle();
        Assert.Equal(0, controller.Index);
    }

    [Fact(DisplayName = "Material2 - Scrollable TabBar tap centers selected tab")]
    public void Material2ScrollableTabBarTapCentersSelectedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "AAAAAA",
            isScrollable: true,
            tabBarKey: tabBarKey,
            useMaterial3: false));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        Assert.Equal(800.0, tester.GetSize(Find.ByKey(tabBarKey)).Width);
        // The center of the FFFFFF item is to the right of the TabBar's center
        Assert.True(tester.GetCenter(Find.Text("FFFFFF")).Dx > 401.0);

        tester.Tap(Find.Text("FFFFFF"));
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Index);
        // The center of the FFFFFF item is now at the TabBar's center
        Assert.Equal(400.0, tester.GetCenter(Find.Text("FFFFFF")).Dx, 1.0);
    }

    [Fact(DisplayName = "Material3 - Scrollable TabBar tap centers selected tab")]
    public void Material3ScrollableTabBarTapCentersSelectedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "AAAAAA", isScrollable: true, tabBarKey: tabBarKey));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        Assert.Equal(800.0, tester.GetSize(Find.ByKey(tabBarKey)).Width);
        // The center of the FFFFFF item is to the right of the TabBar's center
        Assert.True(tester.GetCenter(Find.Text("FFFFFF")).Dx > 401.0);

        tester.Tap(Find.Text("FFFFFF"));
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Index);
        // The center of the FFFFFF item is now at the TabBar's center
        Assert.Equal(452.0, tester.GetCenter(Find.Text("FFFFFF")).Dx, 1.0);
    }

    [Fact(DisplayName = "Material2 - Scrollable TabBar, with padding, tap centers selected tab")]
    public void Material2ScrollableTabBarWithPaddingTapCentersSelectedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/112776
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        EdgeInsetsGeometry padding = EdgeInsets.Only(right: 30, left: 60);
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "AAAAAA",
            isScrollable: true,
            tabBarKey: tabBarKey,
            padding: padding,
            useMaterial3: false));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        Assert.Equal(800.0, tester.GetSize(Find.ByKey(tabBarKey)).Width);
        // The center of the FFFFFF item is to the right of the TabBar's center
        Assert.True(tester.GetCenter(Find.Text("FFFFFF")).Dx > 401.0);

        tester.Tap(Find.Text("FFFFFF"));
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Index);
        // The center of the FFFFFF item is now at the TabBar's center
        Assert.Equal(400.0, tester.GetCenter(Find.Text("FFFFFF")).Dx, 1.0);
    }

    [Fact(DisplayName = "Material3 - Scrollable TabBar, with padding, tap centers selected tab")]
    public void Material3ScrollableTabBarWithPaddingTapCentersSelectedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/112776
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        EdgeInsetsGeometry padding = EdgeInsets.Only(right: 30, left: 60);
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "AAAAAA",
            isScrollable: true,
            tabBarKey: tabBarKey,
            padding: padding));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        Assert.Equal(800.0, tester.GetSize(Find.ByKey(tabBarKey)).Width);
        // The center of the FFFFFF item is to the right of the TabBar's center
        Assert.True(tester.GetCenter(Find.Text("FFFFFF")).Dx > 401.0);

        tester.Tap(Find.Text("FFFFFF"));
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Index);
        // The center of the FFFFFF item is now at the TabBar's center
        Assert.Equal(452.0, tester.GetCenter(Find.Text("FFFFFF")).Dx, 1.0);
    }

    [Fact(
        DisplayName = "Material2 - Scrollable TabBar, with padding and TextDirection.rtl, tap centers selected "
            + "tab")]
    public void Material2ScrollableTabBarWithPaddingAndTextDirectionRtlTapCentersSelectedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/112776
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        EdgeInsetsGeometry padding = EdgeInsets.Only(right: 30, left: 60);
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "AAAAAA",
            isScrollable: true,
            tabBarKey: tabBarKey,
            padding: padding,
            textDirection: TextDirection.Rtl,
            useMaterial3: false));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        Assert.Equal(800.0, tester.GetSize(Find.ByKey(tabBarKey)).Width);
        // The center of the FFFFFF item is to the left of the TabBar's center
        Assert.True(tester.GetCenter(Find.Text("FFFFFF")).Dx < 401.0);

        tester.Tap(Find.Text("FFFFFF"));
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Index);
        // The center of the FFFFFF item is now at the TabBar's center
        Assert.Equal(400.0, tester.GetCenter(Find.Text("FFFFFF")).Dx, 1.0);
    }

    [Fact(
        DisplayName = "Material3 - Scrollable TabBar, with padding and TextDirection.rtl, tap centers selected "
            + "tab")]
    public void Material3ScrollableTabBarWithPaddingAndTextDirectionRtlTapCentersSelectedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/112776
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        EdgeInsetsGeometry padding = EdgeInsets.Only(right: 30, left: 60);
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "AAAAAA",
            isScrollable: true,
            tabBarKey: tabBarKey,
            padding: padding,
            textDirection: TextDirection.Rtl));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        Assert.Equal(800.0, tester.GetSize(Find.ByKey(tabBarKey)).Width);
        // The center of the FFFFFF item is to the left of the TabBar's center
        Assert.True(tester.GetCenter(Find.Text("FFFFFF")).Dx < 401.0);

        tester.Tap(Find.Text("FFFFFF"));
        tester.PumpAndSettle();
        Assert.Equal(5, controller.Index);
        // The center of the FFFFFF item is now at the TabBar's center
        Assert.Equal(348.0, tester.GetCenter(Find.Text("FFFFFF")).Dx, 1.0);
    }

    [Fact(DisplayName = "Material2 - TabBar can be scrolled independent of the selection")]
    public void Material2TabBarCanBeScrolledIndependentOfTheSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [
            "AAAA",
            "BBBB",
            "CCCC",
            "DDDD",
            "EEEE",
            "FFFF",
            "GGGG",
            "HHHH",
            "IIII",
            "JJJJ",
            "KKKK",
            "LLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "AAAA",
            isScrollable: true,
            tabBarKey: tabBarKey,
            useMaterial3: false));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        // Fling-scroll the TabBar to the left
        Assert.True(tester.GetCenter(Find.Text("HHHH")).Dx < 700.0);
        tester.Fling(Find.ByKey(tabBarKey), new Offset(-200.0, 0.0), 10000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.True(tester.GetCenter(Find.Text("HHHH")).Dx < 500.0);

        // Scrolling the TabBar doesn't change the selection
        Assert.Equal(0, controller.Index);
    }

    [Fact(DisplayName = "Material3 - TabBar can be scrolled independent of the selection")]
    public void Material3TabBarCanBeScrolledIndependentOfTheSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [
            "AAAA",
            "BBBB",
            "CCCC",
            "DDDD",
            "EEEE",
            "FFFF",
            "GGGG",
            "HHHH",
            "IIII",
            "JJJJ",
            "KKKK",
            "LLLL",
        ];
        var tabBarKey = new ValueKey<string>("TabBar");
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "AAAA", isScrollable: true, tabBarKey: tabBarKey));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAA")));
        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        // Fling-scroll the TabBar to the left
        Assert.True(tester.GetCenter(Find.Text("HHHH")).Dx < 720.0);
        tester.Fling(Find.ByKey(tabBarKey), new Offset(-200.0, 0.0), 10000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.True(tester.GetCenter(Find.Text("HHHH")).Dx < 500.0);

        // Scrolling the TabBar doesn't change the selection
        Assert.Equal(0, controller.Index);
    }

    [Fact(DisplayName = "TabBarView maintains state")]
    public void TabBarViewMaintainsState()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["AAAAAA", "BBBBBB", "CCCCCC", "DDDDDD", "EEEEEE"];
        string value = tabs[0];

        Widget BuildBuilder() => Boilerplate(
            child: new DefaultTabController(
                initialIndex: tabs.IndexOf(value),
                length: tabs.Count,
                child: new TabBarView(
                    children: tabs
                        .Select(Widget (string name) => new TabStateMarker(child: new Text(name)))
                        .ToList())));

        TabStateMarkerState FindStateMarkerState(string name) =>
            tester.State<TabStateMarkerState>(Find.WidgetWithText<TabStateMarker>(name, skipOffstage: false));

        tester.PumpWidget(BuildBuilder());
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("AAAAAA")));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text(tabs[0])), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(-600.0, 0.0));
        tester.Pump();
        Assert.Equal(tabs[0], value);
        FindStateMarkerState(tabs[1]).Marker = "marked";
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        value = tabs[controller.Index];
        Assert.Equal(tabs[1], value);
        tester.PumpWidget(BuildBuilder());
        Assert.Equal("marked", FindStateMarkerState(tabs[1]).Marker);

        // Move to the third tab.
        gesture = tester.StartGesture(tester.GetCenter(Find.Text(tabs[1])), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(-600.0, 0.0));
        gesture.Up();
        tester.Pump();
        Assert.Equal("marked", FindStateMarkerState(tabs[1]).Marker);
        tester.Pump(TimeSpan.FromSeconds(1));
        value = tabs[controller.Index];
        Assert.Equal(tabs[2], value);
        tester.PumpWidget(BuildBuilder());

        // The state is now gone.
        Finds.Nothing(Find.Text(tabs[1]));

        // Move back to the second tab.
        gesture = tester.StartGesture(tester.GetCenter(Find.Text(tabs[2])), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(600.0, 0.0));
        tester.Pump();
        TabStateMarkerState markerState = FindStateMarkerState(tabs[1]);
        Assert.Null(markerState.Marker);
        markerState.Marker = "marked";
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        value = tabs[controller.Index];
        Assert.Equal(tabs[1], value);
        tester.PumpWidget(BuildBuilder());
        Assert.Equal("marked", FindStateMarkerState(tabs[1]).Marker);
    }

    [Fact(DisplayName = "TabBar left/right fling")]
    public void TabBarLeftRightFling()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["LEFT", "RIGHT"];

        tester.PumpWidget(BuildLeftRightApp(tabs: tabs, value: "LEFT"));
        Finds.OneWidget(Find.Text("LEFT"));
        Finds.OneWidget(Find.Text("RIGHT"));
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));

        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("LEFT")));
        Assert.Equal(0, controller.Index);

        // Fling to the left, switch from the 'LEFT' tab to the 'RIGHT'
        Offset flingStart = tester.GetCenter(Find.Text("LEFT CHILD"));
        tester.FlingFrom(flingStart, new Offset(-200.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        Assert.Equal(1, controller.Index);
        Finds.Nothing(Find.Text("LEFT CHILD"));
        Finds.OneWidget(Find.Text("RIGHT CHILD"));

        // Fling to the right, switch back to the 'LEFT' tab
        flingStart = tester.GetCenter(Find.Text("RIGHT CHILD"));
        tester.FlingFrom(flingStart, new Offset(200.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));
    }

    [Fact(DisplayName = "TabBar left/right fling reverse (1)")]
    public void TabBarLeftRightFlingReverse1()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["LEFT", "RIGHT"];

        tester.PumpWidget(BuildLeftRightApp(tabs: tabs, value: "LEFT"));
        Finds.OneWidget(Find.Text("LEFT"));
        Finds.OneWidget(Find.Text("RIGHT"));
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));

        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("LEFT")));
        Assert.Equal(0, controller.Index);

        Offset flingStart = tester.GetCenter(Find.Text("LEFT CHILD"));
        tester.FlingFrom(flingStart, new Offset(200.0, 0.0), 10000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));
    }

    [Fact(DisplayName = "TabBar left/right fling reverse (2)")]
    public void TabBarLeftRightFlingReverse2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["LEFT", "RIGHT"];

        tester.PumpWidget(BuildLeftRightApp(tabs: tabs, value: "LEFT"));
        Finds.OneWidget(Find.Text("LEFT"));
        Finds.OneWidget(Find.Text("RIGHT"));
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));

        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("LEFT")));
        Assert.Equal(0, controller.Index);

        Offset flingStart = tester.GetCenter(Find.Text("LEFT CHILD"));
        tester.FlingFrom(flingStart, new Offset(-200.0, 0.0), 10000.0);
        tester.Pump();
        // this is similar to a test above, but that one does many more pumps
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.Equal(1, controller.Index);
        Finds.Nothing(Find.Text("LEFT CHILD"));
        Finds.OneWidget(Find.Text("RIGHT CHILD"));
    }

    // A regression test for https://github.com/flutter/flutter/issues/5095
    [Fact(DisplayName = "TabBar left/right fling reverse (2)")]
    public void TabBarLeftRightFlingReverse22()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["LEFT", "RIGHT"];

        tester.PumpWidget(BuildLeftRightApp(tabs: tabs, value: "LEFT"));
        Finds.OneWidget(Find.Text("LEFT"));
        Finds.OneWidget(Find.Text("RIGHT"));
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));

        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("LEFT")));
        Assert.Equal(0, controller.Index);

        Offset flingStart = tester.GetCenter(Find.Text("LEFT CHILD"));
        TestGesture gesture = tester.StartGesture(flingStart, PointerDeviceKind.Touch);
        for (int index = 0; index > 50; index += 1)
        {
            gesture.MoveBy(new Offset(-10.0, 0.0));
            tester.Pump(TimeSpan.FromMilliseconds(1));
        }

        // End the fling by reversing direction. This should cause not cause
        // a change to the selected tab, everything should just settle back to
        // where it started.
        for (int index = 0; index > 50; index += 1)
        {
            gesture.MoveBy(new Offset(10.0, 0.0));
            tester.Pump(TimeSpan.FromMilliseconds(1));
        }

        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));
    }

    // A regression test for https://github.com/flutter/flutter/pull/88878.
    [Fact(DisplayName = "TabController notifies the index to change when left flinging")]
    public void TabControllerNotifiesTheIndexToChangeWhenLeftFlinging()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = null!;

        Widget BuildTabControllerFrame(BuildContext context, TabController controller)
        {
            tabController = controller;
            return new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.IOS),
                home: new Scaffold(
                    appBar: new AppBar(
                        title: new Text("tabs"),
                        bottom: new TabBar(
                            controller: controller,
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())),
                    body: new TabBarView(
                        controller: controller,
                        children: [
                            new Center(child: new Text("CHILD A")),
                            new Center(child: new Text("CHILD B")),
                            new Center(child: new Text("CHILD C")),
                        ])));
        }

        tester.PumpWidget(new TabControllerFrame(
            builder: BuildTabControllerFrame,
            length: tabs.Count,
            initialIndex: tabs.IndexOf("C")));
        Assert.Equal(tabs.IndexOf("C"), tabController.Index);

        tabController.AddListener(() =>
        {
            int indexOfB = tabs.IndexOf("B");
            Assert.Equal(indexOfB, tabController.Index);
        });
        Offset flingStart = tester.GetCenter(Find.Text("CHILD C"));
        tester.FlingFrom(flingStart, new Offset(600, 0.0), 10000.0);
        tester.PumpAndSettle();
    }

    // A regression test for https://github.com/flutter/flutter/issues/7133
    [Fact(DisplayName = "TabBar fling velocity")]
    public void TabBarFlingVelocity()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [
            "AAAAAA",
            "BBBBBB",
            "CCCCCC",
            "DDDDDD",
            "EEEEEE",
            "FFFFFF",
            "GGGGGG",
            "HHHHHH",
            "IIIIII",
            "JJJJJJ",
            "KKKKKK",
            "LLLLLL",
        ];
        int index = 0;

        tester.PumpWidget(new MaterialApp(
            home: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    width: 300.0,
                    height: 200.0,
                    child: new DefaultTabController(
                        length: tabs.Count,
                        child: new Scaffold(
                            appBar: new AppBar(
                                title: new Text("tabs"),
                                bottom: new TabBar(
                                    isScrollable: true,
                                    tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())),
                            body: new TabBarView(
                                children: tabs.Select(Widget (string name) => new Text($"{index++}")).ToList())))))));

        // After a small slow fling to the left, we expect the second item to still be visible.
        tester.Fling(Find.Text("AAAAAA"), new Offset(-25.0, 0.0), 100.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        RenderBox box = tester.RenderObject<RenderBox>(Find.Text("BBBBBB"));
        Assert.True(box.LocalToGlobal(Offset.Zero).Dx > 0.0);
    }

    [Fact(DisplayName = "TabController change notification")]
    public void TabControllerChangeNotification()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["LEFT", "RIGHT"];

        tester.PumpWidget(BuildLeftRightApp(tabs: tabs, value: "LEFT"));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("LEFT")));

        Assert.NotNull(controller);
        Assert.Equal(0, controller.Index);

        string value = null!;
        controller.AddListener(() => value = tabs[controller.Index]);

        tester.Tap(Find.Text("RIGHT"));
        tester.PumpAndSettle();
        Assert.Equal("RIGHT", value);

        tester.Tap(Find.Text("LEFT"));
        tester.PumpAndSettle();
        Assert.Equal("LEFT", value);

        Offset leftFlingStart = tester.GetCenter(Find.Text("LEFT CHILD"));
        tester.FlingFrom(leftFlingStart, new Offset(-200.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        Assert.Equal("RIGHT", value);

        Offset rightFlingStart = tester.GetCenter(Find.Text("RIGHT CHILD"));
        tester.FlingFrom(rightFlingStart, new Offset(200.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        Assert.Equal("LEFT", value);
    }

    [Fact(DisplayName = "Explicit TabController")]
    public void ExplicitTabController()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["LEFT", "RIGHT"];
        TabController tabController = null!;

        Widget BuildTabControllerFrame(BuildContext context, TabController controller)
        {
            tabController = controller;
            return new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android),
                home: new Scaffold(
                    appBar: new AppBar(
                        title: new Text("tabs"),
                        bottom: new TabBar(
                            controller: controller,
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())),
                    body: new TabBarView(
                        controller: controller,
                        children: [
                            new Center(child: new Text("LEFT CHILD")),
                            new Center(child: new Text("RIGHT CHILD")),
                        ])));
        }

        tester.PumpWidget(new TabControllerFrame(
            builder: BuildTabControllerFrame,
            length: tabs.Count,
            initialIndex: 1));

        Finds.OneWidget(Find.Text("LEFT"));
        Finds.OneWidget(Find.Text("RIGHT"));
        Finds.Nothing(Find.Text("LEFT CHILD"));
        Finds.OneWidget(Find.Text("RIGHT CHILD"));
        Assert.Equal(1, tabController.Index);
        Assert.Equal(1, tabController.PreviousIndex);
        Assert.False(tabController.IndexIsChanging);
        Assert.Equal(1.0, tabController.Animation!.Value);
        Assert.Equal(AnimationStatus.Forward, tabController.Animation!.Status);

        tabController.Index = 0;
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.Text("LEFT CHILD"));
        Finds.Nothing(Find.Text("RIGHT CHILD"));

        tabController.Index = 1;
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.Nothing(Find.Text("LEFT CHILD"));
        Finds.OneWidget(Find.Text("RIGHT CHILD"));
    }

    [Fact(DisplayName = "TabController listener resets index")]
    public void TabControllerListenerResetsIndex()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for the scenario brought up here
        // https://github.com/flutter/flutter/pull/7387#pullrequestreview-15630946
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = null!;

        Widget BuildTabControllerFrame(BuildContext context, TabController controller)
        {
            tabController = controller;
            return new MaterialApp(
                theme: new ThemeData(platform: TargetPlatform.Android),
                home: new Scaffold(
                    appBar: new AppBar(
                        title: new Text("tabs"),
                        bottom: new TabBar(
                            controller: controller,
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())),
                    body: new TabBarView(
                        controller: controller,
                        children: [
                            new Center(child: new Text("CHILD A")),
                            new Center(child: new Text("CHILD B")),
                            new Center(child: new Text("CHILD C")),
                        ])));
        }

        tester.PumpWidget(new TabControllerFrame(builder: BuildTabControllerFrame, length: tabs.Count));

        tabController.Animation!.AddListener(() =>
        {
            if (tabController.Animation!.Status == AnimationStatus.Forward)
            {
                tabController.Index = 2;
            }

            Assert.True(tabController.IndexIsChanging);
        });

        Assert.Equal(0, tabController.Index);
        Assert.False(tabController.IndexIsChanging);

        tabController.AnimateTo(1, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(300));

        Assert.Equal(2, tabController.Index);
        Assert.False(tabController.IndexIsChanging);
    }

    [Fact(DisplayName = "TabBar unselectedLabelColor control test")]
    public void TabBarUnselectedLabelColorControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 2);

        Color firstColor = null!;
        Color secondColor = null!;

        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                controller: controller,
                labelColor: MaterialColors.Green[500],
                unselectedLabelColor: MaterialColors.Blue[500],
                tabs: [
                    new Builder(builder: context =>
                    {
                        firstColor = IconTheme.Of(context).Color!;
                        return new Text("First");
                    }),
                    new Builder(builder: context =>
                    {
                        secondColor = IconTheme.Of(context).Color!;
                        return new Text("Second");
                    }),
                ])));

        Assert.Equal(MaterialColors.Green[500], firstColor);
        Assert.Equal(MaterialColors.Blue[500], secondColor);
    }

    [Fact(DisplayName = "TabBarView page left and right test")]
    public void TabBarViewPageLeftAndRightTest()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 2);

        tester.PumpWidget(Boilerplate(
            child: new TabBarView(controller: controller, children: [new Text("First"), new Text("Second")])));

        Assert.Equal(0, controller.Index);

        TestGesture gesture = tester.StartGesture(new Offset(100.0, 100.0), PointerDeviceKind.Touch);
        Assert.Equal(0, controller.Index);

        // Drag to the left and right, by less than the TabBarView's width.
        // The selected index (controller.index) should not change.
        gesture.MoveBy(new Offset(-100.0, 0.0));
        gesture.MoveBy(new Offset(100.0, 0.0));
        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("First"));
        Finds.Nothing(Find.Text("Second"));

        // Drag more than the TabBarView's width to the right. This forces
        // the selected index to change to 1.
        gesture.MoveBy(new Offset(-500.0, 0.0));
        gesture.Up();
        tester.Pump(); // start the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.Equal(1, controller.Index);
        Finds.Nothing(Find.Text("First"));
        Finds.OneWidget(Find.Text("Second"));

        gesture = tester.StartGesture(new Offset(100.0, 100.0), PointerDeviceKind.Touch);
        Assert.Equal(1, controller.Index);

        // Drag to the left and right, by less than the TabBarView's width.
        // The selected index (controller.index) should not change.
        gesture.MoveBy(new Offset(-100.0, 0.0));
        gesture.MoveBy(new Offset(100.0, 0.0));
        Assert.Equal(1, controller.Index);
        Finds.Nothing(Find.Text("First"));
        Finds.OneWidget(Find.Text("Second"));

        // Drag more than the TabBarView's width to the left. This forces
        // the selected index to change back to 0.
        gesture.MoveBy(new Offset(500.0, 0.0));
        gesture.Up();
        tester.Pump(); // start the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("First"));
        Finds.Nothing(Find.Text("Second"));
    }

    [Fact(DisplayName = "TabBar animationDuration sets indicator animation duration")]
    public void TabBarAnimationDurationSetsIndicatorAnimationDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        var animationDuration = TimeSpan.FromMilliseconds(100);
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", animationDuration: animationDuration));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("A")));

        tester.Tap(Find.Text("A"));
        tester.Pump();
        Assert.True(controller.IndexIsChanging);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.Pump(animationDuration);
        Assert.Equal(0, controller.Index);
        Assert.Equal(1, controller.PreviousIndex);
        Assert.False(controller.IndexIsChanging);

        //Test when index diff is greater than 1
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", animationDuration: animationDuration));
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.True(controller.IndexIsChanging);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.Pump(animationDuration);
        Assert.Equal(2, controller.Index);
        Assert.Equal(0, controller.PreviousIndex);
        Assert.False(controller.IndexIsChanging);
    }

    [Fact(DisplayName = "ensureVisible does not move TabViews")]
    public void EnsureVisibleDoesNotMoveTabViews()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TabController(length: 3, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TabBarView(
                controller: controller,
                children: [
                    .. Enumerable.Range(0, 3).Select(
                        pageIndex => new ListView(
                            key: new ValueKey<string>($"list_{pageIndex}"),
                            children: [
                                .. Enumerable.Range(0, 100).Select(
                                    listIndex => new Row(
                                        children: [
                                            new Container(
                                                key: new ValueKey<string>($"{pageIndex}_{listIndex}_0"),
                                                color: MaterialColors.Red,
                                                width: 200,
                                                height: 10),
                                            new Container(
                                                key: new ValueKey<string>($"{pageIndex}_{listIndex}_1"),
                                                color: MaterialColors.Blue,
                                                width: 200,
                                                height: 10),
                                            new Container(
                                                key: new ValueKey<string>($"{pageIndex}_{listIndex}_2"),
                                                color: MaterialColors.Green,
                                                width: 200,
                                                height: 10),
                                        ])),
                            ])),
                ])));

        Finder targetMidRightPage0 = Find.ByKey(new ValueKey<string>("0_25_2"));
        Finder targetMidRightPage1 = Find.ByKey(new ValueKey<string>("1_25_2"));
        Finder targetMidLeftPage1 = Find.ByKey(new ValueKey<string>("1_25_0"));

        Finds.OneWidget(Find.ByKey(new ValueKey<string>("list_0")));
        Finds.Nothing(Find.ByKey(new ValueKey<string>("list_1")));
        Finds.OneWidget(targetMidRightPage0);
        Finds.Nothing(targetMidRightPage1);
        Finds.Nothing(targetMidLeftPage1);

        tester.EnsureVisible(targetMidRightPage0);
        tester.PumpAndSettle();
        Finds.OneWidget(targetMidRightPage0);
        Finds.Nothing(targetMidRightPage1);
        Finds.Nothing(targetMidLeftPage1);

        controller.Index = 1;
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByKey(new ValueKey<string>("list_0")));
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("list_1")));
        tester.EnsureVisible(targetMidRightPage1);
        tester.PumpAndSettle();

        Finds.Nothing(targetMidRightPage0);
        Finds.OneWidget(targetMidRightPage1);
        Finds.OneWidget(targetMidLeftPage1);

        tester.EnsureVisible(targetMidLeftPage1);
        tester.PumpAndSettle();

        Finds.Nothing(targetMidRightPage0);
        Finds.OneWidget(targetMidRightPage1);
        Finds.OneWidget(targetMidLeftPage1);
    }

    [Fact(DisplayName = "TabBarView controller sets animation duration")]
    public void TabBarViewControllerSetsAnimationDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        var animationDuration = TimeSpan.FromMilliseconds(100);
        List<string> tabs = ["A", "B", "C"];

        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            initialIndex: 1,
            length: tabs.Count,
            animationDuration: animationDuration);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(1, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(400, position.Pixels);
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.Equal(400, position.Pixels);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.Pump(animationDuration);
        Assert.Equal(800, position.Pixels);
    }

    [Fact(DisplayName = "TabBarView animation can be interrupted")]
    public void TabBarViewAnimationCanBeInterrupted()
    {
        using FrameworkDartTester tester = CreateTester();
        var animationDuration = TimeSpan.FromSeconds(2);
        List<string> tabs = ["A", "B", "C"];

        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            animationDuration: animationDuration);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(0, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        Assert.Equal(0.0, position.Pixels);

        tester.Tap(Find.Text("C"));
        tester.Pump(TimeSpan.FromMilliseconds(10)); // TODO(bleroux): find why this is needed.

        // Runs the animation for half of the animation duration.
        tester.Pump(TimeSpan.FromSeconds(1));

        // The position should be between page 1 and page 2.
        Assert.True(position.Pixels > 400.0);
        Assert.True(position.Pixels < 800.0);

        // Switch to another tab before the end of the animation.
        tester.Tap(Find.Text("A"));
        tester.Pump(TimeSpan.FromMilliseconds(10)); // TODO(bleroux): find why this is needed.
        tester.Pump(animationDuration);
        Assert.Equal(0.0, position.Pixels);

        tester.PumpAndSettle(); // Finish the animation.
    }

    [Fact(DisplayName = "TabBarView viewportFraction sets PageView viewport fraction")]
    public void TabBarViewViewportFractionSetsPageViewViewportFraction()
    {
        using FrameworkDartTester tester = CreateTester();
        var animationDuration = TimeSpan.FromMilliseconds(100);
        List<string> tabs = ["A", "B", "C"];

        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            initialIndex: 1,
            length: tabs.Count,
            animationDuration: animationDuration);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            viewportFraction: 0.8,
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(1, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;

        // The TabView was initialized with viewportFraction as 0.8
        // So it's expected the PageView inside would obtain the same viewportFraction
        Assert.Equal(0.8, pageController.ViewportFraction);
    }

    [Fact(DisplayName = "TabBarView viewportFraction is 1 by default")]
    public void TabBarViewViewportFractionIs1ByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var animationDuration = TimeSpan.FromMilliseconds(100);
        List<string> tabs = ["A", "B", "C"];

        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            initialIndex: 1,
            length: tabs.Count,
            animationDuration: animationDuration);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(1, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;

        // The TabView was initialized with default viewportFraction
        // So it's expected the PageView inside would obtain the value 1
        Assert.Equal(1, pageController.ViewportFraction);
    }

    [Fact(DisplayName = "TabBarView viewportFraction can be updated")]
    public void TabBarViewViewportFractionCanBeUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/135557.
        List<string> tabs = ["A", "B", "C"];
        TabController? controller = null;

        Widget BuildFrame(double viewportFraction)
        {
            controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count, initialIndex: 1);
            return Boilerplate(
                child: new Column(
                    children: [
                        new TabBar(
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                            controller: controller),
                        SizedBox.Square(
                            dimension: 400.0,
                            child: new TabBarView(
                                viewportFraction: viewportFraction,
                                controller: controller,
                                children: [
                                    new Center(child: new Text("0")),
                                    new Center(child: new Text("1")),
                                    new Center(child: new Text("2")),
                                ])),
                    ]));
        }

        tester.PumpWidget(BuildFrame(0.8));
        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        Assert.Equal(0.8, pageController.ViewportFraction);

        // Rebuild with a different viewport fraction.
        tester.PumpWidget(BuildFrame(0.5));
        pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        pageController = pageView.Controller!;
        Assert.Equal(0.5, pageController.ViewportFraction);
    }

    [Fact(DisplayName = "TabBarView has clipBehavior Clip.hardEdge by default")]
    public void TabBarViewHasClipBehaviorClipHardEdgeByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [new Text("First"), new Text("Second")];

        Widget BuildBuilder() =>
            Boilerplate(child: new DefaultTabController(length: tabs.Count, child: new TabBarView(children: tabs)));

        tester.PumpWidget(BuildBuilder());
        TabBarView tabBarView = tester.Widget<TabBarView>(Find.ByType<TabBarView>());
        Assert.Equal(Clip.HardEdge, tabBarView.ClipBehavior);
    }

    [Fact(DisplayName = "TabBarView sets clipBehavior correctly")]
    public void TabBarViewSetsClipBehaviorCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [new Text("First"), new Text("Second")];

        Widget BuildBuilder() => Boilerplate(
            child: new DefaultTabController(
                length: tabs.Count,
                child: new TabBarView(clipBehavior: Clip.None, children: tabs)));

        tester.PumpWidget(BuildBuilder());
        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        Assert.Equal(Clip.None, pageView.ClipBehavior);
    }

    [Fact(DisplayName = "TabBar tap skips indicator animation when disabled in controller")]
    public void TabBarTapSkipsIndicatorAnimationWhenDisabledInController()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];

        var indicatorColor = new Color(0xFFFF0000);
        tester.PumpWidget(BuildFrame(
            useMaterial3: false,
            tabs: tabs,
            value: "A",
            indicatorColor: indicatorColor,
            animationDuration: TimeSpan.Zero));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<TabBar>());
        var canvas = new TabIndicatorRecordingCanvas(indicatorColor);
        var context = new TestRecordingPaintingContext(canvas);

        box.Paint(context, Offset.Zero);
        Rect indicatorRect0 = canvas.IndicatorRect;
        Assert.Equal(0.0, indicatorRect0.Left);
        Assert.Equal(400.0, indicatorRect0.Width);
        Assert.Equal(2.0, indicatorRect0.Height);

        tester.Tap(Find.Text("B"));
        tester.Pump();
        box.Paint(context, Offset.Zero);
        Rect indicatorRect2 = canvas.IndicatorRect;
        Assert.Equal(400.0, indicatorRect2.Left);
        Assert.Equal(400.0, indicatorRect2.Width);
        Assert.Equal(2.0, indicatorRect2.Height);
    }

    [Fact(DisplayName = "TabBar tap changes index instantly when animation is disabled in controller")]
    public void TabBarTapChangesIndexInstantlyWhenAnimationIsDisabledInController()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", animationDuration: TimeSpan.Zero));
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("A")));

        tester.Tap(Find.Text("A"));
        tester.Pump();
        Assert.Equal(0, controller.Index);
        Assert.Equal(1, controller.PreviousIndex);
        Assert.False(controller.IndexIsChanging);

        //Test when index diff is greater than 1
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", animationDuration: TimeSpan.Zero));
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.Equal(2, controller.Index);
        Assert.Equal(0, controller.PreviousIndex);
        Assert.False(controller.IndexIsChanging);
    }

    [Fact(DisplayName = "Scrollable TabBar does not have overscroll indicator")]
    public void ScrollableTabBarDoesNotHaveOverscrollIndicator()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "A", isScrollable: true));
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
    }

    [Fact(DisplayName = "TabBar should not throw when animation is disabled in controller")]
    public void TabBarShouldNotThrowWhenAnimationIsDisabledInController()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/102600
        List<string> tabs = ["A"];

        Widget BuildWithTabBarView() => Boilerplate(
            child: new DefaultTabController(
                animationDuration: TimeSpan.Zero,
                length: tabs.Count,
                child: new Column(
                    children: [
                        new TabBar(
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                            isScrollable: true),
                        new Flexible(
                            child: new TabBarView(
                                children: [
                                    .. Enumerable.Range(0, tabs.Count).Select(index => new Text($"Tab {index}")),
                                ])),
                    ])));

        tester.PumpWidget(BuildWithTabBarView());
        TabController controller = DefaultTabController.Of(tester.Element(Find.Text("A")));
        Assert.Equal(0, controller.Index);

        tabs.Add("B");
        tester.PumpWidget(BuildWithTabBarView());
        tabs.Add("C");
        tester.PumpWidget(BuildWithTabBarView());
        tester.Tap(Find.Text("C"));
        tester.PumpAndSettle();
        controller = DefaultTabController.Of(tester.Element(Find.Text("A")));
        Assert.Equal(2, controller.Index);

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TabBarView skips animation when disabled in controller")]
    public void TabBarViewSkipsAnimationWhenDisabledInController()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            initialIndex: 1,
            length: tabs.Count,
            animationDuration: TimeSpan.Zero);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(1, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(400, position.Pixels);
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.Equal(800, position.Pixels);
    }

    [Fact(DisplayName = "TabBarView skips animation when disabled in controller - skip tabs")]
    public void TabBarViewSkipsAnimationWhenDisabledInControllerSkipTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            animationDuration: TimeSpan.Zero);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(0, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(0, position.Pixels);
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.Equal(800, position.Pixels);
    }

    [Fact(DisplayName = "TabBarView skips animation when disabled in controller - skip tabs twice")]
    public void TabBarViewSkipsAnimationWhenDisabledInControllerSkipTabsTwice()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/110970
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            animationDuration: TimeSpan.Zero);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(0, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(0, position.Pixels);
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.Equal(800, position.Pixels);

        tester.Tap(Find.Text("A"));
        tester.Pump();
        Assert.Equal(0, position.Pixels);
    }

    [Fact(
        DisplayName = "TabBarView skips animation when disabled in controller - skip tabs followed by single "
            + "tab navigation")]
    public void TabBarViewSkipsAnimationWhenDisabledInControllerSkipTabsFollowedBySingleTabNavigation()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/110970
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            animationDuration: TimeSpan.Zero);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        Assert.Equal(0, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(0, position.Pixels);
        tester.Tap(Find.Text("C"));
        tester.Pump();
        Assert.Equal(800, position.Pixels);

        tester.Tap(Find.Text("B"));
        tester.Pump();
        Assert.Equal(400, position.Pixels);

        tester.Tap(Find.Text("A"));
        tester.Pump();
        Assert.Equal(0, position.Pixels);
    }

    [Fact(DisplayName = "TabBarView skips animation when disabled in controller - two tabs")]
    public void TabBarViewSkipsAnimationWhenDisabledInControllerTwoTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];
        TabController tabController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            animationDuration: TimeSpan.Zero);
        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [new Center(child: new Text("0")), new Center(child: new Text("1"))])),
                ])));

        Assert.Equal(0, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(0, position.Pixels);
        tester.Tap(Find.Text("B"));
        tester.Pump();
        Assert.Equal(400, position.Pixels);
    }

    [Fact(DisplayName = "TabBar tap animates the selection indicator")]
    public void TabBarTapAnimatesTheSelectionIndicator()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/7479
        List<string> tabs = ["A", "B"];

        var indicatorColor = new Color(0xFFFF0000);
        tester.PumpWidget(BuildFrame(useMaterial3: false, tabs: tabs, value: "A", indicatorColor: indicatorColor));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<TabBar>());
        var canvas = new TabIndicatorRecordingCanvas(indicatorColor);
        var context = new TestRecordingPaintingContext(canvas);

        box.Paint(context, Offset.Zero);
        Rect indicatorRect0 = canvas.IndicatorRect;
        Assert.Equal(0.0, indicatorRect0.Left);
        Assert.Equal(400.0, indicatorRect0.Width);
        Assert.Equal(2.0, indicatorRect0.Height);

        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        box.Paint(context, Offset.Zero);
        Rect indicatorRect1 = canvas.IndicatorRect;
        Assert.True(indicatorRect1.Left > indicatorRect0.Left);
        Assert.True(indicatorRect1.Right < 800.0);
        Assert.Equal(2.0, indicatorRect1.Height);

        tester.Pump(TimeSpan.FromMilliseconds(300));
        box.Paint(context, Offset.Zero);
        Rect indicatorRect2 = canvas.IndicatorRect;
        Assert.Equal(400.0, indicatorRect2.Left);
        Assert.Equal(400.0, indicatorRect2.Width);
        Assert.Equal(2.0, indicatorRect2.Height);
    }

    [Fact(DisplayName = "TabBarView child disposed during animation")]
    public void TabBarViewChildDisposedDuringAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for this patch:
        // https://github.com/flutter/flutter/pull/9015
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 2);

        Widget BuildFrame() => Boilerplate(
            child: new TabBar(key: new UniqueKey(), controller: controller, tabs: [new Text("A"), new Text("B")]));

        tester.PumpWidget(BuildFrame());

        // The original TabBar will be disposed. The controller should no
        // longer have any listeners from the original TabBar.
        tester.PumpWidget(BuildFrame());

        controller.Index = 1;
        tester.Pump(TimeSpan.FromMilliseconds(300));
    }

    private Widget BuildFrameWithMarker(List<string> log, string marker) => new MaterialApp(
        home: new DefaultTabController(
            animationDuration: TimeSpan.FromSeconds(1),
            length: 3,
            child: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(tabs: [new Tab(text: "A"), new Tab(text: "B"), new Tab(text: "C")]),
                    title: new Text("Tabs Test")),
                body: new TabBarView(
                    children: [
                        new TabBody(index: 0, log: log, marker: marker),
                        new TabBody(index: 1, log: log, marker: marker),
                        new TabBody(index: 2, log: log, marker: marker),
                    ]))));

    [Fact(
        DisplayName = "TabBarView children updated TabBarView children can be updated during animation to an "
            + "adjacent tab")]
    public void TabBarViewChildrenUpdatedTabBarViewChildrenCanBeUpdatedDuringAnimationToAnAdjacentTab()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/107399
        List<string> log = [];

        const string initialMarker = "before";
        tester.PumpWidget(BuildFrameWithMarker(log, initialMarker));
        Assert.Equal(new string[] { "init: 0" }, log);
        Finds.OneWidget(Find.Text($"0-{initialMarker}"));

        // Select the second tab and wait until the transition starts
        tester.Tap(Find.Text("B"));
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // Check that both TabBody's are instantiated while the transition is animating
        tester.Pump(TimeSpan.FromMilliseconds(400));
        Assert.Equal(new string[] { "init: 0", "init: 1" }, log);

        // Update the TabBody's states while the transition is animating
        const string updatedMarker = "after";
        tester.PumpWidget(BuildFrameWithMarker(log, updatedMarker));

        // Wait until the transition ends
        tester.PumpAndSettle();

        // The TabBody state of the second TabBar should have been updated
        Finds.Nothing(Find.Text($"1-{initialMarker}"));
        Finds.OneWidget(Find.Text($"1-{updatedMarker}"));
    }

    [Fact(
        DisplayName = "TabBarView children updated TabBarView children can be updated during animation to a non "
            + "adjacent tab")]
    public void TabBarViewChildrenUpdatedTabBarViewChildrenCanBeUpdatedDuringAnimationToANonAdjacentTab()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        const string initialMarker = "before";
        tester.PumpWidget(BuildFrameWithMarker(log, initialMarker));
        Assert.Equal(new string[] { "init: 0" }, log);
        Finds.OneWidget(Find.Text($"0-{initialMarker}"));

        // Select the third tab and wait until the transition starts
        tester.Tap(Find.Text("C"));
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // Check that both TabBody's are instantiated while the transition is animating
        tester.Pump(TimeSpan.FromMilliseconds(400));
        Assert.Equal(new string[] { "init: 0", "init: 2" }, log);

        // Update the TabBody's states while the transition is animating
        const string updatedMarker = "after";
        tester.PumpWidget(BuildFrameWithMarker(log, updatedMarker));

        // Wait until the transition ends
        tester.PumpAndSettle();

        // The TabBody state of the third TabBar should have been updated
        Finds.Nothing(Find.Text($"2-{initialMarker}"));
        Finds.OneWidget(Find.Text($"2-{updatedMarker}"));
    }

    [Fact(DisplayName = "TabBarView scrolls end close to a new page")]
    public void TabBarViewScrollsEndCloseToANewPage()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/9375
        TabController tabController = CreateTabController(vsync: new TestVSync(), initialIndex: 1, length: 3);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Expand(
                child: new Center(
                    child: SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ]))))));

        Assert.Equal(1, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(400.0, position.Pixels);

        // Not close enough to switch to page 2
        pageController.JumpTo(500.0);
        Assert.Equal(1, tabController.Index);

        // Close enough to switch to page 2
        pageController.JumpTo(700.0);
        Assert.Equal(2, tabController.Index);

        // Same behavior going left: not left enough to get to page 0
        pageController.JumpTo(300.0);
        Assert.Equal(1, tabController.Index);

        // Left enough to get to page 0
        pageController.JumpTo(100.0);
        Assert.Equal(0, tabController.Index);
    }

    [Fact(DisplayName = "On going TabBarView animation can be interrupted by a new animation")]
    public void OnGoingTabBarViewAnimationCanBeInterruptedByANewAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/132293.
        List<string> tabs = ["A", "B", "C"];
        TabController tabController = CreateTabController(length: tabs.Count, vsync: new TestVSync());

        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                        controller: tabController),
                    SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ])),
                ])));

        // First page is visible.
        Assert.Equal(0, tabController.Index);
        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));

        // Animate to the second page.
        tabController.AnimateTo(1);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(300));

        // Animate back to the first page before the previous animation ends.
        tabController.AnimateTo(0);
        tester.PumpAndSettle();

        // First page should be visible.
        Assert.Equal(0, tabController.Index);
        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
    }

    [Fact(DisplayName = "Can switch to non-neighboring tab in nested TabBarView without crashing")]
    public void CanSwitchToNonNeighboringTabInNestedTabBarViewWithoutCrashing()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/18756
        TabController mainTabController = CreateTabController(length: 4, vsync: new TestVSync());
        TabController nestedTabController = CreateTabController(length: 2, vsync: new TestVSync());

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                appBar: new AppBar(
                    title: new Text("Exception for Nested Tabs"),
                    bottom: new TabBar(
                        controller: mainTabController,
                        tabs: [
                            new Tab(icon: new Icon(Icons.Add), text: "A"),
                            new Tab(icon: new Icon(Icons.Add), text: "B"),
                            new Tab(icon: new Icon(Icons.Add), text: "C"),
                            new Tab(icon: new Icon(Icons.Add), text: "D"),
                        ])),
                body: new TabBarView(
                    controller: mainTabController,
                    children: [
                        new Container(color: MaterialColors.Red),
                        new ColoredBox(
                            color: MaterialColors.Blue,
                            child: new Column(
                                children: [
                                    new TabBar(
                                        controller: nestedTabController,
                                        tabs: [new Tab(text: "Yellow"), new Tab(text: "Grey")]),
                                    new Expanded(
                                        child: new TabBarView(
                                            controller: nestedTabController,
                                            children: [
                                                new Container(color: MaterialColors.Yellow),
                                                new Container(color: MaterialColors.Grey),
                                            ])),
                                ])),
                        new Container(color: MaterialColors.Green),
                        new Container(color: MaterialColors.Indigo),
                    ]))));

        // expect first tab to be selected
        Assert.Equal(0, mainTabController.Index);

        // tap on third tab
        tester.Tap(Find.Text("C"));
        tester.PumpAndSettle();

        // expect third tab to be selected without exceptions
        Assert.Equal(2, mainTabController.Index);
    }

    [Fact(DisplayName = "TabBarView can warp when child is kept alive and contains ink")]
    public void TabBarViewCanWarpWhenChildIsKeptAliveAndContainsInk()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/57662.
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 3);

        tester.PumpWidget(Boilerplate(
            child: new TabBarView(
                controller: controller,
                children: [new Text("Page 1"), new Text("Page 2"), new TabKeepAliveInk(title: "Page 3")])));

        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 3"));

        controller.Index = 2;
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 3"));

        controller.Index = 0;
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 3"));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TabBarView scrolls end close to a new page with custom physics")]
    public void TabBarViewScrollsEndCloseToANewPageWithCustomPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController tabController = CreateTabController(vsync: new TestVSync(), initialIndex: 1, length: 3);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Expand(
                child: new Center(
                    child: SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            physics: new TabBarTestScrollPhysics(),
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ]))))));

        Assert.Equal(1, tabController.Index);

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        // The TabBarView's page width is 400, so page 0 is at scroll offset 0.0,
        // page 1 is at 400.0, page 2 is at 800.0.
        Assert.Equal(400.0, position.Pixels);

        // Not close enough to switch to page 2
        pageController.JumpTo(500.0);
        Assert.Equal(1, tabController.Index);

        // Close enough to switch to page 2
        pageController.JumpTo(700.0);
        Assert.Equal(2, tabController.Index);

        // Same behavior going left: not left enough to get to page 0
        pageController.JumpTo(300.0);
        Assert.Equal(1, tabController.Index);

        // Left enough to get to page 0
        pageController.JumpTo(100.0);
        Assert.Equal(0, tabController.Index);
    }

    [Fact(DisplayName = "TabBar accepts custom physics")]
    public void TabBarAcceptsCustomPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 20).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController controller = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);

        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: controller,
                tabs: tabs,
                physics: new TabBarTestScrollPhysics())));

        TabBar tabBar = tester.Widget<TabBar>(Find.ByType<TabBar>());
        double position = tabBar.Physics!.ApplyPhysicsToUserOffset(new TabMockScrollMetrics(), 10);

        Assert.Equal(20, position);
    }

    [Fact(DisplayName = "TabBar accepts external TabBarScrollController")]
    public void TabBarAcceptsExternalTabBarScrollController()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 6).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController tabBarController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);
        var tabScrollController = new TabBarScrollController();
        AddTearDown(() => tabScrollController.Dispose());

        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: tabBarController,
                scrollController: tabScrollController,
                tabs: tabs)));

        ScrollableState scrollableState = tester.State<ScrollableState>(Find.ByType<Scrollable>());

        tabScrollController.JumpTo(50);
        tester.Pump();

        Assert.Equal(50, scrollableState.Position.Pixels);
    }

    [DebugOnlyFact(DisplayName = "TabBar attaches state to internal TabBarScrollController in didUpdateWidget")]
    public void TabBarAttachesStateToInternalTabBarScrollControllerInDidUpdateWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 6).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController tabBarController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);
        var tabScrollController = new TabBarScrollController();
        AddTearDown(() => tabScrollController.Dispose());

        // Attach to the external controller.
        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: tabBarController,
                scrollController: tabScrollController,
                tabs: tabs)));

        double oldPixels = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels;

        // Trigger didUpdateWidget for the change to the internal controller.
        tester.PumpWidget(Boilerplate(
            child: new TabBar(isScrollable: true, controller: tabBarController, tabs: tabs)));

        // Creating the new scroll position should not throw.
        Assert.Null(tester.TakeException());
        ScrollableState scrollableState = tester.State<ScrollableState>(Find.ByType<Scrollable>());

        // The pixels of the new position should be the same as before the update.
        Assert.Equal(oldPixels, scrollableState.Position.Pixels);
        Assert.ThrowsAny<AssertionError>(() => tabScrollController.DebugCheckHasTabBarState());
    }

    [Fact(DisplayName = "TabBar attaches state to external TabBarScrollController in didUpdateWidget")]
    public void TabBarAttachesStateToExternalTabBarScrollControllerInDidUpdateWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 6).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController tabBarController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);
        var tabScrollController = new TabBarScrollController();
        AddTearDown(() => tabScrollController.Dispose());

        // Attach to the internal controller.
        tester.PumpWidget(Boilerplate(
            child: new TabBar(isScrollable: true, controller: tabBarController, tabs: tabs)));

        double oldPixels = tester.State<ScrollableState>(Find.ByType<Scrollable>()).Position.Pixels;

        // Trigger didUpdateWidget for the change to the external controller.
        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: tabBarController,
                scrollController: tabScrollController,
                tabs: tabs)));

        // Creating the new scroll position should not throw.
        Assert.Null(tester.TakeException());
        ScrollableState scrollableState = tester.State<ScrollableState>(Find.ByType<Scrollable>());

        // The pixels of the new position should be the same as before the update.
        Assert.Equal(oldPixels, scrollableState.Position.Pixels);

        // This should not throw, since the tab bar is attached to the external controller.
        Assert.True(tabScrollController.DebugCheckHasTabBarState());
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(
        DisplayName = "TabBar correctly detaches old external TabBarScrollController when switched to a new one")]
    public void TabBarCorrectlyDetachesOldExternalTabBarScrollControllerWhenSwitchedToANewOne()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 10).Select(i => new Tab(text: $"Tab {i}"))];

        var tabController = new TabController(length: tabs.Count, vsync: new TestVSync());
        AddTearDown(() => tabController.Dispose());

        var controllerA = new TabBarScrollController();
        var controllerB = new TabBarScrollController();
        AddTearDown(() => controllerA.Dispose());
        AddTearDown(() => controllerB.Dispose());

        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: tabController,
                scrollController: controllerA,
                tabs: tabs)));

        Assert.True(controllerA.DebugCheckHasTabBarState());
        Assert.ThrowsAny<AssertionError>(() => controllerB.DebugCheckHasTabBarState());

        // Switch to controllerB
        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: tabController,
                scrollController: controllerB,
                tabs: tabs)));

        Assert.True(controllerB.DebugCheckHasTabBarState());
        Assert.ThrowsAny<AssertionError>(() => controllerA.DebugCheckHasTabBarState());
    }

    [DebugOnlyFact(DisplayName = "TabBar correctly detaches external TabBarScrollController when disposed")]
    public void TabBarCorrectlyDetachesExternalTabBarScrollControllerWhenDisposed()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 10).Select(i => new Tab(text: $"Tab {i}"))];

        var tabController = new TabController(length: tabs.Count, vsync: new TestVSync());
        AddTearDown(() => tabController.Dispose());
        var controller = new TabBarScrollController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(Boilerplate(
            child: new TabBar(
                isScrollable: true,
                controller: tabController,
                scrollController: controller,
                tabs: tabs)));

        Assert.True(controller.DebugCheckHasTabBarState());

        // Dispose the TabBar by pumping a different widget
        tester.PumpWidget(Boilerplate(child: SizedBox.Shrink()));

        Assert.ThrowsAny<AssertionError>(() => controller.DebugCheckHasTabBarState());
    }

    // Regression test for https://github.com/flutter/flutter/issues/124608
    [Fact(DisplayName = "TabBar can be wrapped with RawScrollbar")]
    public void TabBarCanBeWrappedWithRawScrollbar()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 6).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController tabBarController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);
        var tabScrollController = new TabBarScrollController();
        AddTearDown(() => tabScrollController.Dispose());

        tester.PumpWidget(Boilerplate(
            child: new RawScrollbar(
                controller: tabScrollController,
                child: new TabBar(
                    isScrollable: true,
                    controller: tabBarController,
                    scrollController: tabScrollController,
                    tabs: tabs))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/124608
    [Fact(DisplayName = "TabBar can show scrollbar on hover")]
    public void TabBarCanShowScrollbarOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [.. Enumerable.Range(0, 6).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController tabBarController = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);
        var tabScrollController = new TabBarScrollController();
        AddTearDown(() => tabScrollController.Dispose());

        tester.PumpWidget(Boilerplate(
            child: new RawScrollbar(
                controller: tabScrollController,
                child: new TabBar(
                    isScrollable: true,
                    controller: tabBarController,
                    scrollController: tabScrollController,
                    tabs: tabs))));

        Finder tab1 = Find.Text("TAB #1");
        Finds.OneWidget(tab1);

        // Hover over the tab bar and verify that the scrollbar is shown.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(tab1));
        tester.PumpAndSettle();

        PaintAssert.Paints(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Scrollable TabBar with a non-zero TabController initialIndex")]
    public void ScrollableTabBarWithANonZeroTabControllerInitialIndex()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/9374
        List<Tab> tabs = [.. Enumerable.Range(0, 20).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController controller = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.Count - 1);

        tester.PumpWidget(Boilerplate(child: new TabBar(isScrollable: true, controller: controller, tabs: tabs)));

        // The initialIndex tab should be visible and right justified
        Finds.OneWidget(Find.Text("TAB #19"));

        // Tabs have a minimum width of 72.0 and 'TAB #19' is wider than
        // that. Tabs are padded horizontally with kTabLabelPadding.
        double tabRight = 800.0 - MaterialConstants.TabLabelPadding.Right;

        Assert.Equal(tabRight, tester.GetTopRight(Find.WidgetWithText<Tab>("TAB #19")).Dx, 1e-10);
    }

    [Fact(DisplayName = "Indicator elastic animation")]
    public void IndicatorElasticAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWidth = 50.0;
        List<Widget> tabs = [
            .. Enumerable.Range(0, 4).Select(
                index => new Tab(key: new ValueKey<int>(index), child: new SizedBox(width: indicatorWidth))),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(new MaterialApp(
            home: Boilerplate(
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(controller: controller, tabs: tabs)))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        var currentRect = Rect.FromLTRB(75.0, 0.0, 125.0, 48.0);
        var fromRect = Rect.FromLTRB(75.0, 0.0, 125.0, 48.0);
        var toRect = Rect.FromLTRB(75.0, 0.0, 125.0, 48.0);
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 0.0)));

        controller.Offset = 0.2;
        tester.Pump();
        toRect = Rect.FromLTRB(275.0, 0.0, 325.0, 48.0);
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 0.2)));

        controller.Offset = 0.5;
        tester.Pump();
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 0.5)));

        controller.Offset = 1;
        tester.Pump();
        // When the animation is completed, no stretch is applied.
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 1.0)));
    }

    [Fact(DisplayName = "TabBar with indicatorWeight, indicatorPadding (LTR)")]
    public void TabBarWithIndicatorWeightIndicatorPaddingLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        var indicatorColor = new Color(0xFF00FF00);
        const double indicatorWeight = 8.0;
        const double padLeft = 8.0;
        const double padRight = 4.0;

        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorWeight: indicatorWeight,
                    indicatorColor: indicatorColor,
                    indicatorPadding: EdgeInsets.Only(left: padLeft, right: padRight),
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(54.0, tabBarBox.Size.Height); // 54 = _kTabHeight(46) + indicatorWeight(8.0)

        double indicatorY = 54.0 - indicatorWeight / 2.0;
        double indicatorLeft = padLeft + indicatorWeight / 2.0;
        double indicatorRight = 200.0 - (padRight + indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: indicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        // Select tab 3
        controller.Index = 3;
        tester.PumpAndSettle();

        indicatorLeft = 600.0 + padLeft + indicatorWeight / 2.0;
        indicatorRight = 800.0 - (padRight + indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: indicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar with indicatorWeight, indicatorPadding (RTL)")]
    public void TabBarWithIndicatorWeightIndicatorPaddingRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        var indicatorColor = new Color(0xFF00FF00);
        const double indicatorWeight = 8.0;
        const double padLeft = 8.0;
        const double padRight = 4.0;

        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorWeight: indicatorWeight,
                    indicatorColor: indicatorColor,
                    indicatorPadding: EdgeInsets.Only(left: padLeft, right: padRight),
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(54.0, tabBarBox.Size.Height); // 54 = _kTabHeight(46) + indicatorWeight(8.0)
        Assert.Equal(800.0, tabBarBox.Size.Width);

        double indicatorY = 54.0 - indicatorWeight / 2.0;
        double indicatorLeft = 600.0 + padLeft + indicatorWeight / 2.0;
        double indicatorRight = 800.0 - padRight - indicatorWeight / 2.0;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: indicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        // Select tab 3
        controller.Index = 3;
        tester.PumpAndSettle();

        indicatorLeft = padLeft + indicatorWeight / 2.0;
        indicatorRight = 200.0 - padRight - indicatorWeight / 2.0;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: indicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar changes indicator attributes")]
    public void TabBarChangesIndicatorAttributes()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        var indicatorColor = new Color(0xFF00FF00);
        double indicatorWeight = 8.0;
        double padLeft = 8.0;
        double padRight = 4.0;

        Widget BuildFrame() => Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorWeight: indicatorWeight,
                    indicatorColor: indicatorColor,
                    indicatorPadding: EdgeInsets.Only(left: padLeft, right: padRight),
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildFrame());

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(54.0, tabBarBox.Size.Height); // 54 = _kTabHeight(46) + indicatorWeight(8.0)

        double indicatorY = 54.0 - indicatorWeight / 2.0;
        double indicatorLeft = padLeft + indicatorWeight / 2.0;
        double indicatorRight = 200.0 - (padRight + indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: indicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        indicatorColor = new Color(0xFF0000FF);
        indicatorWeight = 4.0;
        padLeft = 4.0;
        padRight = 8.0;

        tester.PumpWidget(BuildFrame());

        Assert.Equal(50.0, tabBarBox.Size.Height); // 54 = _kTabHeight(46) + indicatorWeight(4.0)

        indicatorY = 50.0 - indicatorWeight / 2.0;
        indicatorLeft = padLeft + indicatorWeight / 2.0;
        indicatorRight = 200.0 - (padRight + indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: indicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar with directional indicatorPadding (LTR)")]
    public void TabBarWithDirectionalIndicatorPaddingLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];

        const double indicatorWeight = 2.0; // the default

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorPadding: EdgeInsetsDirectional.Only(start: 100.0),
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab0 width = 130, height = 30
        double tabLeft = MaterialConstants.TabLabelPadding.Left;
        double tabRight = tabLeft + 130.0;
        double tabTop = (tabBarHeight - indicatorWeight - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab2 width = 150, height = 50
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 150.0;
        tabTop = (tabBarHeight - indicatorWeight - 50.0) / 2.0;
        tabBottom = tabTop + 50.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        // Tab 0 selected, indicator padding resolves to left: 100.0
        double indicatorLeft = 100.0 + indicatorWeight / 2.0;
        double indicatorRight = 130.0 + MaterialConstants.TabLabelPadding.Horizontal - indicatorWeight / 2.0;
        double indicatorY = tabBottom + indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar with directional indicatorPadding (RTL)")]
    public void TabBarWithDirectionalIndicatorPaddingRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];

        const double indicatorWeight = 2.0; // the default

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorPadding: EdgeInsetsDirectional.Only(start: 100.0),
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab2 width = 150, height = 50
        double tabLeft = MaterialConstants.TabLabelPadding.Left;
        double tabRight = tabLeft + 150.0;
        double tabTop = (tabBarHeight - indicatorWeight - 50.0) / 2.0;
        double tabBottom = tabTop + 50.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab0 width = 130, height = 30
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 130.0;
        tabTop = (tabBarHeight - indicatorWeight - 30.0) / 2.0;
        tabBottom = tabTop + 30.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab 0 selected, indicator padding resolves to right: 100.0
        double indicatorLeft = tabLeft - MaterialConstants.TabLabelPadding.Left + indicatorWeight / 2.0;
        double indicatorRight = tabRight + MaterialConstants.TabLabelPadding.Left - indicatorWeight / 2.0 - 100.0;
        double indicatorY = 50.0 + indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar with custom indicator and indicatorPadding(LTR)")]
    public void TabBarWithCustomIndicatorAndIndicatorPaddingLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        var indicatorColor = new Color(0xFF00FF00);
        const double padTop = 10.0;
        const double padBottom = 12.0;
        const double padLeft = 8.0;
        const double padRight = 4.0;
        Decoration indicator = new BoxDecoration(Color: indicatorColor);

        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicator: indicator,
                    indicatorPadding: EdgeInsets.FromLTRB(padLeft, padTop, padRight, padBottom),
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);
        // 48 = _kTabHeight(46) + indicatorWeight(2.0) ~default
        double indicatorBottom = 48.0 - padBottom;
        double indicatorTop = padTop;
        double indicatorLeft = padLeft;
        double indicatorRight = 200.0 - padRight;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(
                rect: Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom),
                color: indicatorColor));

        // Select tab 3
        controller.Index = 3;
        tester.PumpAndSettle();

        indicatorLeft = 600.0 + padLeft;
        indicatorRight = 800.0 - padRight;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(
                rect: Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom),
                color: indicatorColor));
    }

    [Fact(DisplayName = "TabBar with custom indicator and indicatorPadding (RTL)")]
    public void TabBarWithCustomIndicatorAndIndicatorPaddingRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        var indicatorColor = new Color(0xFF00FF00);
        const double padTop = 10.0;
        const double padBottom = 12.0;
        const double padLeft = 8.0;
        const double padRight = 4.0;
        Decoration indicator = new BoxDecoration(Color: indicatorColor);

        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicator: indicator,
                    indicatorPadding: EdgeInsets.FromLTRB(padLeft, padTop, padRight, padBottom),
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);
        // 48 = _kTabHeight(46) + indicatorWeight(2.0) ~default
        Assert.Equal(800.0, tabBarBox.Size.Width);
        double indicatorBottom = 48.0 - padBottom;
        double indicatorTop = padTop;
        double indicatorLeft = 600.0 + padLeft;
        double indicatorRight = 800.0 - padRight;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(
                rect: Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom),
                color: indicatorColor));

        // Select tab 3
        controller.Index = 3;
        tester.PumpAndSettle();

        indicatorLeft = padLeft;
        indicatorRight = 200.0 - padRight;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(
                rect: Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom),
                color: indicatorColor));
    }

    [Fact(DisplayName = "TabBar accepts indicatorWeight: 0 when the indicator comes from TabBarThemeData")]
    public void TabBarAcceptsIndicatorWeight0WhenTheIndicatorComesFromTabBarThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/188837.
        // A themed indicator supplies the decoration, so indicatorWeight: 0 must not
        // throw the default-underline assertion.
        var indicatorColor = new Color(0xFF00FF00);
        Decoration indicator = new BoxDecoration(Color: indicatorColor);
        List<Widget> tabs = [new Tab(text: "A"), new Tab(text: "B")];

        Widget BuildFrame(bool secondary) => Boilerplate(
            tabBarTheme: new TabBarThemeData(Indicator: indicator, IndicatorSize: TabBarIndicatorSize.Tab),
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new DefaultTabController(
                    length: tabs.Count,
                    child: secondary
                        ? TabBar.Secondary(indicatorWeight: 0.0, tabs: tabs)
                        : new TabBar(indicatorWeight: 0.0, tabs: tabs))));

        // Primary TabBar: no assertion is thrown and the themed indicator is painted.
        tester.PumpWidget(BuildFrame(secondary: false));
        Assert.Null(tester.TakeException());

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        // 46 = _kTabHeight(46) with no weight added by the zero indicatorWeight.
        Assert.Equal(46.0, tabBarBox.Size.Height);
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(rect: Rect.FromLTRB(0.0, 0.0, 400.0, 46.0), color: indicatorColor));

        // Secondary TabBar: also accepts a zero indicatorWeight with a themed indicator.
        tester.PumpWidget(BuildFrame(secondary: true));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TabBar accepts indicatorWeight: 0 when the indicator is provided on the widget")]
    public void TabBarAcceptsIndicatorWeight0WhenTheIndicatorIsProvidedOnTheWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Decoration indicator = new BoxDecoration(Color: new Color(0xFF00FF00));
        List<Widget> tabs = [new Tab(text: "A"), new Tab(text: "B")];

        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: tabs.Count,
                child: new TabBar(indicator: indicator, indicatorWeight: 0.0, tabs: tabs))));

        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "TabBar throws indicatorWeight: 0 with the default underline indicator")]
    public void TabBarThrowsIndicatorWeight0WithTheDefaultUnderlineIndicator()
    {
        using FrameworkDartTester tester = CreateTester();
        // With no indicator on the widget or the theme, the TabBar falls back to the
        // default underline indicator, which requires a positive indicatorWeight.
        List<Widget> tabs = [new Tab(text: "A"), new Tab(text: "B")];
        void ExpectInvalidIndicatorWeightError() => Assert.Contains(
            "Invalid indicatorWeight for TabBar.",
            Assert.IsType<FlutterError>(tester.TakeException()).Message);

        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: tabs.Count,
                child: new TabBar(indicatorWeight: 0.0, tabs: tabs))));
        ExpectInvalidIndicatorWeightError();

        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: tabs.Count,
                child: TabBar.Secondary(indicatorWeight: 0.0, tabs: tabs))));
        ExpectInvalidIndicatorWeightError();
    }

    [Fact(DisplayName = "TabBar with custom indicator - directional indicatorPadding (LTR)")]
    public void TabBarWithCustomIndicatorDirectionalIndicatorPaddingLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];
        var indicatorColor = new Color(0xFF00FF00);
        const double padTop = 10.0;
        const double padBottom = 12.0;
        const double padStart = 8.0;
        const double padEnd = 4.0;
        Decoration indicator = new BoxDecoration(Color: indicatorColor);
        const double indicatorWeight = 2.0; // the default

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicator: indicator,
                    indicatorPadding: EdgeInsetsDirectional.FromSTEB(padStart, padTop, padEnd, padBottom),
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab0 width = 130, height = 30
        double tabLeft = MaterialConstants.TabLabelPadding.Left;
        double tabRight = tabLeft + 130.0;
        double tabTop = (tabBarHeight - indicatorWeight - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab2 width = 150, height = 50
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 150.0;
        tabTop = (tabBarHeight - indicatorWeight - 50.0) / 2.0;
        tabBottom = tabTop + 50.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        // Tab 0 selected, indicator padding resolves to left: 8.0, right: 4.0
        double indicatorLeft = padStart;
        double indicatorRight = 130.0 + MaterialConstants.TabLabelPadding.Horizontal - padEnd;
        double indicatorTop = padTop;
        double indicatorBottom = tabBarHeight - padBottom;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(
                rect: Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom),
                color: indicatorColor));
    }

    [Fact(DisplayName = "TabBar with custom indicator - directional indicatorPadding (RTL)")]
    public void TabBarWithCustomIndicatorDirectionalIndicatorPaddingRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];
        var indicatorColor = new Color(0xFF00FF00);
        const double padTop = 10.0;
        const double padBottom = 12.0;
        const double padStart = 8.0;
        const double padEnd = 4.0;
        Decoration indicator = new BoxDecoration(Color: indicatorColor);
        const double indicatorWeight = 2.0; // the default

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicator: indicator,
                    indicatorPadding: EdgeInsetsDirectional.FromSTEB(padStart, padTop, padEnd, padBottom),
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab2 width = 150, height = 50
        double tabLeft = MaterialConstants.TabLabelPadding.Left;
        double tabRight = tabLeft + 150.0;
        double tabTop = (tabBarHeight - indicatorWeight - 50.0) / 2.0;
        double tabBottom = tabTop + 50.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab0 width = 130, height = 30
        tabLeft = tabRight + MaterialConstants.TabLabelPadding.Right + MaterialConstants.TabLabelPadding.Left;
        tabRight = tabLeft + 130.0;
        tabTop = (tabBarHeight - indicatorWeight - 30.0) / 2.0;
        tabBottom = tabTop + 30.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab 0 selected, indicator padding resolves to left: 4.0, right: 8.0
        double indicatorLeft = tabLeft - MaterialConstants.TabLabelPadding.Left + padEnd;
        double indicatorRight = tabRight + MaterialConstants.TabLabelPadding.Left - padStart;
        double indicatorTop = padTop;
        double indicatorBottom = tabBarHeight - padBottom;

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Rect(
                rect: Rect.FromLTRB(indicatorLeft, indicatorTop, indicatorRight, indicatorBottom),
                color: indicatorColor));
    }

    [Fact(DisplayName = "TabBar with padding isScrollable: false")]
    public void TabBarWithPaddingIsScrollableFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWeight = 2.0; // default indicator weight
        var padding = EdgeInsets.Only(left: 3.0, top: 7.0, right: 5.0, bottom: 3.0);

        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: double.PositiveInfinity, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: double.PositiveInfinity, height: 40.0),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    padding: padding,
                    labelPadding: EdgeInsets.Zero,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 40.0 + indicatorWeight + padding.Top + padding.Bottom; // 40 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        double tabSize = (tabBarBox.Size.Width - padding.Horizontal) / 2.0;

        // Tab0 height = 30
        double tabLeft = padding.Left;
        double tabRight = tabLeft + tabSize;
        double tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 height = 40
        tabLeft = tabRight;
        tabRight = tabLeft + tabSize;
        tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        tabRight += padding.Right;
        Assert.Equal(tabRight, tabBarBox.Size.Width);
    }

    [Fact(DisplayName = "Material3 - TabBar with padding isScrollable: true")]
    public void Material3TabBarWithPaddingIsScrollableTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWeight = 2.0; // default indicator weight
        var padding = EdgeInsets.Only(left: 3.0, top: 7.0, right: 5.0, bottom: 3.0);
        const double tabStartOffset = 52.0;

        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    padding: padding,
                    labelPadding: EdgeInsets.Zero,
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight + padding.Top + padding.Bottom; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab0 width = 130, height = 30
        double tabLeft = padding.Left + tabStartOffset;
        double tabRight = tabLeft + 130.0;
        double tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab2 width = 150, height = 50
        tabLeft = tabRight;
        tabRight = tabLeft + 150.0;
        tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 50.0) / 2.0;
        tabBottom = tabTop + 50.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        tabRight += padding.Right;
        // Right tab + remaining space of the stretched tab bar.
        Assert.Equal(tabRight + 320.0, tabBarBox.Size.Width);
    }

    [Fact(DisplayName = "TabBar with labelPadding")]
    public void TabBarWithLabelPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWeight = 2.0; // default indicator weight
        var labelPadding = EdgeInsets.Only(left: 3.0, right: 7.0);
        var indicatorPadding = labelPadding;

        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    labelPadding: labelPadding,
                    indicatorPadding: labelPadding,
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab0 width = 130, height = 30
        double tabLeft = labelPadding.Left;
        double tabRight = tabLeft + 130.0;
        double tabTop = (tabBarHeight - indicatorWeight - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight + labelPadding.Right + labelPadding.Left;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab2 width = 150, height = 50
        tabLeft = tabRight + labelPadding.Right + labelPadding.Left;
        tabRight = tabLeft + 150.0;
        tabTop = (tabBarHeight - indicatorWeight - 50.0) / 2.0;
        tabBottom = tabTop + 50.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        // Tab 0 selected, indicatorPadding == labelPadding
        double indicatorLeft = indicatorPadding.Left + indicatorWeight / 2.0;
        double indicatorRight = 130.0 + labelPadding.Horizontal - indicatorPadding.Right - indicatorWeight / 2.0;
        double indicatorY = tabBottom + indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBar with labelPadding(TabBarIndicatorSize.label)")]
    public void TabBarWithLabelPaddingTabBarIndicatorSizeLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWeight = 2.0; // default indicator weight
        var labelPadding = EdgeInsets.Only(left: 7.0, right: 4.0);
        var indicatorPadding = EdgeInsets.Only(left: 3.0, right: 7.0);

        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    labelPadding: labelPadding,
                    indicatorPadding: indicatorPadding,
                    isScrollable: true,
                    controller: controller,
                    indicatorSize: TabBarIndicatorSize.Label,
                    tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab0 width = 130, height = 30
        double tabLeft = labelPadding.Left;
        double tabRight = tabLeft + 130.0;
        double tabTop = (tabBarHeight - indicatorWeight - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight + labelPadding.Right + labelPadding.Left;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab2 width = 150, height = 50
        tabLeft = tabRight + labelPadding.Right + labelPadding.Left;
        tabRight = tabLeft + 150.0;
        tabTop = (tabBarHeight - indicatorWeight - 50.0) / 2.0;
        tabBottom = tabTop + 50.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        // Tab 0 selected
        double indicatorLeft = indicatorPadding.Left + labelPadding.Left + indicatorWeight / 2.0;
        double indicatorRight = labelPadding.Left + 130.0 - indicatorPadding.Right - indicatorWeight / 2.0;
        double indicatorY = tabBottom + indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "Overflowing RTL tab bar")]
    public void OverflowingRTLTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs =
        [
            .. Enumerable.Range(0, 100).Select(_ => new SizedBox(key: new UniqueKey(), width: 68.0, height: 40.0)),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        const double indicatorWeight = 2.0; // the default

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(isScrollable: true, controller: controller, tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 40.0 + indicatorWeight; // 40 = tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab 0 out of 100 selected
        double indicatorLeft = 99.0 * 100.0 + indicatorWeight / 2.0;
        double indicatorRight = 100.0 * 100.0 - indicatorWeight / 2.0;
        double indicatorY = 40.0 + indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        controller.AnimateTo(tabs.Count - 1, duration: TimeSpan.FromSeconds(1), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(500));

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                // In RTL, the elastic tab animation expands the width of the tab with a negative offset
                // when jumping from the first tab to the last tab in a scrollable tab bar.
                p1: new Offset(4951.0, indicatorY),
                p2: new Offset(5049.0, indicatorY)));

        tester.Pump(TimeSpan.FromMilliseconds(501));

        // Tab 99 out of 100 selected, appears on the far left because RTL.
        indicatorLeft = indicatorWeight / 2.0;
        indicatorRight = 100.0 - indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "Tab indicator animation test")]
    public void TabIndicatorAnimationTest()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWeight = 8.0;

        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(indicatorWeight: indicatorWeight, controller: controller, tabs: tabs))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());

        // Initial indicator position.
        double indicatorY = 54.0 - indicatorWeight / 2.0;
        double indicatorLeft = indicatorWeight / 2.0;
        double indicatorRight = 200.0 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        // Select tab 1.
        controller.AnimateTo(1, duration: TimeSpan.FromMilliseconds(1000), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        indicatorLeft = 100.0 + indicatorWeight / 2.0;
        indicatorRight = 300.0 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        // Select tab 2 when animation is running.
        controller.AnimateTo(2, duration: TimeSpan.FromMilliseconds(1000), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(500));
        indicatorLeft = 250.0 + indicatorWeight / 2.0;
        indicatorRight = 450.0 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        // Final indicator position.
        tester.PumpAndSettle();
        indicatorLeft = 400.0 + indicatorWeight / 2.0;
        indicatorRight = 600.0 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "correct semantics")]
    public void CorrectSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        List<Tab> tabs = [.. Enumerable.Range(0, 2).Select(index => new Tab(text: $"TAB #{index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Semantics(
                container: true,
                child: new TabBar(isScrollable: true, controller: controller, tabs: tabs))));

        var expectedSemantics = TestSemantics.Root(
            children: [
                TestSemantics.RootChild(
                    id: 1,
                    rect: TestSemantics.FullScreen,
                    children: [
                        new TestSemantics(
                            id: 2,
                            rect: TestSemantics.FullScreen,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    rect: TestSemantics.FullScreen,
                                    flags: SemanticsFlags.HasImplicitScrolling,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            rect: Rect.FromLTRB(0.0, 0.0, 232.0, 600.0),
                                            role: SemanticsRole.TabBar,
                                            children: [
                                                new TestSemantics(
                                                    id: 5,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                                    flags: SemanticsFlags.HasSelectedState
                                                        | SemanticsFlags.IsSelected
                                                        | SemanticsFlags.IsFocusable,
                                                    label: $"TAB #0{(false ? "" : "\nTab 1 of 2")}",
                                                    rect: Rect.FromLTRB(
                                                        0.0,
                                                        0.0,
                                                        116.0,
                                                        MaterialConstants.TextTabBarHeight),
                                                    role: SemanticsRole.Tab,
                                                    transform: Matrix4.TranslationValues(0.0, 276.0, 0.0)),
                                                new TestSemantics(
                                                    id: 6,
                                                    flags: SemanticsFlags.HasSelectedState
                                                        | SemanticsFlags.IsFocusable,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                                    label: $"TAB #1{(false ? "" : "\nTab 2 of 2")}",
                                                    rect: Rect.FromLTRB(
                                                        0.0,
                                                        0.0,
                                                        116.0,
                                                        MaterialConstants.TextTabBarHeight),
                                                    role: SemanticsRole.Tab,
                                                    transform: Matrix4.TranslationValues(116.0, 276.0, 0.0)),
                                            ]),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics);

        semantics.Dispose();
    }

    [Fact(DisplayName = "correct scrolling semantics")]
    public void CorrectScrollingSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        List<Tab> tabs = [
            .. Enumerable.Range(0, 20).Select(index => new Tab(text: $"This is a very wide tab #{index}")),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            child: new Semantics(
                container: true,
                child: new TabBar(isScrollable: true, controller: controller, tabs: tabs))));

        string tab0title = $"This is a very wide tab #0{(false ? "" : "\nTab 1 of 20")}";
        string tab10title = $"This is a very wide tab #10{(false ? "" : "\nTab 11 of 20")}";

        SemanticsFlags hiddenFlags =
            SemanticsFlags.IsHidden | SemanticsFlags.IsFocusable | SemanticsFlags.HasSelectedState;
        Assert.True(
            semantics.IncludesNodeWith(actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollToOffset));
        Assert.True(semantics.IncludesNodeWith(label: tab0title));
        Assert.True(semantics.IncludesNodeWith(label: tab10title, flags: hiddenFlags));

        controller.Index = 10;
        tester.PumpAndSettle();

        Assert.True(semantics.IncludesNodeWith(label: tab0title, flags: hiddenFlags));
        Assert.True(
            semantics.IncludesNodeWith(
                actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollRight
                    | SemanticsActions.ScrollToOffset));
        Assert.True(semantics.IncludesNodeWith(label: tab10title));

        controller.Index = 19;
        tester.PumpAndSettle();

        Assert.True(
            semantics.IncludesNodeWith(actions: SemanticsActions.ScrollRight | SemanticsActions.ScrollToOffset));

        controller.Index = 0;
        tester.PumpAndSettle();

        Assert.True(
            semantics.IncludesNodeWith(actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollToOffset));
        Assert.True(semantics.IncludesNodeWith(label: tab0title));
        Assert.True(semantics.IncludesNodeWith(label: tab10title, flags: hiddenFlags));

        semantics.Dispose();
    }

    [Fact(DisplayName = "TabBar etc with zero tabs")]
    public void TabBarEtcWithZeroTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 0);

        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(controller: controller, tabs: []),
                    new Flexible(child: new TabBarView(controller: controller, children: [])),
                ])));

        Assert.Equal(0, controller.Index);
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<TabBar>()));
        Assert.Equal(new Size(800.0, 600.0 - 48.0), tester.GetSize(Find.ByType<TabBarView>()));

        // A fling in the TabBar or TabBarView, shouldn't do anything.
        tester.Fling(Find.ByType<TabBar>(), new Offset(-100.0, 0.0), 5000.0);
        tester.PumpAndSettle();

        tester.Fling(Find.ByType<TabBarView>(), new Offset(100.0, 0.0), 5000.0);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Index);
    }

    [Fact(DisplayName = "TabBar etc with one tab")]
    public void TabBarEtcWithOneTab()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 1);

        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(controller: controller, tabs: [new Tab(text: "TAB")]),
                    new Flexible(child: new TabBarView(controller: controller, children: [new Text("PAGE")])),
                ])));

        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("TAB"));
        Finds.OneWidget(Find.Text("PAGE"));
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<TabBar>()));
        Assert.Equal(new Size(800.0, 600.0 - 48.0), tester.GetSize(Find.ByType<TabBarView>()));

        // The one tab should be center vis the app's width (800).
        double tabLeft = tester.GetTopLeft(Find.WidgetWithText<Tab>("TAB")).Dx;
        double tabRight = tester.GetTopRight(Find.WidgetWithText<Tab>("TAB")).Dx;
        Assert.Equal(400.0, tabLeft + (tabRight - tabLeft) / 2.0);

        // A fling in the TabBar or TabBarView, shouldn't move the tab.
        tester.Fling(Find.ByType<TabBar>(), new Offset(-100.0, 0.0), 5000.0);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(tabLeft, tester.GetTopLeft(Find.WidgetWithText<Tab>("TAB")).Dx);
        Assert.Equal(tabRight, tester.GetTopRight(Find.WidgetWithText<Tab>("TAB")).Dx);
        tester.PumpAndSettle();

        tester.Fling(Find.ByType<TabBarView>(), new Offset(100.0, 0.0), 5000.0);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(tabLeft, tester.GetTopLeft(Find.WidgetWithText<Tab>("TAB")).Dx);
        Assert.Equal(tabRight, tester.GetTopRight(Find.WidgetWithText<Tab>("TAB")).Dx);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Index);
        Finds.OneWidget(Find.Text("TAB"));
        Finds.OneWidget(Find.Text("PAGE"));
    }

    [Fact(DisplayName = "can tap on indicator at very bottom of TabBar to switch tabs")]
    public void CanTapOnIndicatorAtVeryBottomOfTabBarToSwitchTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 2);

        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        controller: controller,
                        indicatorWeight: 30.0,
                        tabs: [new Tab(text: "TAB1"), new Tab(text: "TAB2")]),
                    new Flexible(
                        child: new TabBarView(
                            controller: controller,
                            children: [new Text("PAGE1"), new Text("PAGE2")])),
                ])));

        Assert.Equal(0, controller.Index);

        Offset bottomRight = tester.GetBottomRight(Find.ByType<TabBar>()) - new Offset(1.0, 1.0);
        TestGesture gesture = tester.StartGesture(bottomRight, PointerDeviceKind.Touch);
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(1, controller.Index);
    }

    [Fact(DisplayName = "can override semantics of tabs")]
    public void CanOverrideSemanticsOfTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        List<Tab> tabs = [
            .. Enumerable.Range(0, 2).Select(
                index => new Tab(
                    child: new Semantics(
                        label: $"Semantics override {index}",
                        child: new ExcludeSemantics(child: new Text($"TAB #{index}"))))),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new Semantics(
                container: true,
                child: new TabBar(isScrollable: true, controller: controller, tabs: tabs))));

        var expectedSemantics = TestSemantics.Root(
            children: [
                TestSemantics.RootChild(
                    id: 1,
                    rect: TestSemantics.FullScreen,
                    children: [
                        new TestSemantics(
                            id: 2,
                            rect: TestSemantics.FullScreen,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    rect: TestSemantics.FullScreen,
                                    flags: SemanticsFlags.HasImplicitScrolling,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            rect: Rect.FromLTRB(0.0, 0.0, 232.0, 600.0),
                                            role: SemanticsRole.TabBar,
                                            children: [
                                                new TestSemantics(
                                                    id: 5,
                                                    flags: SemanticsFlags.HasSelectedState
                                                        | SemanticsFlags.IsSelected
                                                        | SemanticsFlags.IsFocusable,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                                    label: $"Semantics override 0{(false ? "" : "\nTab 1 of 2")}",
                                                    rect: Rect.FromLTRB(
                                                        0.0,
                                                        0.0,
                                                        116.0,
                                                        MaterialConstants.TextTabBarHeight),
                                                    role: SemanticsRole.Tab,
                                                    transform: Matrix4.TranslationValues(0.0, 276.0, 0.0)),
                                                new TestSemantics(
                                                    id: 6,
                                                    flags: SemanticsFlags.HasSelectedState
                                                        | SemanticsFlags.IsFocusable,
                                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                                    label: $"Semantics override 1{(false ? "" : "\nTab 2 of 2")}",
                                                    rect: Rect.FromLTRB(
                                                        0.0,
                                                        0.0,
                                                        116.0,
                                                        MaterialConstants.TextTabBarHeight),
                                                    role: SemanticsRole.Tab,
                                                    transform: Matrix4.TranslationValues(116.0, 276.0, 0.0)),
                                            ]),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics);

        semantics.Dispose();
    }

    [Fact(DisplayName = "can be notified of TabBar onTap behavior")]
    public void CanBeNotifiedOfTabBarOnTapBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        int tabIndex = -1;

        Widget BuildFrame(TabController controller, List<string> tabs) => Boilerplate(
            child: new TabBar(
                controller: controller,
                tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList(),
                onTap: index => tabIndex = index));

        List<string> tabs = ["A", "B", "C"];
        TabController controller = CreateTabController(
            vsync: new TestVSync(),
            length: tabs.Count,
            initialIndex: tabs.IndexOf("C"));

        tester.PumpWidget(BuildFrame(tabs: tabs, controller: controller));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Assert.NotNull(controller);
        Assert.Equal(2, controller.Index);
        Assert.Equal(-1, tabIndex); // no tap so far so tabIndex should reflect that

        // Verify whether the [onTap] notification works when the [TabBar] animates.
        tester.PumpWidget(BuildFrame(tabs: tabs, controller: controller));
        tester.Tap(Find.Text("B"));
        tester.Pump();
        Assert.True(controller.IndexIsChanging);
        tester.PumpAndSettle();
        Assert.Equal(1, controller.Index);
        Assert.Equal(2, controller.PreviousIndex);
        Assert.False(controller.IndexIsChanging);
        Assert.Equal(controller.Index, tabIndex);

        tabIndex = -1;

        tester.PumpWidget(BuildFrame(tabs: tabs, controller: controller));
        tester.Tap(Find.Text("C"));
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(2, controller.Index);
        Assert.Equal(1, controller.PreviousIndex);
        Assert.Equal(controller.Index, tabIndex);

        tabIndex = -1;

        tester.PumpWidget(BuildFrame(tabs: tabs, controller: controller));
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(0, controller.Index);
        Assert.Equal(2, controller.PreviousIndex);
        Assert.Equal(controller.Index, tabIndex);

        tabIndex = -1;

        // Verify whether [onTap] is called even when the [TabController] does
        // not change.
        int currentControllerIndex = controller.Index;
        tester.PumpWidget(BuildFrame(tabs: tabs, controller: controller));
        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(currentControllerIndex, controller.Index); // controller has not changed
        Assert.Equal(0, tabIndex);
    }

    [DebugOnlyFact(DisplayName = "illegal constructor combinations")]
    public void IllegalConstructorCombinations()
    {
        Assert.ThrowsAny<AssertionError>(() => new Tab());
        Assert.ThrowsAny<AssertionError>(() => new Tab(icon: new Container(), text: "foo", child: new Container()));
        Assert.ThrowsAny<AssertionError>(() => new Tab(text: "foo", child: new Container()));
    }

    [DebugOnlyFact(DisplayName = "Tab throws clear error when both text and child are set")]
    public void TabThrowsClearErrorWhenBothTextAndChildAreSet()
    {
        // Wrap in a closure so the assertion is checked at runtime
        Assert.ThrowsAny<AssertionError>(() => new Tab(text: "Hi", child: new Text("World")));
    }

    [DebugOnlyFact(DisplayName = "Tabs changes mouse cursor when a tab is hovered")]
    public void TabsChangesMouseCursorWhenATabIsHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: tabs.Count,
                child: new Scaffold(
                    body: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TabBar(
                            mouseCursor: SystemMouseCursors.Text,
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList()))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse, pointer: 1);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Tab>().First));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        // Test default cursor
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: tabs.Count,
                child: new Scaffold(
                    body: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TabBar(
                            tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList()))))));
        Assert.Equal(SystemMouseCursors.Click, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [Fact(DisplayName = "TabController changes")]
    public void TabControllerChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/14812
        Widget BuildFrame(TabController controller) => Boilerplate(
            useMaterial3: false,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(controller: controller, tabs: [new Tab(text: "LEFT"), new Tab(text: "RIGHT")])));

        TabController controller1 = CreateTabController(vsync: new TestVSync(), length: 2);

        TabController controller2 = CreateTabController(vsync: new TestVSync(), length: 2);

        tester.PumpWidget(BuildFrame(controller1));
        tester.PumpWidget(BuildFrame(controller2));
        Assert.Equal(0, controller1.Index);
        Assert.Equal(0, controller2.Index);

        const double indicatorWeight = 2.0;
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height); // 48 = _kTabHeight(46) + indicatorWeight(2.0)

        double indicatorY = 48.0 - indicatorWeight / 2.0;
        double indicatorLeft = indicatorWeight / 2.0;
        double indicatorRight = 400.0 - indicatorWeight / 2.0; // 400 = screen_width / 2
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));

        tester.Tap(Find.Text("RIGHT"));
        tester.PumpAndSettle();
        Assert.Equal(0, controller1.Index);
        Assert.Equal(1, controller2.Index);

        // Verify that the TabBar's _IndicatorPainter is now listening to
        // tabController2.
        indicatorLeft = 400.0 + indicatorWeight / 2.0;
        indicatorRight = 800.0 - indicatorWeight / 2.0;
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabController changes while flinging")]
    public void TabControllerChangesWhileFlinging()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/34744
        Widget BuildFrame(TabController controller) => new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Scaffold(
                appBar: new AppBar(
                    title: new Text("tabs"),
                    bottom: new TabBar(
                        controller: controller,
                        tabs: [
                            new Tab(text: "A"),
                            new Tab(text: "B"),
                            .. (Tab[])(controller.Length == 3 ? [new Tab(text: "C")] : []),
                        ])),
                body: new TabBarView(
                    controller: controller,
                    children: [
                        new Center(child: new Text("CHILD A")),
                        new Center(child: new Text("CHILD B")),
                        .. (Widget[])(controller.Length == 3 ? [new Center(child: new Text("CHILD C"))] : []),
                    ])));

        TabController controller1 = CreateTabController(vsync: new TestVSync(), length: 2);

        TabController controller2 = CreateTabController(vsync: new TestVSync(), length: 3);

        Assert.Equal(0, controller1.Index);
        Assert.Equal(0, controller2.Index);

        tester.PumpWidget(BuildFrame(controller1));
        Offset flingStart = tester.GetCenter(Find.Text("CHILD A"));
        tester.FlingFrom(flingStart, new Offset(-200.0, 0.0), 10000.0);
        tester.Pump(TimeSpan.FromMilliseconds(10)); // start the fling animation

        tester.Pump(TimeSpan.FromMilliseconds(10));

        tester.PumpWidget(BuildFrame(controller2)); // replace controller
        tester.FlingFrom(flingStart, new Offset(-200.0, 0.0), 10000.0);
        tester.PumpAndSettle(); // finish the fling animation

        Assert.Equal(0, controller1.Index);
        Assert.Equal(1, controller2.Index);
    }

    [Fact(DisplayName = "TabController changes with different initialIndex")]
    public void TabControllerChangesWithDifferentInitialIndex()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/115917
        var lastTabKey = new ValueKey<string>("Last Tab");
        TabController? controller = null;

        Widget BuildFrame(int length)
        {
            controller = CreateTabController(vsync: new TestVSync(), length: length, initialIndex: length - 1);
            return Boilerplate(
                child: new TabBar(
                    labelPadding: EdgeInsets.Zero,
                    controller: controller,
                    isScrollable: true,
                    tabs: [
                        .. Enumerable.Range(0, length).Select(
                            index => new SizedBox(
                                width: 100,
                                child: new Tab(
                                    key: index == length - 1 ? lastTabKey : null,
                                    text: $"Tab {index}"))),
                    ]));
        }

        tester.PumpWidget(BuildFrame(10));
        Assert.Equal(9, controller!.Index);
        Assert.Equal(750.0, tester.GetCenter(Find.ByKey(lastTabKey)).Dx);

        // Rebuild with a new controller with more tabs and last tab selected.
        // Last tab should be visible and on the right of the window.
        tester.PumpWidget(BuildFrame(15));
        Assert.Equal(14, controller!.Index);
        Assert.Equal(750.0, tester.GetCenter(Find.ByKey(lastTabKey)).Dx);
    }

    [Fact(DisplayName = "DefaultTabController changes does not recreate PageController")]
    public void DefaultTabControllerChangesDoesNotRecreatePageController()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/134253.
        Widget BuildFrame(int length) => Boilerplate(
            child: new DefaultTabController(
                length: length,
                initialIndex: length - 1,
                child: new TabBarView(
                    physics: new TabBarTestScrollPhysics(),
                    children: [
                        .. Enumerable.Range(0, length).Select(
                            index => new Center(child: new Text($"Page {index}"))),
                    ])));

        tester.PumpWidget(BuildFrame(15));
        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController1 = pageView.Controller!;
        TabController tabController = DefaultTabController.Of(tester.Element(Find.Text("Page 14")));
        Assert.Equal(14, tabController.Index);
        Assert.Equal(14, pageController1.Page);

        // Rebuild with a new default tab controller with more tabs.
        tester.PumpWidget(BuildFrame(10));
        pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController2 = pageView.Controller!;
        tabController = DefaultTabController.Of(tester.Element(Find.Text("Page 9")));
        Assert.Equal(9, tabController.Index);
        Assert.Equal(9, pageController2.Page);

        Assert.Equal(pageController2, pageController1);
    }

    [Fact(DisplayName = "Do not throw when switching between a scrollable TabBar and a non-scrollable TabBar")]
    public void DoNotThrowWhenSwitchingBetweenAScrollableTabBarAndANonScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/120649
        TabController controller1 = CreateTabController(vsync: new TestVSync(), length: 2);
        TabController controller2 = CreateTabController(vsync: new TestVSync(), length: 2);

        Widget BuildFrame(TabController controller, bool isScrollable) => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    controller: controller,
                    isScrollable: isScrollable,
                    tabs: [new Tab(text: "LEFT"), new Tab(text: "RIGHT")])));

        // Show both controllers once.
        tester.PumpWidget(BuildFrame(controller1, false));
        tester.PumpWidget(BuildFrame(controller2, true));

        // Switch back to the first controller.
        tester.PumpWidget(BuildFrame(controller1, false));
        Assert.Null(tester.TakeException());

        // Switch back to the second controller.
        tester.PumpWidget(BuildFrame(controller2, true));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Default tab indicator color is white in M2 and surfaceVariant in M3")]
    public void DefaultTabIndicatorColorIsWhiteInM2AndSurfaceVariantInM3()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/15958
        List<string> tabs = ["LEFT", "RIGHT"];
        var theme = new ThemeData(platform: TargetPlatform.Android);
        bool material3 = theme.UseMaterial3;
        tester.PumpWidget(BuildLeftRightApp(themeData: theme, tabs: tabs, value: "LEFT"));
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(color: material3 ? theme.ColorScheme.OutlineVariant : MaterialColors.White));
    }

    [Fact(
        DisplayName = "Tab indicator color should not be adjusted when disable "
            + "[automaticIndicatorColorAdjustment]")]
    public void TabIndicatorColorShouldNotBeAdjustedWhenDisableAutomaticIndicatorColorAdjustment()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/68077
        List<string> tabs = ["LEFT", "RIGHT"];
        var theme = new ThemeData(platform: TargetPlatform.Android);
        bool material3 = theme.UseMaterial3;
        tester.PumpWidget(BuildLeftRightApp(
            themeData: theme,
            tabs: tabs,
            value: "LEFT",
            automaticIndicatorColorAdjustment: false));
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(color: material3 ? theme.ColorScheme.OutlineVariant : new Color(0xff2196f3)));
    }

    [Fact(DisplayName = "Tab feedback Tab feedback is enabled (default)")]
    public void TabFeedbackTabFeedbackIsEnabledDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        using var feedback = new FeedbackTester();
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(length: 1, child: new TabBar(tabs: [new Tab(text: "A")]))));
        tester.Tap(Find.ByType<InkWell>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);

        tester.Tap(Find.ByType<InkWell>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(2, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);
    }

    [Fact(DisplayName = "Tab feedback Tab feedback is disabled")]
    public void TabFeedbackTabFeedbackIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        using var feedback = new FeedbackTester();
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(tabs: [new Tab(text: "A")], enableFeedback: false))));
        tester.Tap(Find.ByType<InkWell>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);

        tester.LongPress(Find.ByType<InkWell>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);
    }

    [Fact(
        DisplayName = "Tab overlayColor affects ink response Tab's ink well changes color on hover with Tab "
            + "overlayColor")]
    public void TabOverlayColorAffectsInkResponseTabsInkWellChangesColorOnHoverWithTabOverlayColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(
                    tabs: [new Tab(text: "A")],
                    overlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Hovered))
                        {
                            return new Color(0xff00ff00);
                        }

                        if (states.Contains(WidgetState.Pressed))
                        {
                            return new Color(0xf00fffff);
                        }

                        return new Color(0xffbadbad); // Shouldn't happen.
                    })))));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Tab>()));
        tester.PumpAndSettle();
        RenderObject inkFeatures = tester.AllRenderObjects.First(
            @object => @object is RenderInkFeatures);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(rect: Rect.FromLTRB(0.0, 276.0, 800.0, 324.0), color: new Color(0xff00ff00)));
    }

    [Fact(
        DisplayName = "Tab overlayColor affects ink response Tab's ink response splashColor matches resolved "
            + "Tab overlayColor for WidgetState.pressed")]
    public void TabOverlayColorAffectsInkResponseTabsInkResponseSplashColorMatchesResolvedTabOverlayColorForWid()
    {
        using FrameworkDartTester tester = CreateTester();
        var splashColor = new Color(0xf00fffff);
        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(
                    tabs: [new Tab(text: "A")],
                    overlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Hovered))
                        {
                            return new Color(0xff00ff00);
                        }

                        if (states.Contains(WidgetState.Pressed))
                        {
                            return splashColor;
                        }

                        return new Color(0xffbadbad); // Shouldn't happen.
                    })))));
        tester.PumpAndSettle();
        TestGesture gesture = tester.StartGesture(
            tester.GetRect(Find.ByType<InkWell>()).Center,
            PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(200)); // unconfirmed splash is well underway
        RenderObject inkFeatures = tester.AllRenderObjects.First(
            @object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Circle(x: 400, y: 24, color: splashColor));
        gesture.Up();
    }

    [Fact(DisplayName = "Skipping tabs with global key does not crash")]
    public void SkippingTabsWithGlobalKeyDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/24660
        List<string> tabs = ["Tab1", "Tab2", "Tab3", "Tab4"];
        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);
        tester.PumpWidget(new MaterialApp(
            home: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    width: 300.0,
                    height: 200.0,
                    child: new Scaffold(
                        appBar: new AppBar(
                            title: new Text("tabs"),
                            bottom: new TabBar(
                                controller: controller,
                                tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())),
                        body: new TabBarView(
                            controller: controller,
                            children: [
                                new Text("1", key: new LabeledGlobalKey<State>(null)),
                                new Text("2", key: new LabeledGlobalKey<State>(null)),
                                new Text("3", key: new LabeledGlobalKey<State>(null)),
                                new Text("4", key: new LabeledGlobalKey<State>(null)),
                            ]))))));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("4"));
        tester.Tap(Find.Text("Tab4"));
        tester.PumpAndSettle();
        Assert.Equal(3, controller.Index);
        Finds.OneWidget(Find.Text("4"));
        Finds.Nothing(Find.Text("1"));
    }

    [Fact(DisplayName = "Skipping tabs with a KeepAlive child works")]
    public void SkippingTabsWithAKeepAliveChildWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/11895
        List<string> tabs = ["Tab1", "Tab2", "Tab3", "Tab4", "Tab5"];
        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);
        tester.PumpWidget(new MaterialApp(
            home: new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    width: 300.0,
                    height: 200.0,
                    child: new Scaffold(
                        appBar: new AppBar(
                            title: new Text("tabs"),
                            bottom: new TabBar(
                                controller: controller,
                                tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())),
                        body: new TabBarView(
                            controller: controller,
                            children: [
                                new TabAlwaysKeepAliveWidget(key: new UniqueKey()),
                                new Text("2"),
                                new Text("3"),
                                new Text("4"),
                                new Text("5"),
                            ]))))));
        Finds.OneWidget(Find.Text(TabAlwaysKeepAliveWidget.Text));
        Finds.Nothing(Find.Text("4"));
        tester.Tap(Find.Text("Tab4"));
        tester.PumpAndSettle();
        tester.Pump();
        Assert.Equal(3, controller.Index);
        Finds.OneWidget(Find.Text(TabAlwaysKeepAliveWidget.Text, skipOffstage: false));
        Finds.OneWidget(Find.Text("4"));
    }

    [Fact(DisplayName = "tabbar does not scroll when viewport dimensions initially change from zero to non-zero")]
    public void TabbarDoesNotScrollWhenViewportDimensionsInitiallyChangeFromZeroToNonZero()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/10531.
        List<Widget> tabs = [new Tab(text: "NEW MEXICO"), new Tab(text: "GABBA"), new Tab(text: "HEY")];
        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTestWidget(double? width = null, double? height = null) => new MaterialApp(
            home: new Center(
                child: new SizedBox(
                    height: height,
                    width: width,
                    child: new Scaffold(
                        appBar: new AppBar(
                            title: new Text("AppBarBug"),
                            bottom: new PreferredSize(
                                preferredSize: Size.FromHeight(30.0),
                                child: new Padding(
                                    insets: EdgeInsets.Symmetric(horizontal: 15.0),
                                    child: new Align(
                                        alignment: FractionalOffset.Center,
                                        child: new TabBar(
                                            controller: controller,
                                            isScrollable: true,
                                            tabs: tabs))))),
                        body: new Center(child: new Text("Hello World"))))));

        tester.PumpWidget(BuildTestWidget(width: 0.0, height: 0.0));

        tester.PumpWidget(BuildTestWidget(width: 300.0, height: 400.0));

        Assert.False(tester.HasRunningAnimations);
        Assert.Equal(1, tester.PumpAndSettle()); // no more frames are scheduled.
    }

    // Regression test for https://github.com/flutter/flutter/issues/20292.
    [Fact(DisplayName = "Number of tabs can be updated dynamically")]
    public void NumberOfTabsCanBeUpdatedDynamically()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> threeTabs = ["A", "B", "C"];
        List<string> twoTabs = ["A", "B"];
        List<string> oneTab = ["A"];
        Key key = new UniqueKey();
        Widget BuildTabs(List<string> tabs) => Boilerplate(
            child: new DefaultTabController(
                key: key,
                length: tabs.Count,
                child: new TabBar(tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList())));

        TabController GetController() => DefaultTabController.Of(tester.Element(Find.Text("A")));

        tester.PumpWidget(BuildTabs(threeTabs));
        tester.Tap(Find.Text("B"));
        tester.Pump();
        TabController controller = GetController();
        Assert.Equal(0, controller.PreviousIndex);
        Assert.Equal(1, controller.Index);
        Assert.Equal(3, controller.Length);

        tester.PumpWidget(BuildTabs(twoTabs));
        controller = GetController();
        Assert.Equal(0, controller.PreviousIndex);
        Assert.Equal(1, controller.Index);
        Assert.Equal(2, controller.Length);

        tester.PumpWidget(BuildTabs(oneTab));
        controller = GetController();
        Assert.Equal(1, controller.PreviousIndex);
        Assert.Equal(0, controller.Index);
        Assert.Equal(1, controller.Length);

        tester.PumpWidget(BuildTabs(twoTabs));
        controller = GetController();
        Assert.Equal(1, controller.PreviousIndex);
        Assert.Equal(0, controller.Index);
        Assert.Equal(2, controller.Length);
    }

    // Regression test for https://github.com/flutter/flutter/issues/15008.
    [Fact(DisplayName = "TabBar with one tab has correct color")]
    public void TabBarWithOneTabHasCorrectColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var tab = new Tab(text: "A");
        var selectedTabColor = new Color(0x00000001);
        var unselectedTabColor = new Color(0x00000002);

        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(
                    tabs: [tab],
                    labelColor: selectedTabColor,
                    unselectedLabelColor: unselectedTabColor))));

        IconThemeData iconTheme = IconTheme.Of(tester.Element(Find.Text("A")));
        Assert.Equal(selectedTabColor, iconTheme.Color);
    }

    [Fact(DisplayName = "TabBar.labelColor resolves material states")]
    public void TabBarLabelColorResolvesMaterialStates()
    {
        using FrameworkDartTester tester = CreateTester();
        const string tab1 = "Tab 1";
        const string tab2 = "Tab 2";

        var selectedColor = new Color(0xff00ff00);
        var unselectedColor = new Color(0xffff0000);
        var labelColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                return selectedColor;
            }

            return unselectedColor;
        });

        // Test labelColor correctly resolves material states.
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 2,
                child: new TabBar(labelColor: labelColor, tabs: [new Text(tab1), new Text(tab2)]))));

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab1)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab2)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab1)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab2)).Text.Style!;

        Assert.Equal(selectedColor, selectedTabIcon.Color);
        Assert.Equal(unselectedColor, unselectedTabIcon.Color);
        Assert.Equal(selectedColor, selectedTextStyle.Color);
        Assert.Equal(unselectedColor, unselectedTextStyle.Color);
    }

    [Fact(DisplayName = "labelColor & unselectedLabelColor override material state labelColor")]
    public void LabelColorUnselectedLabelColorOverrideMaterialStateLabelColor()
    {
        using FrameworkDartTester tester = CreateTester();
        const string tab1 = "Tab 1";
        const string tab2 = "Tab 2";

        var selectedStateColor = new Color(0xff00ff00);
        var unselectedStateColor = new Color(0xffff0000);
        var labelColor = WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                return selectedStateColor;
            }

            return unselectedStateColor;
        });
        var selectedColor = new Color(0xff00ffff);
        var unselectedColor = new Color(0xffff12ff);

        Widget BuildTabBar(bool stateColor = true) => Boilerplate(
            child: new DefaultTabController(
                length: 2,
                child: new TabBar(
                    labelColor: stateColor ? labelColor : selectedColor,
                    unselectedLabelColor: stateColor ? null : unselectedColor,
                    tabs: [new Text(tab1), new Text(tab2)])));

        // Test material state label color.
        tester.PumpWidget(BuildTabBar());

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab1)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab2)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab1)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab2)).Text.Style!;

        Assert.Equal(selectedStateColor, selectedTabIcon.Color);
        Assert.Equal(unselectedStateColor, unselectedTabIcon.Color);
        Assert.Equal(selectedStateColor, selectedTextStyle.Color);
        Assert.Equal(unselectedStateColor, unselectedTextStyle.Color);

        // Test labelColor & unselectedLabelColor override material state labelColor.
        tester.PumpWidget(BuildTabBar(stateColor: false));

        selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab1)));
        unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab2)));
        selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab1)).Text.Style!;
        unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab2)).Text.Style!;

        Assert.Equal(selectedColor, selectedTabIcon.Color);
        Assert.Equal(unselectedColor, unselectedTabIcon.Color);
        Assert.Equal(selectedColor, selectedTextStyle.Color);
        Assert.Equal(unselectedColor, unselectedTextStyle.Color);
    }

    [Fact(DisplayName = "Replacing the tabController after disposing the old one")]
    public void ReplacingTheTabControllerAfterDisposingTheOldOne()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/32428
        var controller = new TabController(vsync: new TestVSync(), length: 2);

        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            controller: controller,
                            tabs: [
                                .. Enumerable.Range(0, controller.Length).Select(
                                    index => new Tab(text: $"Tab{index}")),
                            ]),
                        actions: [
                            new TextButton(
                                child: new Text("Change TabController length"),
                                onPressed: () => setState(() =>
                                {
                                    controller.Dispose();
                                    controller = CreateTabController(vsync: new TestVSync(), length: 3);
                                })),
                        ]),
                    body: new TabBarView(
                        controller: controller,
                        children: [
                            .. Enumerable.Range(0, controller.Length).Select(
                                index => new Center(child: new Text($"Tab {index}"))),
                        ])))));

        Assert.Equal(0, controller.Index);
        Assert.Equal(2, controller.Length);
        Finds.OneWidget(Find.Text("Tab0"));
        Finds.OneWidget(Find.Text("Tab1"));
        Finds.Nothing(Find.Text("Tab2"));

        tester.Tap(Find.Text("Change TabController length"));
        tester.PumpAndSettle();
        Assert.Equal(0, controller.Index);
        Assert.Equal(3, controller.Length);
        Finds.OneWidget(Find.Text("Tab0"));
        Finds.OneWidget(Find.Text("Tab1"));
        Finds.OneWidget(Find.Text("Tab2"));
    }

    [Fact(DisplayName = "DefaultTabController should allow for a length of zero")]
    public void DefaultTabControllerShouldAllowForALengthOfZero()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/20292.
        List<string> tabTextContent = [];

        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new DefaultTabController(
                    length: tabTextContent.Count,
                    child: new Scaffold(
                        appBar: new AppBar(
                            title: new Text("Default TabBar Preview"),
                            bottom: tabTextContent.Any()
                                ? new TabBar(
                                    isScrollable: true,
                                    tabs: tabTextContent.Select(textContent => new Tab(text: textContent)).ToList())
                                : null),
                        body: tabTextContent.Any()
                            ? new TabBarView(
                                children: tabTextContent.Select(
                                    textContent => new Tab(text: $"{textContent}'s view")).ToList())
                            : new Center(child: new Text("No tabs")),
                        bottomNavigationBar: new BottomAppBar(
                            child: new Row(
                                mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                                children: [
                                    new IconButton(
                                        key: new ValueKey<string>("Add tab"),
                                        icon: new Icon(Icons.Add),
                                        onPressed: () => setState(
                                            () => tabTextContent = With<List<string>>(
                                                [.. tabTextContent],
                                                it => it.Add($"Tab {tabTextContent.Count + 1}")))),
                                    new IconButton(
                                        key: new ValueKey<string>("Delete tab"),
                                        icon: new Icon(Icons.Delete),
                                        onPressed: () => setState(
                                            () => tabTextContent = With<List<string>>(
                                                [.. tabTextContent],
                                                it => it.RemoveAt(it.Count - 1)))),
                                ])))))));

        // Initializes with zero tabs properly
        Finds.OneWidget(Find.Text("No tabs"));
        tester.Tap(Find.ByKey(new ValueKey<string>("Add tab")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Tab 1's view"));

        // Dynamically updates to zero tabs properly
        tester.Tap(Find.ByKey(new ValueKey<string>("Delete tab")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("No tabs"));
    }

    [Fact(DisplayName = "DefaultTabController should allow dynamic length of tabs")]
    public void DefaultTabControllerShouldAllowDynamicLengthOfTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/94504.
        List<string> tabTitles = [];

        void OnTabAdd(StateSetter setState)
        {
            setState(() => tabTitles.Add($"Tab {tabTitles.Count + 1}"));
        }

        void OnTabRemove(StateSetter setState)
        {
            setState(() => tabTitles.RemoveAt(tabTitles.Count - 1));
        }

        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new DefaultTabController(
                    length: tabTitles.Count,
                    child: new Scaffold(
                        appBar: new AppBar(
                            actions: [
                                new TextButton(
                                    key: new ValueKey<string>("Add tab"),
                                    child: new Text("Add tab"),
                                    onPressed: () => OnTabAdd(setState)),
                                new TextButton(
                                    key: new ValueKey<string>("Remove tab"),
                                    child: new Text("Remove tab"),
                                    onPressed: () => OnTabRemove(setState)),
                            ],
                            bottom: new PreferredSize(
                                preferredSize: Size.FromHeight(40.0),
                                child: new Expanded(
                                    child: new TabBar(
                                        tabs: tabTitles.Select(title => new Tab(text: title)).ToList())))))))));

        Finds.Nothing(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));

        tester.Tap(Find.ByKey(new ValueKey<string>("Add tab"))); // +1
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));

        tester.Tap(Find.ByKey(new ValueKey<string>("Add tab"))); // +2
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Tab 2"));

        tester.Tap(Find.ByKey(new ValueKey<string>("Remove tab"))); // -2
        tester.Tap(Find.ByKey(new ValueKey<string>("Remove tab"))); // -1
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));
    }

    [Fact(DisplayName = "TabBar - updating to and from zero tabs")]
    public void TabBarUpdatingToAndFromZeroTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/68962.
        List<string> tabTitles = [];
        TabController tabController = CreateTabController(length: tabTitles.Count, vsync: new TestVSync());

        void OnTabAdd(StateSetter setState)
        {
            setState(() =>
            {
                tabTitles.Add($"Tab {tabTitles.Count + 1}");
                tabController = CreateTabController(length: tabTitles.Count, vsync: new TestVSync());
            });
        }

        void OnTabRemove(StateSetter setState)
        {
            setState(() =>
            {
                tabTitles.RemoveAt(tabTitles.Count - 1);
                tabController = CreateTabController(length: tabTitles.Count, vsync: new TestVSync());
            });
        }

        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    appBar: new AppBar(
                        actions: [
                            new TextButton(
                                key: new ValueKey<string>("Add tab"),
                                child: new Text("Add tab"),
                                onPressed: () => OnTabAdd(setState)),
                            new TextButton(
                                key: new ValueKey<string>("Remove tab"),
                                child: new Text("Remove tab"),
                                onPressed: () => OnTabRemove(setState)),
                        ],
                        bottom: new PreferredSize(
                            preferredSize: Size.FromHeight(40.0),
                            child: new Expanded(
                                child: new TabBar(
                                    controller: tabController,
                                    tabs: tabTitles.Select(title => new Tab(text: title)).ToList()))))))));

        Finds.Nothing(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Add tab"));
        tester.Tap(Find.ByKey(new ValueKey<string>("Add tab")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));

        tester.Tap(Find.ByKey(new ValueKey<string>("Remove tab")));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Tab 1"));
    }

    [Fact(
        DisplayName = "TabBar expands vertically to accommodate the Icon and child Text() pair the same amount "
            + "it would expand for Icon and text pair.")]
    public void TabBarExpandsVerticallyAccommodateIconChildTextPairSameAmountItWouldExpandForIconTextPair()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabListWithText = [new Tab(icon: new Icon(Icons.Notifications), text: "Test")];
        List<Widget> tabListWithTextChild = [new Tab(icon: new Icon(Icons.Notifications), child: new Text("Test"))];

        var tabBarWithText = new TabBar(tabs: tabListWithText);
        var tabBarWithTextChild = new TabBar(tabs: tabListWithTextChild);

        Assert.Equal((Size)tabBarWithTextChild.PreferredSize, (Size)tabBarWithText.PreferredSize);
    }

    [Fact(DisplayName = "Setting TabController index should make TabBar indicator immediately pop into the position")]
    public void SettingTabControllerIndexShouldMakeTabBarIndicatorImmediatelyPopIntoThePosition()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Tab> tabs = [new Tab(text: "A"), new Tab(text: "B"), new Tab(text: "C")];
        var indicatorColor = new Color(0xFFFF0000);
        TabController tabController = null!;

        Widget BuildTabControllerFrame(BuildContext context, TabController controller)
        {
            tabController = controller;
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(controller: controller, tabs: tabs, indicatorColor: indicatorColor)),
                    body: new TabBarView(
                        controller: controller,
                        children: tabs.Select(tab => new Center(child: new Text(tab.Text!))).ToList())));
        }

        tester.PumpWidget(new TabControllerFrame(builder: BuildTabControllerFrame, length: tabs.Count));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<TabBar>());
        var canvas = new TabIndicatorRecordingCanvas(indicatorColor);
        var context = new TestRecordingPaintingContext(canvas);

        box.Paint(context, Offset.Zero);
        double expectedIndicatorLeft = canvas.IndicatorRect.Left;

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        void PageControllerListener()
        {
            // Whenever TabBarView scrolls due to changing TabController's index,
            // check if indicator stays idle in its expectedIndicatorLeft
            box.Paint(context, Offset.Zero);
            Assert.Equal(expectedIndicatorLeft, canvas.IndicatorRect.Left);
        }

        // Moving from index 0 to 2 (distanced tabs)
        tabController.Index = 2;
        box.Paint(context, Offset.Zero);
        expectedIndicatorLeft = canvas.IndicatorRect.Left;
        pageController.AddListener(PageControllerListener);
        tester.PumpAndSettle();

        // Moving from index 2 to 1 (neighboring tabs)
        tabController.Index = 1;
        box.Paint(context, Offset.Zero);
        expectedIndicatorLeft = canvas.IndicatorRect.Left;
        tester.PumpAndSettle();
        pageController.RemoveListener(PageControllerListener);
    }

    [Fact(DisplayName = "Setting BouncingScrollPhysics on TabBarView does not include ClampingScrollPhysics")]
    public void SettingBouncingScrollPhysicsOnTabBarViewDoesNotIncludeClampingScrollPhysics()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/57708
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 10,
                child: new Scaffold(
                    body: new TabBarView(
                        physics: new BouncingScrollPhysics(),
                        children: [
                            .. Enumerable.Range(0, 10).Select(i => new Center(child: new Text($"index {i}"))),
                        ])))));

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        Assert.False($"{pageView.Physics}".Contains("ClampingScrollPhysics"));
    }

    [Fact(DisplayName = "TabController.offset changes reflect labelColor")]
    public void TabControllerOffsetChangesReflectLabelColor()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController controller = CreateTabController(vsync: new TestVSync(), length: 2);

        Color firstColor = null!;
        Color secondColor = null!;

        Widget BuildTabBar(bool stateColor = false)
        {
            Color labelColor = stateColor
                ? WidgetStateColor.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.White;
                    }
                    else
                    {
                        // this is a third color to also test if unselectedLabelColor
                        // is ignored when labelColor is WidgetStateColor
                        return MaterialColors.Transparent;
                    }
                })
                : MaterialColors.White;

            return Boilerplate(
                child: new TabBar(
                    controller: controller,
                    labelColor: labelColor,
                    unselectedLabelColor: MaterialColors.Black,
                    tabs: [
                        new Builder(builder: context =>
                        {
                            firstColor = DefaultTextStyle.Of(context).Style.Color!;
                            return new Text("First");
                        }),
                        new Builder(builder: context =>
                        {
                            secondColor = DefaultTextStyle.Of(context).Style.Color!;
                            return new Text("Second");
                        }),
                    ]));
        }

        void TestLabelColor(Color selectedColor, Color unselectedColor)
        {
            Assert.Equal(selectedColor, firstColor);
            Assert.Equal(unselectedColor, secondColor);

            controller.Offset = 0.6;
            tester.Pump();

            Assert.Equal(Color.Lerp(selectedColor, unselectedColor, 0.6), firstColor);
            Assert.Equal(Color.Lerp(unselectedColor, selectedColor, 0.6), secondColor);

            controller.Index = 1;
            tester.Pump();

            Assert.Equal(unselectedColor, firstColor);
            Assert.Equal(selectedColor, secondColor);

            controller.Offset = 0.6;
            tester.Pump();

            Assert.Equal(unselectedColor, firstColor);
            Assert.Equal(selectedColor, secondColor);

            controller.Offset = -0.6;
            tester.Pump();

            Assert.Equal(Color.Lerp(selectedColor, unselectedColor, 0.4), firstColor);
            Assert.Equal(Color.Lerp(unselectedColor, selectedColor, 0.4), secondColor);
        }

        tester.PumpWidget(BuildTabBar());
        TestLabelColor(selectedColor: MaterialColors.White, unselectedColor: MaterialColors.Black);

        // reset
        controller.Index = 0;
        tester.Pump();

        tester.PumpWidget(BuildTabBar(stateColor: true));
        TestLabelColor(selectedColor: MaterialColors.White, unselectedColor: MaterialColors.Transparent);
    }

    [Fact(DisplayName = "No crash on dispose")]
    public void NoCrashOnDispose()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 3,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [
                                new Tab(icon: new Icon(Icons.DirectionsCar)),
                                new Tab(icon: new Icon(Icons.DirectionsTransit)),
                                new Tab(icon: new Icon(Icons.DirectionsBike)),
                            ]),
                        title: new Text("Tabs Demo")),
                    body: new TabBarView(
                        children: [
                            new Icon(Icons.DirectionsCar),
                            new Icon(Icons.DirectionsTransit),
                            new Icon(Icons.DirectionsBike),
                        ])))));
        tester.Tap(Find.ByIcon(Icons.DirectionsBike));
        // No crash on dispose.
        Assert.Null(tester.TakeException());
    }

    [Fact(
        DisplayName = "TabController's animation value should be in sync with TabBarView's scroll value when "
            + "user interrupts ballistic scroll")]
    public void TabControllersAnimationValueInSyncWithTabBarViewsScrollValueUserInterruptsBallisticScroll()
    {
        using FrameworkDartTester tester = CreateTester();
        TabController tabController = CreateTabController(vsync: new TestVSync(), length: 3);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Expand(
                child: new Center(
                    child: SizedBox.Square(
                        dimension: 400.0,
                        child: new TabBarView(
                            controller: tabController,
                            children: [
                                new Center(child: new Text("0")),
                                new Center(child: new Text("1")),
                                new Center(child: new Text("2")),
                            ]))))));

        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        ScrollPosition position = pageController.Position;

        Assert.Equal(0, tabController.Index);
        Assert.Equal(0.0, position.Pixels);

        pageController.JumpTo(300.0);
        tester.Pump();
        Assert.Equal(pageController.Page, tabController.Animation!.Value);

        // Touch TabBarView while ballistic scrolling is happening and
        // check if tabController's animation value properly follows page value.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<PageView>()),
            PointerDeviceKind.Touch);
        tester.Pump();
        Assert.Equal(pageController.Page, tabController.Animation!.Value);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Does not instantiate intermediate tabs during animation")]
    public void DoesNotInstantiateIntermediateTabsDuringAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/14316.
        List<string> log = [];
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 5,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [
                                new Tab(text: "car"),
                                new Tab(text: "transit"),
                                new Tab(text: "bike"),
                                new Tab(text: "boat"),
                                new Tab(text: "bus"),
                            ]),
                        title: new Text("Tabs Test")),
                    body: new TabBarView(
                        children: [
                            new TabBody(index: 0, log: log),
                            new TabBody(index: 1, log: log),
                            new TabBody(index: 2, log: log),
                            new TabBody(index: 3, log: log),
                            new TabBody(index: 4, log: log),
                        ])))));

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("3"));
        Assert.Equal(new string[] { "init: 0" }, log);

        tester.Tap(Find.Text("boat"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("3"));

        // No other tab got instantiated during the animation.
        Assert.Equal(new string[] { "init: 0", "init: 3", "dispose: 0" }, log);
    }

    [Fact(
        DisplayName = "TabController's animation value should be updated when TabController's index >= tabs's "
            + "length")]
    public void TabControllersAnimationValueShouldBeUpdatedWhenTabControllersIndexTabssLength()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for the issue brought up here
        // https://github.com/flutter/flutter/issues/79226
        List<string> tabs = ["A", "B", "C"];
        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new DefaultTabController(
                    length: tabs.Count,
                    child: new Scaffold(
                        appBar: new AppBar(
                            bottom: new TabBar(
                                tabs: tabs.Select(Widget (string tab) => new Tab(text: tab)).ToList()),
                            actions: [
                                new TextButton(
                                    child: new Text("Remove Last Tab"),
                                    onPressed: () => setState(() => tabs.RemoveAt(tabs.Count - 1))),
                            ]),
                        body: new TabBarView(
                            children: tabs
                                .Select(Widget (string tab) => new Tab(text: $"Tab child {tab}"))
                                .ToList()))))));

        TabController GetController() => DefaultTabController.Of(tester.Element(Find.Text("B")));
        TabController controller = GetController();

        controller.AnimateTo(2, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(300));

        controller = GetController();
        Assert.Equal(2, controller.Index);
        Assert.Equal(2, controller.Animation!.Value);

        tester.Tap(Find.Text("Remove Last Tab"));
        tester.PumpAndSettle();

        controller = GetController();
        Assert.Equal(1, controller.Index);
        Assert.Equal(1, controller.Animation!.Value);
    }

    [Fact(DisplayName = "Tab preferredSize gives correct value")]
    public void TabPreferredSizeGivesCorrectValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Row(
                    children: [
                        new Tab(icon: new Icon(Icons.Message)),
                        new Tab(text: "Two"),
                        new Tab(text: "Three", icon: new Icon(Icons.Chat)),
                    ]))));

        Tab firstTab = tester.Widget<Tab>(Find.WidgetWithIcon<Tab>(Icons.Message));
        Tab secondTab = tester.Widget<Tab>(Find.WidgetWithText<Tab>("Two"));
        Tab thirdTab = tester.Widget<Tab>(Find.WidgetWithText<Tab>("Three"));

        Assert.Equal(Size.FromHeight(46.0), (Size)firstTab.PreferredSize);
        Assert.Equal(Size.FromHeight(46.0), (Size)secondTab.PreferredSize);
        Assert.Equal(Size.FromHeight(72.0), (Size)thirdTab.PreferredSize);
    }

    [Fact(DisplayName = "TabBar preferredSize gives correct value when there are both icon and text in tabs")]
    public void TabBarPreferredSizeGivesCorrectValueWhenThereAreBothIconAndTextInTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 5,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [
                                new Tab(text: "car"),
                                new Tab(text: "transit"),
                                new Tab(text: "bike"),
                                new Tab(text: "boat", icon: new Icon(Icons.Message)),
                                new Tab(text: "bus"),
                            ]),
                        title: new Text("Tabs Test"))))));

        TabBar tabBar = tester.Widget<TabBar>(Find.WidgetWithText<TabBar>("car"));

        Assert.Equal(Size.FromHeight(74.0), (Size)tabBar.PreferredSize);
    }

    [Fact(DisplayName = "TabBar preferredSize gives correct value when there is only icon or text in tabs")]
    public void TabBarPreferredSizeGivesCorrectValueWhenThereIsOnlyIconOrTextInTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 5,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [
                                new Tab(text: "car"),
                                new Tab(icon: new Icon(Icons.Message)),
                                new Tab(text: "bike"),
                                new Tab(icon: new Icon(Icons.Chat)),
                                new Tab(text: "bus"),
                            ]),
                        title: new Text("Tabs Test"))))));

        TabBar tabBar = tester.Widget<TabBar>(Find.WidgetWithText<TabBar>("car"));

        Assert.Equal(Size.FromHeight(48.0), (Size)tabBar.PreferredSize);
    }

    [Fact(DisplayName = "Tabs are given uniform padding in case of few tabs having both text and icon")]
    public void TabsAreGivenUniformPaddingInCaseOfFewTabsHavingBothTextAndIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsetsGeometry expectedPaddingAdjusted = EdgeInsets.Symmetric(vertical: 13.0, horizontal: 16.0);
        EdgeInsetsGeometry expectedPaddingDefault = EdgeInsets.Symmetric(horizontal: 16.0);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        controller: CreateTabController(length: 3, vsync: new TestVSync()),
                        tabs: [
                            new Tab(text: "Tab 1", icon: new Icon(Icons.PlusOne)),
                            new Tab(text: "Tab 2"),
                            new Tab(text: "Tab 3"),
                        ])))));

        Padding tabOne = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 1").First);
        Padding tabTwo = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 2").First);
        Padding tabThree = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 3").First);

        Assert.Equal(expectedPaddingDefault, tabOne.Insets);
        Assert.Equal(expectedPaddingAdjusted, tabTwo.Insets);
        Assert.Equal(expectedPaddingAdjusted, tabThree.Insets);
    }

    [Fact(DisplayName = "Tabs are given uniform padding when labelPadding is given")]
    public void TabsAreGivenUniformPaddingWhenLabelPaddingIsGiven()
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsetsGeometry labelPadding = EdgeInsets.Symmetric(vertical: 10.0, horizontal: 20.0);
        EdgeInsetsGeometry expectedPaddingAdjusted = EdgeInsets.Symmetric(vertical: 23.0, horizontal: 20.0);
        EdgeInsetsGeometry expectedPaddingDefault = EdgeInsets.Symmetric(vertical: 10.0, horizontal: 20.0);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        labelPadding: labelPadding,
                        controller: CreateTabController(length: 3, vsync: new TestVSync()),
                        tabs: [
                            new Tab(text: "Tab 1", icon: new Icon(Icons.PlusOne)),
                            new Tab(text: "Tab 2"),
                            new Tab(text: "Tab 3"),
                        ])))));

        Padding tabOne = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 1").First);
        Padding tabTwo = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 2").First);
        Padding tabThree = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 3").First);

        Assert.Equal(expectedPaddingDefault, tabOne.Insets);
        Assert.Equal(expectedPaddingAdjusted, tabTwo.Insets);
        Assert.Equal(expectedPaddingAdjusted, tabThree.Insets);
    }

    [Fact(DisplayName = "Tabs are given uniform padding TabBarTheme.labelPadding is given")]
    public void TabsAreGivenUniformPaddingTabBarThemeLabelPaddingIsGiven()
    {
        using FrameworkDartTester tester = CreateTester();
        EdgeInsetsGeometry labelPadding = EdgeInsets.Symmetric(vertical: 15.0, horizontal: 20);
        EdgeInsetsGeometry expectedPaddingAdjusted = EdgeInsets.Symmetric(vertical: 28.0, horizontal: 20.0);
        EdgeInsetsGeometry expectedPaddingDefault = EdgeInsets.Symmetric(vertical: 15.0, horizontal: 20.0);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(LabelPadding: labelPadding)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        controller: CreateTabController(length: 3, vsync: new TestVSync()),
                        tabs: [
                            new Tab(text: "Tab 1", icon: new Icon(Icons.PlusOne)),
                            new Tab(text: "Tab 2"),
                            new Tab(text: "Tab 3"),
                        ])))));

        Padding tabOne = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 1").First);
        Padding tabTwo = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 2").First);
        Padding tabThree = tester.Widget<Padding>(Find.WidgetWithText<Padding>("Tab 3").First);

        Assert.Equal(expectedPaddingDefault, tabOne.Insets);
        Assert.Equal(expectedPaddingAdjusted, tabTwo.Insets);
        Assert.Equal(expectedPaddingAdjusted, tabThree.Insets);
    }

    [Fact(DisplayName = "Change tab bar height")]
    public void ChangeTabBarHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new DefaultTabController(
                length: 4,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [
                                new Tab(
                                    icon: new Icon(Icons.Check, size: 40),
                                    height: 85,
                                    child: new Text("1 - OK", style: new TextStyle(FontSize: 25))),
                                new Tab(height: 85, child: new Text("2 - OK", style: new TextStyle(FontSize: 25))),
                                new Tab(icon: new Icon(Icons.Done, size: 40), height: 85),
                                new Tab(text: "4 - OK", height: 85),
                            ]))))));
        Tab firstTab = tester.Widget<Tab>(Find.WidgetWithIcon<Tab>(Icons.Check));
        Tab secTab = tester.Widget<Tab>(Find.WidgetWithText<Tab>("2 - OK"));
        Tab thirdTab = tester.Widget<Tab>(Find.WidgetWithIcon<Tab>(Icons.Done));
        Tab fourthTab = tester.Widget<Tab>(Find.WidgetWithText<Tab>("4 - OK"));
        Assert.Equal(85, firstTab.PreferredSize.Height);
        Assert.Equal(85, firstTab.Height);
        Assert.Equal(85, secTab.Height);
        Assert.Equal(85, thirdTab.Height);
        Assert.Equal(85, fourthTab.Height);
    }

    [Fact(DisplayName = "Change tab bar height 2")]
    public void ChangeTabBarHeight2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 1,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [
                                new Tab(icon: new Icon(Icons.Check, size: 40), text: "1 - OK", height: 85),
                            ]))))));
        Tab firstTab = tester.Widget<Tab>(Find.WidgetWithIcon<Tab>(Icons.Check));
        Assert.Equal(85, firstTab.Height);
    }

    [Fact(DisplayName = "Test semantics of TabPageSelector")]
    public void TestSemanticsOfTabPageSelector()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        TabController controller = CreateTabController(vsync: new TestVSync(), length: 2);

        tester.PumpWidget(Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        controller: controller,
                        indicatorWeight: 30.0,
                        tabs: [new Tab(text: "TAB1"), new Tab(text: "TAB2")]),
                    new Flexible(
                        child: new TabBarView(
                            controller: controller,
                            children: [new Text("PAGE1"), new Text("PAGE2")])),
                    new Expanded(child: new TabPageSelector(controller: controller)),
                ])));

        var expectedSemantics = TestSemantics.Root(
            children: [
                TestSemantics.RootChild(
                    rect: TestSemantics.FullScreen,
                    children: [
                        new TestSemantics(
                            role: SemanticsRole.TabBar,
                            children: [
                                new TestSemantics(
                                    label: $"TAB1{(false ? "" : "\nTab 1 of 2")}",
                                    flags: SemanticsFlags.IsFocusable | SemanticsFlags.IsSelected
                                        | SemanticsFlags.HasSelectedState,
                                    rect: TestSemantics.FullScreen,
                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                    role: SemanticsRole.Tab),
                                new TestSemantics(
                                    label: $"TAB2{(false ? "" : "\nTab 2 of 2")}",
                                    flags: SemanticsFlags.IsFocusable | SemanticsFlags.HasSelectedState,
                                    rect: TestSemantics.FullScreen,
                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                    role: SemanticsRole.Tab),
                            ]),
                        new TestSemantics(
                            rect: TestSemantics.FullScreen,
                            children: [
                                new TestSemantics(
                                    rect: TestSemantics.FullScreen,
                                    actions: SemanticsActions.ScrollLeft,
                                    children: [
                                        new TestSemantics(
                                            rect: TestSemantics.FullScreen,
                                            label: "PAGE1",
                                            role: SemanticsRole.TabPanel),
                                    ]),
                            ]),
                        new TestSemantics(label: "Tab 1 of 2", textDirection: TextDirection.Ltr),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreRect: true, ignoreTransform: true, ignoreId: true);

        semantics.Dispose();
    }

    [Fact(
        DisplayName = "Change the TabController should make both TabBar and TabBarView return to the initial "
            + "index.")]
    public void ChangeTheTabControllerShouldMakeBothTabBarAndTabBarViewReturnToTheInitialIndex()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/93237
        Widget BuildFrame(TabController controller, bool showLast) => Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        controller: controller,
                        tabs: [
                            new Tab(text: "one"),
                            new Tab(text: "two"),
                            .. (Tab[])(showLast ? [new Tab(text: "three")] : []),
                        ]),
                    new Flexible(
                        child: new TabBarView(
                            controller: controller,
                            children: [
                                new Text("PAGE1"),
                                new Text("PAGE2"),
                                .. (Widget[])(showLast ? [new Text("PAGE3")] : []),
                            ])),
                ]));

        TabController controller1 = CreateTabController(vsync: new TestVSync(), length: 3);

        TabController controller2 = CreateTabController(vsync: new TestVSync(), length: 2);

        TabController controller3 = CreateTabController(vsync: new TestVSync(), length: 3);

        tester.PumpWidget(BuildFrame(controller1, showLast: true));
        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        tester.Tap(Find.Text("three"));
        tester.PumpAndSettle();
        Assert.Equal(2, controller1.Index);
        Assert.Equal(2, pageController.Page);

        // Change TabController from 3 items to 2.
        tester.PumpWidget(BuildFrame(controller2, showLast: false));
        tester.PumpAndSettle();
        Assert.Equal(0, controller2.Index);
        Assert.Equal(0, pageController.Page);

        // Change TabController from 2 items to 3.
        tester.PumpWidget(BuildFrame(controller3, showLast: true));
        tester.PumpAndSettle();
        Assert.Equal(0, controller3.Index);
        Assert.Equal(0, pageController.Page);

        tester.Tap(Find.Text("three"));
        tester.PumpAndSettle();

        Assert.Equal(2, controller3.Index);
        Assert.Equal(2, pageController.Page);
    }

    [Fact(DisplayName = "Do not crash when the new TabController.index is longer than the old length.")]
    public void DoNotCrashWhenTheNewTabControllerIndexIsLongerThanTheOldLength()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/97441
        Widget BuildFrame(TabController controller, bool showLast) => Boilerplate(
            child: new Column(
                children: [
                    new TabBar(
                        controller: controller,
                        tabs: [
                            new Tab(text: "one"),
                            new Tab(text: "two"),
                            .. (Tab[])(showLast ? [new Tab(text: "three")] : []),
                        ]),
                    new Flexible(
                        child: new TabBarView(
                            controller: controller,
                            children: [
                                new Text("PAGE1"),
                                new Text("PAGE2"),
                                .. (Widget[])(showLast ? [new Text("PAGE3")] : []),
                            ])),
                ]));

        TabController controller1 = CreateTabController(vsync: new TestVSync(), length: 3);

        TabController controller2 = CreateTabController(vsync: new TestVSync(), length: 2);

        tester.PumpWidget(BuildFrame(controller1, showLast: true));
        PageView pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        PageController pageController = pageView.Controller!;
        tester.Tap(Find.Text("three"));
        tester.PumpAndSettle();
        Assert.Equal(2, controller1.Index);
        Assert.Equal(2, pageController.Page);

        // Change TabController from controller1 to controller2.
        tester.PumpWidget(BuildFrame(controller2, showLast: false));
        tester.PumpAndSettle();
        pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        pageController = pageView.Controller!;
        Assert.Equal(0, controller2.Index);
        Assert.Equal(0, pageController.Page);

        // Change TabController back to 'controller1' whose index is 2.
        tester.PumpWidget(BuildFrame(controller1, showLast: true));
        tester.PumpAndSettle();
        pageView = tester.Widget<PageView>(Find.ByType<PageView>());
        pageController = pageView.Controller!;
        Assert.Equal(2, controller1.Index);
        Assert.Equal(2, pageController.Page);
    }

    [Fact(DisplayName = "TabBar InkWell splashFactory and overlayColor")]
    public void TabBarInkWellSplashFactoryAndOverlayColor()
    {
        using FrameworkDartTester tester = CreateTester();
        InteractiveInkFeatureFactory splashFactory = NoSplash.SplashFactory;
        WidgetStateProperty<Color?> overlayColor = WidgetStateProperty<Color?>.ResolveWith(
            states => MaterialColors.Transparent);

        // TabBarTheme splashFactory and overlayColor
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                tabBarTheme: new TabBarThemeData(SplashFactory: splashFactory, OverlayColor: overlayColor)),
            home: new DefaultTabController(
                length: 1,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [new Container(width: 100, height: 100, color: MaterialColors.Green)]))))));

        Assert.Equal(splashFactory, tester.Widget<InkWell>(Find.ByType<InkWell>()).SplashFactory);
        Assert.Equal(overlayColor, tester.Widget<InkWell>(Find.ByType<InkWell>()).OverlayColor);

        // TabBar splashFactory and overlayColor
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 1,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            splashFactory: splashFactory,
                            overlayColor: overlayColor,
                            tabs: [new Container(width: 100, height: 100, color: MaterialColors.Green)]))))));
        tester.PumpAndSettle(); // theme animation
        Assert.Equal(splashFactory, tester.Widget<InkWell>(Find.ByType<InkWell>()).SplashFactory);
        Assert.Equal(overlayColor, tester.Widget<InkWell>(Find.ByType<InkWell>()).OverlayColor);
    }

    [Fact(DisplayName = "splashBorderRadius is passed to InkWell.borderRadius")]
    public void SplashBorderRadiusIsPassedToInkWellBorderRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xfff44336);
        const double radius = 20;
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 1,
                child: new TabBar(
                    overlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Hovered))
                        {
                            return hoverColor;
                        }

                        return MaterialColors.Black54;
                    }),
                    splashBorderRadius: BorderRadius.All(Radius.Circular(radius)),
                    tabs: [new Tab(child: new Text(""))]))));
        tester.PumpAndSettle();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Tab>()));
        tester.PumpAndSettle();
        RenderObject @object = tester.AllRenderObjects.First(
            element => element is RenderInkFeatures);
        PaintAssert.Paints(
            @object,
            PaintPattern.Paints.RRect(
                color: hoverColor,
                rrect: RRect.FromRectAndRadius(tester.GetRect(Find.ByType<InkWell>()), Radius.Circular(radius))));
        gesture.RemovePointer();
    }

    [Fact(DisplayName = "No crash if TabBar build called before didUpdateWidget with SliverAppBar")]
    public void NoCrashIfTabBarBuildCalledBeforeDidUpdateWidgetWithSliverAppBar()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/154484.
        List<string> tabs = [];

        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new DefaultTabController(
                    length: tabs.Count,
                    child: new Scaffold(
                        body: new CustomScrollView(
                            slivers: [
                                new SliverAppBar(
                                    actions: [
                                        new TextButton(
                                            child: new Text("Add Tab"),
                                            onPressed: () => setState(() => tabs.Add($"Tab {tabs.Count + 1}"))),
                                    ],
                                    bottom: new TabBar(tabs: tabs.Select(tab => new Tab(text: tab)).ToList())),
                            ]))))));

        // Initializes with zero tabs.
        Finds.Nothing(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));

        // No crash after tabs added.
        tester.Tap(Find.Text("Add Tab"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.Nothing(Find.Text("Tab 2"));
        Assert.Null(tester.TakeException());
    }

    [Fact(
        DisplayName = "Do not crash if the controller and TabBarView are updated at different phases(build and "
            + "layout) of the same frame")]
    public void DoNotCrashIfTheControllerAndTabBarViewAreUpdatedAtDifferentPhasesBuildAndLayoutOfTheSameFrame()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/104994.
        List<string> tabTextContent = [];

        tester.PumpWidget(new MaterialApp(
            home: new StatefulBuilder(
                builder: (context, setState) => new DefaultTabController(
                    length: tabTextContent.Count,
                    child: new Scaffold(
                        appBar: new AppBar(
                            title: new Text("Default TabBar Preview"),
                            bottom: tabTextContent.Any()
                                ? new TabBar(
                                    isScrollable: true,
                                    tabs: tabTextContent.Select(textContent => new Tab(text: textContent)).ToList())
                                : null),
                        body: new LayoutBuilder(
                            builder: (_, _) => tabTextContent.Any()
                                ? new TabBarView(
                                    children: tabTextContent.Select(
                                        textContent => new Tab(text: $"{textContent}'s view")).ToList())
                                : new Center(child: new Text("No tabs"))),
                        bottomNavigationBar: new BottomAppBar(
                            child: new Row(
                                mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                                children: [
                                    new IconButton(
                                        key: new ValueKey<string>("Add tab"),
                                        icon: new Icon(Icons.Add),
                                        onPressed: () => setState(
                                            () => tabTextContent = With<List<string>>(
                                                [.. tabTextContent],
                                                it => it.Add($"Tab {tabTextContent.Count + 1}")))),
                                    new IconButton(
                                        key: new ValueKey<string>("Delete tab"),
                                        icon: new Icon(Icons.Delete),
                                        onPressed: () => setState(
                                            () => tabTextContent = With<List<string>>(
                                                [.. tabTextContent],
                                                it => it.RemoveAt(it.Count - 1)))),
                                ])))))));

        // Initializes with zero tabs properly
        Finds.OneWidget(Find.Text("No tabs"));
        tester.Tap(Find.ByKey(new ValueKey<string>("Add tab")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Tab 1's view"));

        // Dynamically updates to zero tabs properly
        tester.Tap(Find.ByKey(new ValueKey<string>("Delete tab")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("No tabs"));
    }

    [DebugOnlyFact(DisplayName = "Throw if the controller's length mismatch the tabs count")]
    public void ThrowIfTheControllersLengthMismatchTheTabsCount()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 2,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [new Container(width: 100, height: 100, color: MaterialColors.Green)]))))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Throw if the controller's length mismatch the TabBarView‘s children count")]
    public void ThrowIfTheControllersLengthMismatchTheTabBarViewsChildrenCount()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 1,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            tabs: [new Container(width: 100, height: 100, color: MaterialColors.Green)])),
                    body: new TabBarView(
                        children: [
                            new Icon(Icons.DirectionsCar),
                            new Icon(Icons.DirectionsTransit),
                            new Icon(Icons.DirectionsBike),
                        ])))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "Tab has correct selected/unselected hover color")]
    public void TabHasCorrectSelectedUnselectedHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var theme = new ThemeData();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(BuildFrame(tabs: tabs, value: "C", useMaterial3: theme.UseMaterial3));

        tester.PumpAndSettle();
        RenderObject inkFeatures = tester.AllRenderObjects.First(
            @object => @object is RenderInkFeatures);
        PaintAssert.DoesNotPaint(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));
        PaintAssert.DoesNotPaint(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));

        // Start hovering unselected tab.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Tab>().First));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.08)));

        // Start hovering selected tab.
        gesture.MoveTo(tester.GetCenter(Find.ByType<Tab>().Last));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));
    }

    [Fact(DisplayName = "Tab has correct selected/unselected focus color")]
    public void TabHasCorrectSelectedUnselectedFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var theme = new ThemeData();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(new MaterialApp(
            home: BuildFrame(tabs: tabs, value: "B", useMaterial3: theme.UseMaterial3)));

        tester.PumpAndSettle();
        RenderObject inkFeatures = tester.AllRenderObjects.First(
            @object => @object is RenderInkFeatures);
        PaintAssert.DoesNotPaint(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.1)));
        PaintAssert.DoesNotPaint(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(FocusManager.Instance.PrimaryFocus?.HasPrimaryFocus);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.1)));

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(FocusManager.Instance.PrimaryFocus?.HasPrimaryFocus);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));
    }

    [Fact(DisplayName = "Tab has correct selected/unselected pressed color")]
    public void TabHasCorrectSelectedUnselectedPressedColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B", "C"];

        tester.PumpWidget(new MaterialApp(
            home: BuildFrame(tabs: tabs, value: "B", useMaterial3: theme.UseMaterial3)));

        tester.PumpAndSettle();
        RenderObject inkFeatures = tester.AllRenderObjects.First(
            @object => @object is RenderInkFeatures);
        PaintAssert.DoesNotPaint(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));

        // Press unselected tab.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("A")), PointerDeviceKind.Touch);
        tester.PumpAndSettle(); // Let the press highlight animation finish.
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));

        // Release pressed gesture.
        gesture.Up();
        tester.PumpAndSettle();

        // Press selected tab.
        gesture = tester.StartGesture(tester.GetCenter(Find.Text("B")), PointerDeviceKind.Touch);
        tester.PumpAndSettle(); // Let the press highlight animation finish.
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints.Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));
    }

    [Fact(DisplayName = "Material3 - Default TabAlignment")]
    public void Material3DefaultTabAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];
        const double tabStartOffset = 52.0;

        // Test default TabAlignment when isScrollable is false.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B"));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should fill the width of the TabBar.
        double tabOneLeft = ((tabBar.Width / 2) - tabOneRect.Width) / 2;
        Assert.Equal(tabOneLeft, tabOneRect.Left, 1e-10);
        double tabTwoRight = tabBar.Width - ((tabBar.Width / 2) - tabTwoRect.Width) / 2;
        Assert.Equal(tabTwoRight, tabTwoRect.Right, 1e-10);

        // Test default TabAlignment when isScrollable is true.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", isScrollable: true));

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar.
        tabOneLeft = MaterialConstants.TabLabelPadding.Left + tabStartOffset;
        Assert.Equal(tabOneLeft, tabOneRect.Left, 1e-10);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabStartOffset + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right, 1e-10);
    }

    [DebugOnlyFact(DisplayName = "TabAlignment.fill only supports non-scrollable tab bar")]
    public void TabAlignmentFillOnlySupportsNonScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B"];

        // Test TabAlignment.fill with non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.Fill)));

        Assert.Null(tester.TakeException());

        // Test TabAlignment.fill with scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.Fill, isScrollable: true)));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "TabAlignment.start & TabAlignment.startOffset only supports scrollable tab bar")]
    public void TabAlignmentStartTabAlignmentStartOffsetOnlySupportsScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        List<string> tabs = ["A", "B"];

        // Test TabAlignment.start with scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.Start, isScrollable: true)));

        Assert.Null(tester.TakeException());

        // Test TabAlignment.start with non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.Start)));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());

        // Test TabAlignment.startOffset with scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.StartOffset, isScrollable: true)));

        Assert.Null(tester.TakeException());

        // Test TabAlignment.startOffset with non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.StartOffset)));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "Material3 - TabAlignment updates tabs alignment (non-scrollable TabBar)")]
    public void Material3TabAlignmentUpdatesTabsAlignmentNonScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];

        // Test TabAlignment.fill (default) when isScrollable is false.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B"));

        const double availableWidth = 800.0;
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // By defaults tabs should fill the width of the TabBar.
        double tabOneLeft = ((availableWidth / 2) - tabOneRect.Width) / 2;
        Assert.Equal(tabOneLeft, tabOneRect.Left, 1e-10);
        double tabTwoRight = availableWidth - ((availableWidth / 2) - tabTwoRect.Width) / 2;
        Assert.Equal(tabTwoRight, tabTwoRect.Right, 1e-10);

        // Test TabAlignment.center when isScrollable is false.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.Center));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should not fill the width of the TabBar.
        tabOneLeft = MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left, 1e-10);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right, 1e-10);
    }

    [Fact(DisplayName = "Material3 - TabAlignment updates tabs alignment (scrollable TabBar)")]
    public void Material3TabAlignmentUpdatesTabsAlignmentScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];
        const double tabStartOffset = 52.0;

        // Test TabAlignment.startOffset (default) when isScrollable is true.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", isScrollable: true));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // By default tabs should be aligned to the start of the TabBar with
        // an horizontal offset of 52.0 pixels.
        double tabOneLeft = MaterialConstants.TabLabelPadding.Left + tabStartOffset;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        double tabTwoRight = tabStartOffset + MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);

        // Test TabAlignment.start when isScrollable is true.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", isScrollable: true, tabAlignment: TabAlignment.Start));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar.
        tabOneLeft = MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);

        // Test TabAlignment.center when isScrollable is true.
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "B",
            isScrollable: true,
            tabAlignment: TabAlignment.Center));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be centered in the TabBar.
        tabOneLeft = (tabBar.Width / 2) - tabOneRect.Width - MaterialConstants.TabLabelPadding.Right;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        tabTwoRight = (tabBar.Width / 2) + tabTwoRect.Width + MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);

        // Test TabAlignment.startOffset when isScrollable is true.
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "B",
            isScrollable: true,
            tabAlignment: TabAlignment.StartOffset));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar with an
        // horizontal offset of 52.0 pixels.
        tabOneLeft = MaterialConstants.TabLabelPadding.Left + tabStartOffset;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        tabTwoRight = tabStartOffset + MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
    }

    [Fact(DisplayName = "Material3 - TabAlignment.start & TabAlignment.startOffset respects TextDirection.rtl")]
    public void Material3TabAlignmentStartTabAlignmentStartOffsetRespectsTextDirectionRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];
        const double tabStartOffset = 52.0;

        // Test TabAlignment.startOffset (default) when isScrollable is true.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", isScrollable: true, textDirection: TextDirection.Rtl));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar with an
        // horizontal offset of 52.0 pixels.
        double tabOneRight = tabBar.Width - MaterialConstants.TabLabelPadding.Right - tabStartOffset;
        Assert.Equal(tabOneRight, tabOneRect.Right);
        double tabTwoLeft = tabBar.Width - tabStartOffset - MaterialConstants.TabLabelPadding.Horizontal
            - tabOneRect.Width
            - MaterialConstants.TabLabelPadding.Right
            - tabTwoRect.Width;
        Assert.Equal(tabTwoLeft, tabTwoRect.Left);

        // Test TabAlignment.start when isScrollable is true.
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "B",
            isScrollable: true,
            tabAlignment: TabAlignment.Start,
            textDirection: TextDirection.Rtl));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar.
        tabOneRight = tabBar.Width - MaterialConstants.TabLabelPadding.Right;
        Assert.Equal(tabOneRight, tabOneRect.Right);
        tabTwoLeft = tabBar.Width - MaterialConstants.TabLabelPadding.Horizontal - tabOneRect.Width
            - MaterialConstants.TabLabelPadding.Left
            - tabTwoRect.Width;
        Assert.Equal(tabTwoLeft, tabTwoRect.Left);

        // Test TabAlignment.startOffset when isScrollable is true.
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: "B",
            isScrollable: true,
            tabAlignment: TabAlignment.StartOffset,
            textDirection: TextDirection.Rtl));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar with an
        // horizontal offset of 52.0 pixels.
        tabOneRight = tabBar.Width - MaterialConstants.TabLabelPadding.Right - tabStartOffset;
        Assert.Equal(tabOneRight, tabOneRect.Right);
        tabTwoLeft = tabBar.Width - tabStartOffset - MaterialConstants.TabLabelPadding.Horizontal - tabOneRect.Width
            - MaterialConstants.TabLabelPadding.Right
            - tabTwoRect.Width;
        Assert.Equal(tabTwoLeft, tabTwoRect.Left);
    }

    [Fact(DisplayName = "Material3 - TabBar inherits the dividerColor of TabBarTheme")]
    public void Material3TabBarInheritsTheDividerColorOfTabBarTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dividerColor = MaterialColors.Yellow;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(DividerColor: dividerColor)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        controller: CreateTabController(length: 3, vsync: new TestVSync()),
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")])))));

        // Test painter's divider color.
        CustomPaint paint = tester.Widget<CustomPaint>(Find.ByType<CustomPaint>().Last);
        Assert.Equal(dividerColor, Assert.IsType<IndicatorPainter>(paint.Painter).DividerColor);
    }

    // This is a regression test for https://github.com/flutter/flutter/pull/125974#discussion_r1239089151.
    [Fact(DisplayName = "Divider can be constrained")]
    public void DividerCanBeConstrained()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dividerColor = MaterialColors.Yellow;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(DividerColor: dividerColor)),
            home: new Scaffold(
                body: new DefaultTabController(
                    length: 2,
                    child: new Center(
                        child: new ConstrainedBox(
                            constraints: new BoxConstraints(MaxWidth: 360),
                            child: new ColoredBox(
                                color: MaterialColors.Grey[200]!,
                                child: TabBar.Secondary(
                                    tabAlignment: TabAlignment.Start,
                                    isScrollable: true,
                                    tabs: [new Tab(text: "Test 1"), new Tab(text: "Test 2")]))))))));

        // Test tab bar width.
        Assert.Equal(360, tester.GetSize(Find.ByType<TabBar>()).Width);
        // Test divider width.
        Assert.Equal(360, tester.GetSize(Find.ByType<CustomPaint>().At(1)).Width);
    }

    [Fact(DisplayName = "TabBar labels use colors from labelStyle & unselectedLabelStyle")]
    public void TabBarLabelsUseColorsFromLabelStyleUnselectedLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        const string tab1 = "Tab 1";
        const string tab2 = "Tab 2";

        var labelStyle = new TextStyle(Color: new Color(0xff0000ff), FontStyle: FontStyle.Italic);
        var unselectedLabelStyle = new TextStyle(Color: new Color(0x950000ff), FontStyle: FontStyle.Italic);

        // Test tab bar with labelStyle & unselectedLabelStyle.
        tester.PumpWidget(Boilerplate(
            child: new DefaultTabController(
                length: 2,
                child: new TabBar(
                    labelStyle: labelStyle,
                    unselectedLabelStyle: unselectedLabelStyle,
                    tabs: [new Tab(text: tab1), new Tab(text: tab2)]))));

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab1)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab2)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab1)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab2)).Text.Style!;

        // Selected tab should use the labelStyle color.
        Assert.Equal(labelStyle.Color, selectedTabIcon.Color);
        Assert.Equal(labelStyle.Color, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use the unselectedLabelStyle color.
        Assert.Equal(unselectedLabelStyle.Color, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelStyle.Color, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);
    }

    [Fact(DisplayName = "labelColor & unselectedLabelColor override labelStyle & unselectedLabelStyle colors")]
    public void LabelColorUnselectedLabelColorOverrideLabelStyleUnselectedLabelStyleColors()
    {
        using FrameworkDartTester tester = CreateTester();
        const string tab1 = "Tab 1";
        const string tab2 = "Tab 2";

        var labelColor = new Color(0xfff00000);
        var unselectedLabelColor = new Color(0x95ff0000);
        var labelStyle = new TextStyle(Color: new Color(0xff0000ff), FontStyle: FontStyle.Italic);
        var unselectedLabelStyle = new TextStyle(Color: new Color(0x950000ff), FontStyle: FontStyle.Italic);

        Widget BuildTabBar(Color? labelColor = null, Color? unselectedLabelColor = null) => Boilerplate(
            child: new DefaultTabController(
                length: 2,
                child: new TabBar(
                    labelColor: labelColor,
                    unselectedLabelColor: unselectedLabelColor,
                    labelStyle: labelStyle,
                    unselectedLabelStyle: unselectedLabelStyle,
                    tabs: [new Tab(text: tab1), new Tab(text: tab2)])));

        // Test tab bar with labelStyle & unselectedLabelStyle.
        tester.PumpWidget(BuildTabBar());

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab1)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab2)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab1)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab2)).Text.Style!;

        // Selected tab should use labelStyle color.
        Assert.Equal(labelStyle.Color, selectedTabIcon.Color);
        Assert.Equal(labelStyle.Color, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use unselectedLabelStyle color.
        Assert.Equal(unselectedLabelStyle.Color, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelStyle.Color, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);

        // Update tab bar with labelColor & unselectedLabelColor.
        tester.PumpWidget(BuildTabBar(labelColor: labelColor, unselectedLabelColor: unselectedLabelColor));
        tester.PumpAndSettle();

        selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab1)));
        unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(tab2)));
        selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab1)).Text.Style!;
        unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(tab2)).Text.Style!;

        // Selected tab should use the labelColor.
        Assert.Equal(labelColor, selectedTabIcon.Color);
        Assert.Equal(labelColor, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use the unselectedLabelColor.
        Assert.Equal(unselectedLabelColor, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelColor, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/140338.
    [Fact(DisplayName = "Material3 - Scrollable TabBar without a divider does not expand to full width")]
    public void Material3ScrollableTabBarWithoutADividerDoesNotExpandToFullWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildTabBar(
            Color? dividerColor = null,
            double? dividerHeight = null,
            TabAlignment? tabAlignment = null) => Boilerplate(
            child: new Center(
                child: new DefaultTabController(
                    length: 3,
                    child: new TabBar(
                        dividerColor: dividerColor,
                        dividerHeight: dividerHeight,
                        tabAlignment: tabAlignment,
                        isScrollable: true,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")]))));

        // Test default tab bar width when there is a divider and tabAlignment
        // is set to startOffset.
        tester.PumpWidget(BuildTabBar(tabAlignment: TabAlignment.Start));
        Assert.Equal(800.0, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when there is a divider and tabAlignment
        // is set to start.
        tester.PumpWidget(BuildTabBar(tabAlignment: TabAlignment.StartOffset));
        Assert.Equal(800.0, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when there is a divider and tabAlignment
        // tabAlignment is set to center.
        tester.PumpWidget(BuildTabBar(tabAlignment: TabAlignment.Center));
        Assert.Equal(800.0, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when the divider height is set to 0.0
        // and tabAlignment is set to startOffset.
        tester.PumpWidget(BuildTabBar(dividerHeight: 0.0, tabAlignment: TabAlignment.StartOffset));
        Assert.Equal(359.5, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when the divider height is set to 0.0
        // and tabAlignment is set to start.
        tester.PumpWidget(BuildTabBar(dividerHeight: 0.0, tabAlignment: TabAlignment.Start));
        Assert.Equal(307.5, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when the divider height is set to 0.0
        // and tabAlignment is set to center.
        tester.PumpWidget(BuildTabBar(dividerHeight: 0.0, tabAlignment: TabAlignment.Center));
        Assert.Equal(307.5, tester.GetSize(Find.ByType<TabBar>()).Width);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material 2 TabBar default selected/unselected text style")]
    public void Material2TabBarDefaultSelectedUnselectedTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        List<string> tabs = ["A", "B", "C"];

        const string selectedValue = "A";
        const string unSelectedValue = "C";
        tester.PumpWidget(BuildFrame(useMaterial3: false, tabs: tabs, value: selectedValue));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));

        // Test selected label text style.
        Assert.Equal(
            "Roboto",
            tester.RenderObject<RenderParagraph>(Find.Text(selectedValue)).Text.Style!.FontFamily);
        Assert.Equal(14.0, tester.RenderObject<RenderParagraph>(Find.Text(selectedValue)).Text.Style!.FontSize);
        Assert.Equal(
            theme.PrimaryTextTheme.BodyLarge!.Color,
            tester.RenderObject<RenderParagraph>(Find.Text(selectedValue)).Text.Style!.Color);

        // Test unselected label text style.
        Assert.Equal(
            "Roboto",
            tester.RenderObject<RenderParagraph>(Find.Text(unSelectedValue)).Text.Style!.FontFamily);
        Assert.Equal(14.0, tester.RenderObject<RenderParagraph>(Find.Text(unSelectedValue)).Text.Style!.FontSize);
        Assert.Equal(
            theme.PrimaryTextTheme.BodyLarge!.Color!.WithAlpha(0xB2),
            tester.RenderObject<RenderParagraph>(Find.Text(unSelectedValue)).Text.Style!.Color);
    }

    [Fact(DisplayName = "Material 2 TabBar default unselectedLabelColor inherits labelColor with 70% opacity")]
    public void Material2TabBarDefaultUnselectedLabelColorInheritsLabelColorWith70Opacity()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/pull/116273
        List<string> tabs = ["A", "B", "C"];

        const string selectedValue = "A";
        const string unSelectedValue = "C";
        var labelColor = new Color(0xff0000ff);
        tester.PumpWidget(BuildFrame(
            tabs: tabs,
            value: selectedValue,
            useMaterial3: false,
            tabBarTheme: new TabBarThemeData(LabelColor: labelColor)));
        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));

        // Test selected label color.
        Assert.Equal(labelColor, tester.RenderObject<RenderParagraph>(Find.Text(selectedValue)).Text.Style!.Color);

        // Test unselected label color.
        Assert.Equal(
            labelColor.WithAlpha(0xB2),
            tester.RenderObject<RenderParagraph>(Find.Text(unSelectedValue)).Text.Style!.Color);
    }

    [Fact(DisplayName = "Material 2 Material2 - Default TabAlignment")]
    public void Material2Material2DefaultTabAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];

        // Test default TabAlignment when isScrollable is false.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", useMaterial3: false));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should fill the width of the TabBar.
        double tabOneLeft = ((tabBar.Width / 2) - tabOneRect.Width) / 2;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        double tabTwoRight = tabBar.Width - ((tabBar.Width / 2) - tabTwoRect.Width) / 2;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);

        // Test default TabAlignment when isScrollable is true.
        tester.PumpWidget(BuildFrame(tabs: tabs, value: "B", isScrollable: true, useMaterial3: false));

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should be aligned to the start of the TabBar.
        tabOneLeft = MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
    }

    [Fact(DisplayName = "Material 2 TabBar default tab indicator (primary)")]
    public void Material2TabBarDefaultTabIndicatorPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(new MaterialApp(
            home: Boilerplate(
                useMaterial3: theme.UseMaterial3,
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(controller: controller, tabs: tabs)))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        const double indicatorWeight = 2.0;
        double indicatorY = 48 - (indicatorWeight / 2.0);
        double indicatorLeft = indicatorWeight / 2.0;
        double indicatorRight = 200.0 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: theme.IndicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "Material 2 TabBar default tab indicator (secondary)")]
    public void Material2TabBarDefaultTabIndicatorSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(new MaterialApp(
            home: Boilerplate(
                useMaterial3: theme.UseMaterial3,
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: TabBar.Secondary(controller: controller, tabs: tabs)))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        const double indicatorWeight = 2.0;
        double indicatorY = 48 - (indicatorWeight / 2.0);
        double indicatorLeft = indicatorWeight / 2.0;
        double indicatorRight = 200.0 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(
                color: theme.IndicatorColor,
                strokeWidth: indicatorWeight,
                p1: new Offset(indicatorLeft, indicatorY),
                p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "Material 2 Material2 - TabBar with padding isScrollable: true")]
    public void Material2Material2TabBarWithPaddingIsScrollableTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWeight = 2.0; // default indicator weight
        var padding = EdgeInsets.Only(left: 3.0, top: 7.0, right: 5.0, bottom: 3.0);

        List<Widget> tabs = [
            new SizedBox(key: new UniqueKey(), width: 130.0, height: 30.0),
            new SizedBox(key: new UniqueKey(), width: 140.0, height: 40.0),
            new SizedBox(key: new UniqueKey(), width: 150.0, height: 50.0),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        tester.PumpWidget(Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    padding: padding,
                    labelPadding: EdgeInsets.Zero,
                    isScrollable: true,
                    controller: controller,
                    tabs: tabs)),
            useMaterial3: false));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        double tabBarHeight = 50.0 + indicatorWeight + padding.Top + padding.Bottom; // 50 = max tab height
        Assert.Equal(tabBarHeight, tabBarBox.Size.Height);

        // Tab0 width = 130, height = 30
        double tabLeft = padding.Left;
        double tabRight = tabLeft + 130.0;
        double tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 30.0) / 2.0;
        double tabBottom = tabTop + 30.0;
        var tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[0].Key!)));

        // Tab1 width = 140, height = 40
        tabLeft = tabRight;
        tabRight = tabLeft + 140.0;
        tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 40.0) / 2.0;
        tabBottom = tabTop + 40.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[1].Key!)));

        // Tab2 width = 150, height = 50
        tabLeft = tabRight;
        tabRight = tabLeft + 150.0;
        tabTop = (tabBarHeight - indicatorWeight + (padding.Top - padding.Bottom) - 50.0) / 2.0;
        tabBottom = tabTop + 50.0;
        tabRect = Rect.FromLTRB(tabLeft, tabTop, tabRight, tabBottom);
        Assert.Equal(tabRect, tester.GetRect(Find.ByKey(tabs[2].Key!)));

        tabRight += padding.Right;
        Assert.Equal(tabRight, tabBarBox.Size.Width);
    }

    [Fact(DisplayName = "Material 2 Material2 - TabAlignment updates tabs alignment (non-scrollable TabBar)")]
    public void Material2Material2TabAlignmentUpdatesTabsAlignmentNonScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        List<string> tabs = ["A", "B"];

        // Test TabAlignment.fill (default) when isScrollable is false.
        tester.PumpWidget(new MaterialApp(theme: theme, home: BuildFrame(tabs: tabs, value: "B")));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // By default tabs should fill the width of the TabBar.
        double tabOneLeft = ((tabBar.Width / 2) - tabOneRect.Width) / 2;
        Assert.Equal(tabOneLeft, tabOneRect.Left, 1e-10);
        double tabTwoRight = tabBar.Width - ((tabBar.Width / 2) - tabTwoRect.Width) / 2;
        Assert.Equal(tabTwoRight, tabTwoRect.Right, 1e-10);

        // Test TabAlignment.center when isScrollable is false.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: BuildFrame(tabs: tabs, value: "B", tabAlignment: TabAlignment.Center)));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        // Tabs should not fill the width of the TabBar.
        tabOneLeft = MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left, 1e-10);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right, 1e-10);
    }

    [Fact(DisplayName = "does not crash if switching to a newly added tab")]
    public void DoesNotCrashIfSwitchingToANewlyAddedTab()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/144087.
        Widget BuildTabs(int tabCount) => Boilerplate(
            child: new DefaultTabController(
                length: tabCount,
                child: new Scaffold(
                    appBar: new AppBar(
                        title: new Text("Flutter Demo Click Counter"),
                        bottom: new TabBar(
                            tabAlignment: TabAlignment.Start,
                            isScrollable: true,
                            tabs: [.. Enumerable.Range(0, tabCount).Select(i => new Tab(text: $"Tab {i}"))])),
                    body: new TabBarView(
                        children: [.. Enumerable.Range(0, tabCount).Select(i => new Text($"View {i}"))]))));

        tester.PumpWidget(BuildTabs(1));
        Assert.Equal(1, tester.WidgetList<Widget>(Find.ByType<Tab>()).Count);

        tester.PumpWidget(BuildTabs(2));
        Assert.Equal(2, tester.WidgetList<Widget>(Find.ByType<Tab>()).Count);

        tester.PumpWidget(BuildTabs(3));
        Assert.Equal(3, tester.WidgetList<Widget>(Find.ByType<Tab>()).Count);

        Finds.OneWidget(Find.Text("View 0"));
        Finds.Nothing(Find.Text("View 2"));
        tester.Tap(Find.Text("Tab 2"));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("View 0"));
        Finds.OneWidget(Find.Text("View 2"));
    }

    [Fact(DisplayName = "Tab indicator painter image configuration")]
    public void TabIndicatorPainterImageConfiguration()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["A", "B"];
        var decoration = new TestIndicatorDecoration();

        Widget BuildTabs(TextDirection textDirection = TextDirection.Ltr, double ratio = 1.0) => new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(DevicePixelRatio: ratio),
                child: new Directionality(
                    textDirection: textDirection,
                    child: new DefaultTabController(
                        length: tabs.Count,
                        child: new Scaffold(
                            appBar: new AppBar(
                                bottom: new TabBar(
                                    indicator: decoration,
                                    tabs: tabs.Select(tab => new Tab(text: tab)).ToList())))))));

        tester.PumpWidget(BuildTabs());

        ImageConfiguration config = decoration.Painters.Last().LastConfiguration!;
        Assert.Equal(14.1, config.Size!.Value.Width, 0.1);
        Assert.Equal(48.0, config.Size?.Height);
        Assert.Equal(TextDirection.Ltr, config.TextDirection);
        Assert.Equal(1.0, config.DevicePixelRatio);

        tester.PumpWidget(BuildTabs(textDirection: TextDirection.Rtl, ratio: 2.33));

        config = decoration.Painters.Last().LastConfiguration!;
        Assert.Equal(14.1, config.Size!.Value.Width, 0.1);
        Assert.Equal(48.0, config.Size?.Height);
        Assert.Equal(TextDirection.Rtl, config.TextDirection);
        Assert.Equal(2.33, config.DevicePixelRatio);
    }

    [Fact(DisplayName = "TabBar.textScaler overrides tab label text scale, textScaleFactor = noScaling, 1.75, 2.0")]
    public void TabBarTextScalerOverridesTabLabelTextScaleTextScaleFactorNoScaling17520()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["Tab 1", "Tab 2"];

        Widget BuildTabs(TextScaler? textScaler = null) => new MaterialApp(
            home: new MediaQuery(
                data: new MediaQueryData(TextScaler: TextScaler.Linear(3.0)),
                child: new DefaultTabController(
                    length: tabs.Count,
                    child: new Scaffold(
                        appBar: new AppBar(
                            bottom: new TabBar(
                                textScaler: textScaler,
                                tabs: tabs.Select(tab => new Tab(text: tab)).ToList()))))));

        tester.PumpWidget(BuildTabs(textScaler: TextScaler.NoScaling));

        Size labelSize = tester.GetSize(Find.Text("Tab 1"));
        Assert.Equal(new Size(70.5, 20.0), labelSize);

        tester.PumpWidget(BuildTabs(textScaler: TextScaler.Linear(1.75)));

        labelSize = tester.GetSize(Find.Text("Tab 1"));
        Assert.Equal(new Size(123.0, 35.0), labelSize);

        tester.PumpWidget(BuildTabs(textScaler: TextScaler.Linear(2.0)));

        labelSize = tester.GetSize(Find.Text("Tab 1"));
        Assert.Equal(new Size(140.5, 40.0), labelSize);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/150000.
    [Fact(DisplayName = "Scrollable TabBar does not jitter in the middle position")]
    public void ScrollableTabBarDoesNotJitterInTheMiddlePosition()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [.. Enumerable.Range(0, 20).Select(index => $"Tab {index}")];

        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: tabs.Count,
                initialIndex: 10,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            isScrollable: true,
                            tabs: tabs.Select(tab => new Tab(text: tab)).ToList())),
                    body: new TabBarView(
                        children: [
                            .. Enumerable.Range(0, tabs.Count).Select(
                                i => new Center(child: new Text($"Page {i}"))),
                        ])))));

        SingleChildScrollView scrollable = tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>());
        Finds.OneWidget(Find.Text("Page 10"));
        Finds.Nothing(Find.Text("Page 11"));
        Assert.Equal(683.2, scrollable.Controller!.Position.Pixels, 0.1);

        // Drag the TabBarView to the left.
        tester.Drag(Find.ByType<TabBarView>(), new Offset(-800, 0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        Finds.Nothing(Find.Text("Page 10"));
        Finds.OneWidget(Find.Text("Page 11"));
        Assert.Equal(799.8, scrollable.Controller!.Position.Pixels, 0.1);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/150000.
    [Fact(DisplayName = "Scrollable TabBar does not jitter when the tab bar reaches the start")]
    public void ScrollableTabBarDoesNotJitterWhenTheTabBarReachesTheStart()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = [.. Enumerable.Range(0, 20).Select(index => $"Tab {index}")];

        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: tabs.Count,
                initialIndex: 4,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            isScrollable: true,
                            tabs: tabs.Select(tab => new Tab(text: tab)).ToList())),
                    body: new TabBarView(
                        children: [
                            .. Enumerable.Range(0, tabs.Count).Select(
                                i => new Center(child: new Text($"Page {i}"))),
                        ])))));

        SingleChildScrollView scrollable = tester.Widget<SingleChildScrollView>(Find.ByType<SingleChildScrollView>());

        Finds.OneWidget(Find.Text("Page 4"));
        Finds.Nothing(Find.Text("Page 3"));
        Assert.Equal(61.25, scrollable.Controller!.Position.Pixels, 0.1);

        // Drag the TabBarView to the right.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("Page 4")), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(600.0, 0.0));
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Finds.OneWidget(Find.Text("Page 4"));
        Finds.OneWidget(Find.Text("Page 3"));
        Assert.Equal(0.2, scrollable.Controller!.Position.Pixels, 0.1);

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 4"));
        Finds.OneWidget(Find.Text("Page 3"));
        Assert.Equal(0.0, scrollable.Controller!.Position.Pixels);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/150316.
    [Fact(DisplayName = "Scrollable TabBar with transparent divider expands to full width")]
    public void ScrollableTabBarWithTransparentDividerExpandsToFullWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildTabBar(Color? dividerColor = null, TabAlignment? tabAlignment = null) => Boilerplate(
            child: new Center(
                child: new DefaultTabController(
                    length: 3,
                    child: new TabBar(
                        dividerColor: dividerColor,
                        tabAlignment: tabAlignment,
                        isScrollable: true,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")]))));

        // Test default tab bar width when the divider color is set to transparent
        // and tabAlignment is set to startOffset.
        tester.PumpWidget(BuildTabBar(
            dividerColor: MaterialColors.Transparent,
            tabAlignment: TabAlignment.StartOffset));
        Assert.Equal(800.0, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when the divider color is set to transparent
        // and tabAlignment is set to start.
        tester.PumpWidget(BuildTabBar(dividerColor: MaterialColors.Transparent, tabAlignment: TabAlignment.Start));
        Assert.Equal(800.0, tester.GetSize(Find.ByType<TabBar>()).Width);

        // Test default tab bar width when the divider color is set to transparent
        // and tabAlignment is set to center.
        tester.PumpWidget(BuildTabBar(dividerColor: MaterialColors.Transparent, tabAlignment: TabAlignment.Center));
        Assert.Equal(800.0, tester.GetSize(Find.ByType<TabBar>()).Width);
    }

    [Fact(DisplayName = "TabBar.indicatorAnimation can customize tab indicator animation")]
    public void TabBarIndicatorAnimationCanCustomizeTabIndicatorAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWidth = 50.0;
        List<Widget> tabs = [
            .. Enumerable.Range(0, 4).Select(
                index => new Tab(key: new ValueKey<int>(index), child: new SizedBox(width: indicatorWidth))),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTab(TabIndicatorAnimation? indicatorAnimation = null) => new MaterialApp(
            home: Boilerplate(
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(
                        indicatorAnimation: indicatorAnimation,
                        controller: controller,
                        tabs: tabs))));

        // Test tab indicator animation with TabIndicatorAnimation.linear.
        tester.PumpWidget(BuildTab(indicatorAnimation: TabIndicatorAnimation.Linear));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());

        // Idle at tab 0.
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    75.0,
                    45.0,
                    125.0,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        // Start moving tab indicator.
        controller.Offset = 0.2;
        tester.Pump();

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    115.0,
                    45.0,
                    165.0,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        // Reset tab controller offset.
        controller.Offset = 0.0;

        // Test tab indicator animation with TabIndicatorAnimation.elastic.
        tester.PumpWidget(BuildTab(indicatorAnimation: TabIndicatorAnimation.Elastic));
        tester.PumpAndSettle();

        // Idle at tab 0.
        var currentRect = Rect.FromLTRB(75.0, 0.0, 125.0, 48.0);
        var fromRect = Rect.FromLTRB(75.0, 0.0, 125.0, 48.0);
        var toRect = Rect.FromLTRB(75.0, 0.0, 125.0, 48.0);
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 0.0)));

        controller.Offset = 0.2;
        tester.Pump();
        toRect = Rect.FromLTRB(275.0, 0.0, 325.0, 48.0);
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 0.2)));
    }

    // Regression test for https://github.com/flutter/flutter/issues/155518.
    [Fact(DisplayName = "Tabs icon respects ambient icon theme")]
    public void TabsIconRespectsAmbientIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(iconTheme: new IconThemeData(Color: new Color(0xffff0000), Size: 38.0));
        IconData selectedIcon = Icons.AcUnit;
        IconData unselectedIcon = Icons.AccessAlarm;
        tester.PumpWidget(Boilerplate(
            theme: theme,
            child: new DefaultTabController(
                length: 2,
                child: new TabBar(
                    tabs: [
                        new Tab(icon: new Icon(selectedIcon), text: "Tab 1"),
                        new Tab(icon: new Icon(unselectedIcon), text: "Tab 2"),
                    ]))));

        TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
        {
            RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
                of: Find.ByIcon(icon),
                matching: Find.ByType<RichText>()));
            return iconRichText.Text.Style!;
        }

        // The iconTheme color isn't applied to the selected icon.
        Assert.Equal(theme.ColorScheme.Primary, IconStyle(tester, selectedIcon).Color);
        // The iconTheme color is applied to the unselected icon.
        Assert.Equal(theme.IconTheme.Color, IconStyle(tester, unselectedIcon).Color);

        // Both selected and unselected icons should have the iconTheme size.
        Assert.Equal(
            new Size(theme.IconTheme.Size!.Value, theme.IconTheme.Size!.Value),
            tester.GetSize(Find.ByIcon(selectedIcon)));
        Assert.Equal(
            new Size(theme.IconTheme.Size!.Value, theme.IconTheme.Size!.Value),
            tester.GetSize(Find.ByIcon(unselectedIcon)));
    }

    [Fact(DisplayName = "Elastic Tab animation does not overflow target tab - LTR")]
    public void ElasticTabAnimationDoesNotOverflowTargetTabLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorAnimation: TabIndicatorAnimation.Elastic,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 92.50662931979836;
        double indicatorRight = 241.31938023664574;
        Rect labelRect = tester.GetRect(Find.ByType<Tab>().At(2));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorRight < labelRect.Right);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 192.50227846755732;
        indicatorRight = 282.61484607849377;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorRight < labelRect.Right);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    [Fact(DisplayName = "Elastic Tab animation does not overflow target tab - RTL")]
    public void ElasticTabAnimationDoesNotOverflowTargetTabRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorAnimation: TabIndicatorAnimation.Elastic,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 558.6806197633543;
        double indicatorRight = 707.4933706802017;
        Rect labelRect = tester.GetRect(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRect.Left);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 517.3851539215062;
        indicatorRight = 607.497721532442;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRect.Left);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    [Fact(DisplayName = "Linear Tab animation does not overflow target tab - LTR")]
    public void LinearTabAnimationDoesNotOverflowTargetTabLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorAnimation: TabIndicatorAnimation.Linear,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 131.26358723640442;
        double indicatorRight = 199.26358723640442;
        Rect labelRect = tester.GetRect(Find.ByType<Tab>().At(2));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorRight < labelRect.Right);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 201.00625545158982;
        indicatorRight = 269.0062554515898;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorRight < labelRect.Right);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    [Fact(DisplayName = "Linear Tab animation does not overflow target tab - RTL")]
    public void LinearTabAnimationDoesNotOverflowTargetTabRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorAnimation: TabIndicatorAnimation.Linear,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 600.7364127635956;
        double indicatorRight = 668.7364127635956;
        Rect labelRect = tester.GetRect(Find.ByType<Tab>().At(2));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRect.Left);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 530.9937445484102;
        indicatorRight = 598.9937445484102;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRect.Left);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    [Fact(DisplayName = "Elastic Tab animation does not overflow target tab in a scrollable tab bar - LTR")]
    public void ElasticTabAnimationDoesNotOverflowTargetTabInAScrollableTabBarLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    isScrollable: true,
                    indicatorAnimation: TabIndicatorAnimation.Elastic,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 159.14390228994424;
        double indicatorRight = 791.2121709715643;
        Offset labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorRight < labelRectRight.Dx);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 346.2357603195887;
        indicatorRight = 976.195212100479;
        labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft < labelRectRight.Dx);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 390.1999969482422;
        indicatorRight = 982.4000091552734;
        labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft < labelRectRight.Dx);
    }

    [Fact(DisplayName = "Elastic Tab animation does not overflow target tab in a scrollable tab bar - RTL")]
    public void ElasticTabAnimationDoesNotOverflowTargetTabInAScrollableTabBarRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    isScrollable: true,
                    indicatorAnimation: TabIndicatorAnimation.Elastic,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 1495.1878305543146;
        double indicatorRight = 2127.2560992359345;
        Offset labelRectLeft = tester.GetBottomLeft(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRectLeft.Dx);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 1310.2047894254;
        indicatorRight = 1940.1642412062902;
        labelRectLeft = tester.GetBottomLeft(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRectLeft.Dx);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 1303.9999923706055;
        indicatorRight = 1896.2000045776367;
        labelRectLeft = tester.GetBottomLeft(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRectLeft.Dx);
    }

    [Fact(DisplayName = "Linear Tab animation does not overflow target tab in a scrollable tab bar - LTR")]
    public void LinearTabAnimationDoesNotOverflowTargetTabInAScrollableTabBarLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    isScrollable: true,
                    indicatorAnimation: TabIndicatorAnimation.Linear,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 159.9711660555031;
        double indicatorRight = 453.47531034110943;
        Offset labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorRight < labelRectRight.Dx);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 349.4619934677845;
        indicatorRight = 888.8090538538061;
        labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft < labelRectRight.Dx);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 390.1999969482422;
        indicatorRight = 982.4000091552734;
        labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft < labelRectRight.Dx);
    }

    [Fact(DisplayName = "Linear Tab animation does not overflow target tab in a scrollable tab bar - RTL")]
    public void LinearTabAnimationDoesNotOverflowTargetTabInAScrollableTabBarRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [
            new Tab(text: "Short"),
            new Tab(text: "A Bit Longer Text"),
            new Tab(text: "An Extremely Long Tab Label That Overflows"),
            new Tab(text: "Tiny"),
            new Tab(text: "Moderate Length"),
            new Tab(text: "Just Right"),
            new Tab(text: "Supercalifragilisticexpialidocious"),
            new Tab(text: "Longer Than Usual"),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            textDirection: TextDirection.Rtl,
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    isScrollable: true,
                    indicatorAnimation: TabIndicatorAnimation.Linear,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        double indicatorLeft = 1832.9246911847695;
        double indicatorRight = 2126.428835470376;
        Offset labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRectRight.Dx);

        tester.Pump(TimeSpan.FromMilliseconds(100));

        indicatorLeft = 1397.590947672073;
        indicatorRight = 1936.9380080580945;
        labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRectRight.Dx);

        // Let the animation complete.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 1303.9999923706055;
        indicatorRight = 1896.2000045776367;
        labelRectRight = tester.GetBottomRight(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
        Assert.True(indicatorLeft > labelRectRight.Dx);
    }

    // Regression test for https://github.com/flutter/flutter/issues/160631
    [Fact(DisplayName = "Elastic Tab animation when skipping tabs")]
    public void ElasticTabAnimationWhenSkippingTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [.. Enumerable.Range(0, 10).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorAnimation: TabIndicatorAnimation.Elastic,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        double indicatorLeft = 157.20182277404584;
        double indicatorRight = 222.89187686279502;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.PumpAndSettle();

        Rect labelRect = tester.GetRect(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.Tap(Find.ByType<Tab>().Last);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 670.2063797091604;
        indicatorRight = 780.1215690197826;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.PumpAndSettle();

        labelRect = tester.GetRect(Find.ByType<Tab>().Last);
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.Tap(Find.ByType<Tab>().At(1));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 100.43249254881991;
        indicatorRight = 219.19270890381662;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.PumpAndSettle();
        labelRect = tester.GetRect(Find.ByType<Tab>().At(1));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    // Regression test for https://github.com/flutter/flutter/issues/162098
    [Fact(DisplayName = "Linear Tab animation when skipping tabs")]
    public void LinearTabAnimationWhenSkippingTabs()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [.. Enumerable.Range(0, 10).Select(index => new Tab(text: $"Tab {index}"))];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTabBar() => Boilerplate(
            child: new Container(
                alignment: Alignment.TopLeft,
                child: new TabBar(
                    indicatorAnimation: TabIndicatorAnimation.Linear,
                    controller: controller,
                    tabs: tabs)));

        tester.PumpWidget(BuildTabBar());

        tester.Tap(Find.ByType<Tab>().At(2));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        double indicatorLeft = 164.00500436127186;
        double indicatorRight = 212.00500436127186;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.PumpAndSettle();

        Rect labelRect = tester.GetRect(Find.ByType<Tab>().At(2));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.Tap(Find.ByType<Tab>().Last);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 694.0175152644515;
        indicatorRight = 742.0175152644515;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.PumpAndSettle();

        labelRect = tester.GetRect(Find.ByType<Tab>().Last);
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.Tap(Find.ByType<Tab>().At(1));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        indicatorLeft = 143.97998255491257;
        indicatorRight = 191.97998255491257;
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    indicatorLeft,
                    45.0,
                    indicatorRight,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));

        tester.PumpAndSettle();
        labelRect = tester.GetRect(Find.ByType<Tab>().At(1));
        PaintAssert.Paints(
            Find.ByType<TabBar>(),
            PaintPattern.Paints.RRect(
                rrect: RRect.FromLTRBAndCorners(
                    labelRect.Left,
                    45.0,
                    labelRect.Right,
                    48.0,
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    // Regression test for https://github.com/flutter/flutter/issues/141269.
    [Fact(DisplayName = "Ink features are painted on inner Material")]
    public void InkFeaturesArePaintedOnInnerMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new DefaultTabController(
                        length: 10,
                        child: new TabBar(
                            isScrollable: true,
                            tabs: [.. Enumerable.Range(1, 10).Select(i => new Tab(text: $"Tab {i}"))]))))));

        Finds.NWidgets(Find.ByType<Material.Material>(), 2);

        // Material outside the TabBar.
        MaterialInkController outerMaterial = Material.Material.Of(tester.Element(Find.ByType<TabBar>()));
        // Material directly wrapping the TabBar.
        MaterialInkController innerMaterial = Material.Material.Of(
            tester.FirstElement(Find.Descendant(of: Find.ByType<TabBar>(), matching: Find.ByType<Semantics>())));

        Assert.NotSame(innerMaterial, outerMaterial);
        var outerRenderer = Assert.IsType<RenderInkFeatures>(outerMaterial);
        var innerRenderer = Assert.IsType<RenderInkFeatures>(innerMaterial);
        Assert.Null(outerRenderer.InkFeaturesForTests);
        Assert.Null(innerRenderer.InkFeaturesForTests);

        // Hover over the first tab to trigger the ink highlight.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("Tab 1")));
        tester.Pump();

        // Only the inner Material should have ink features.
        Assert.Null(outerRenderer.InkFeaturesForTests);
        Assert.Equal(1, innerRenderer.InkFeaturesForTests!.Count);
    }

    [Fact(DisplayName = "Tab can have children with other semantics roles")]
    public void TabCanHaveChildrenWithOtherSemanticsRoles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new DefaultTabController(
                        length: 1,
                        child: new TabBar(
                            isScrollable: true,
                            tabs: [
                                new Tab(child: new Semantics(role: SemanticsRole.ListItem, child: new Text("A"))),
                            ]))))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TabPageSelector does not crash at zero area")]
    public void TabPageSelectorDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => tester.View.Reset());
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Center(child: new TabPageSelector(controller: controller))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TabPageSelector>()));
        controller.AnimateTo(1);
        tester.Pump();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "TabBarView does not crash at zero area")]
    public void TabBarViewDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => tester.View.Reset());
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new TabBarView(controller: controller, children: [new Text("X"), new Text("Y")]))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TabBarView>()));
        controller.AnimateTo(1);
        tester.Pump();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "TabPageSelectorIndicator does not crash at zero area")]
    public void TabPageSelectorIndicatorDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: SizedBox.Shrink(
                    child: new TabPageSelectorIndicator(
                        backgroundColor: MaterialColors.Red,
                        borderColor: MaterialColors.Blue,
                        size: 1)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TabPageSelectorIndicator>()));
    }

    [Fact(DisplayName = "DefaultTabController does not crash at zero area")]
    public void DefaultTabControllerDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: SizedBox.Shrink(child: new DefaultTabController(length: 2, child: new Scaffold())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DefaultTabController>()));
    }

    [Fact(DisplayName = "Tab does not crash at zero area")]
    public void TabDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new Center(child: SizedBox.Shrink(child: new Tab(child: new Text("X")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Tab>()));
    }

    [Fact(DisplayName = "TabBar does not crash at zero area")]
    public void TabBarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => tester.View.Reset());
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            home: new Center(child: new TabBar(controller: controller, tabs: [new Text("X"), new Text("Y")]))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TabBar>()));
        controller.AnimateTo(1);
        tester.Pump();
        tester.PumpAndSettle();
    }

    // Regression test for https://github.com/flutter/flutter/issues/59143.
    [Fact(DisplayName = "TabBar indicator image should be rendered at initialIndex for the first time")]
    public void TabBarIndicatorImageShouldBeRenderedAtInitialIndexForTheFirstTime()
    {
        using FrameworkDartTester tester = CreateTester();
        // TabBar indicators with asynchronously loaded images (e.g. from network)
        // should trigger a repaint when the image finishes loading, even on the initial tab.
        var decoration = new TabBarAsyncImageIndicatorDecoration();

        tester.PumpWidget(new MaterialApp(
            home: new DefaultTabController(
                length: 3,
                child: new Scaffold(
                    appBar: new AppBar(
                        bottom: new TabBar(
                            indicator: decoration,
                            tabs: [new Tab(text: "One"), new Tab(text: "Two"), new Tab(text: "Three")])),
                    body: new TabBarView(
                        children: [
                            new Center(child: new Text("Page One")),
                            new Center(child: new Text("Page Two")),
                            new Center(child: new Text("Page Three")),
                        ])))));

        // Initial paint - indicator should be painted once.
        Assert.Equal(1, decoration.PaintCount);

        // Pump with duration to allow the event queue (async image load simulation) to complete.
        // Future.delayed(Duration.zero) schedules in the event queue, so we need to advance time.
        tester.Pump(TimeSpan.FromMilliseconds(1));

        // After async image loads, the indicator should be repainted.
        // This verifies that the markNeedsPaint callback properly triggers a repaint.
        Assert.True(decoration.PaintCount > 1);

        // Verify the indicator repaints when switching tabs.
        int initialPaintCount = decoration.PaintCount;
        tester.Tap(Find.Text("Two"));
        tester.PumpAndSettle();

        Assert.True(decoration.PaintCount > initialPaintCount);
    }

    private static readonly (bool Value, int Index)[] TabEvents =
    [
        (true, 0), // First tab enter.
        (false, 0), // First tab exit.
        (true, 1), // Second tab enter.
        (false, 1), // Second tab exit.
        (true, 2), // Third tab enter.
        (false, 2), // Third tab exit.
    ];

    private static Widget BuildThreeTabs(TabBar tabBar) => new MaterialApp(
        home: new DefaultTabController(
            length: 3,
            child: new Scaffold(
                appBar: new AppBar(bottom: tabBar),
                body: new TabBarView(
                    children: [new Text("Tab 1 View"), new Text("Tab 2 View"), new Text("Tab 3 View")]))));

    [Fact(DisplayName = "onHover is triggered when mouse pointer is over a tab")]
    public void OnHoverIsTriggeredWhenMousePointerIsOverATab()
    {
        using FrameworkDartTester tester = CreateTester();
        List<(bool Value, int Index)> events = [];
        TestGesture? gesture = null;
        void Hover(Finder finder, int expectedEvents)
        {
            gesture!.MoveTo(tester.GetCenter(finder));
            tester.Pump();
            Assert.Equal(TabEvents[..expectedEvents], events);
        }

        Widget[] tabs = [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")];
        void OnHover(bool value, int index) => events.Add((value, index));
        foreach (TabBar tabBar in new[]
                 {
                     new TabBar(onHover: OnHover, tabs: tabs),
                     TabBar.Secondary(onHover: OnHover, tabs: tabs),
                 })
        {
            events.Clear();
            tester.PumpWidget(BuildThreeTabs(tabBar));
            Assert.Empty(events);
            if (gesture is null)
            {
                gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
                gesture.AddPointer();
            }

            Hover(Find.Text("Tab 1"), 1);
            Hover(Find.Text("Tab 2"), 3);
            Hover(Find.Text("Tab 3"), 5);
            Hover(Find.ByType<TabBarView>(), 6);
        }
    }

    [Fact(DisplayName = "onFocusChange is triggered when tabs gain and lose focus")]
    public void OnFocusChangeIsTriggeredWhenTabsGainAndLoseFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        List<(bool Value, int Index)> events = [];
        FocusNode RequestFocus(string tab, int expectedEvents)
        {
            FocusNode node = Focus.Of(tester.Element(Find.Text(tab)));
            node.RequestFocus();
            tester.Pump();
            Assert.Equal(TabEvents[..expectedEvents], events);
            return node;
        }

        Widget[] tabs = [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")];
        void OnFocusChange(bool value, int index) => events.Add((value, index));
        foreach (TabBar tabBar in new[]
                 {
                     new TabBar(onFocusChange: OnFocusChange, tabs: tabs),
                     TabBar.Secondary(onFocusChange: OnFocusChange, tabs: tabs),
                 })
        {
            events.Clear();
            tester.PumpWidget(BuildThreeTabs(tabBar));
            Assert.Empty(events);
            RequestFocus("Tab 1", 1);
            RequestFocus("Tab 2", 3);
            FocusNode node = RequestFocus("Tab 3", 5);
            Assert.True(node.HasFocus);
            node.Unfocus();
            tester.Pump();
            Assert.False(node.HasFocus);
            Assert.Equal(TabEvents, events);
        }
    }
}
