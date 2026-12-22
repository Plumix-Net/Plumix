using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.TabsTestUtils;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/tab_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TabBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private const string Tab1Text = "tab 1";

    private const string Tab2Text = "tab 2";

    private const string Tab3Text = "tab 3";

    private static readonly Key PainterKey = new UniqueKey();

    private static readonly List<Tab> Tabs = [
        new Tab(text: Tab1Text, icon: new Icon(Icons.LooksOne)),
        new Tab(text: Tab2Text, icon: new Icon(Icons.LooksTwo)),
        new Tab(text: Tab3Text, icon: new Icon(Icons.Looks3)),
    ];

    private static readonly List<SizedBox> SizedTabs = [
        new SizedBox(key: new UniqueKey(), width: 100.0, height: 50.0),
        new SizedBox(key: new UniqueKey(), width: 100.0, height: 50.0),
    ];

    private static Widget BuildTabBar(
        TabBarThemeData? localTabBarTheme = null,
        TabBarThemeData? tabBarTheme = null,
        bool secondaryTabBar = false,
        IReadOnlyList<Widget>? tabs = null,
        bool isScrollable = false,
        bool useMaterial3 = false,
        string? fontFamily = null,
        TextStyle? labelStyle = null,
        TextStyle? unselectedLabelStyle = null)
    {
        tabs ??= Tabs;
        var controller = new TabController(length: tabs.Count, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        Widget tabBar = secondaryTabBar
            ? TabBar.Secondary(
                tabs: tabs,
                isScrollable: isScrollable,
                controller: controller,
                labelStyle: labelStyle,
                unselectedLabelStyle: unselectedLabelStyle)
            : new TabBar(
                tabs: tabs,
                isScrollable: isScrollable,
                controller: controller,
                labelStyle: labelStyle,
                unselectedLabelStyle: unselectedLabelStyle);

        if (localTabBarTheme != null)
        {
            tabBar = new TabBarTheme(data: localTabBarTheme, child: tabBar);
        }

        return new MaterialApp(
            theme: new ThemeData(tabBarTheme: tabBarTheme, useMaterial3: useMaterial3, fontFamily: fontFamily),
            home: new Scaffold(body: new RepaintBoundary(key: PainterKey, child: tabBar)));
    }

    private static RenderParagraph GetIcon(FrameworkDartTester tester, IconData icon) => tester
        .RenderObject<RenderParagraph>(Find.Descendant(of: Find.ByIcon(icon), matching: Find.ByType<RichText>()));

    private static RenderParagraph GetText(FrameworkDartTester tester, string text) =>
        tester.RenderObject<RenderParagraph>(Find.Text(text));

    [Fact(DisplayName = "TabBarThemeData copyWith, ==, hashCode, defaults")]
    public void TabBarThemeDataCopyWithHashCodeDefaults()
    {
        Assert.Equal(new TabBarThemeData().CopyWith(), new TabBarThemeData());
        Assert.Equal(new TabBarThemeData().CopyWith().GetHashCode(), new TabBarThemeData().GetHashCode());

        Assert.Null(new TabBarThemeData().Indicator);
        Assert.Null(new TabBarThemeData().IndicatorColor);
        Assert.Null(new TabBarThemeData().IndicatorSize);
        Assert.Null(new TabBarThemeData().DividerColor);
        Assert.Null(new TabBarThemeData().DividerHeight);
        Assert.Null(new TabBarThemeData().LabelColor);
        Assert.Null(new TabBarThemeData().LabelPadding);
        Assert.Null(new TabBarThemeData().LabelStyle);
        Assert.Null(new TabBarThemeData().UnselectedLabelColor);
        Assert.Null(new TabBarThemeData().UnselectedLabelStyle);
        Assert.Null(new TabBarThemeData().OverlayColor);
        Assert.Null(new TabBarThemeData().SplashFactory);
        Assert.Null(new TabBarThemeData().MouseCursor);
        Assert.Null(new TabBarThemeData().TabAlignment);
        Assert.Null(new TabBarThemeData().TextScaler);
        Assert.Null(new TabBarThemeData().IndicatorAnimation);
    }

    [Fact(DisplayName = "TabBarThemeData lerp special cases")]
    public void TabBarThemeDataLerpSpecialCases()
    {
        var theme = new TabBarThemeData();
        Assert.Same(theme, TabBarThemeData.Lerp(theme, theme, 0.5));
    }

    [DebugOnlyFact(DisplayName = "Default TabBarThemeData debugFillProperties")]
    public void DefaultTabBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new TabBarThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "TabBarThemeData implements debugFillProperties")]
    public void TabBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new TabBarThemeData(
            Indicator: new BoxDecoration(Color: new Color(0xFF00FF00)),
            IndicatorColor: MaterialColors.Red,
            IndicatorSize: TabBarIndicatorSize.Label,
            DividerColor: new Color(0xff000001),
            DividerHeight: 20.5,
            LabelColor: new Color(0xff000002),
            LabelPadding: EdgeInsets.All(20.0),
            LabelStyle: new TextStyle(Color: MaterialColors.Amber),
            UnselectedLabelColor: new Color(0xff654321),
            UnselectedLabelStyle: new TextStyle(Color: MaterialColors.Blue),
            OverlayColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Yellow),
            MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.ContextMenu),
            TabAlignment: TabAlignment.Center,
            TextScaler: TextScaler.NoScaling,
            IndicatorAnimation: TabIndicatorAnimation.Elastic).DebugFillProperties(
            builder);
        List<string> description = DescriptionOf(builder);
        Assert.Equal(
            new string[]
            {
                $"indicator: BoxDecoration(color: {new Color(0xff00ff00)})",
                $"indicatorColor: MaterialColor(primary value: {new Color(0xfff44336)})",
                "indicatorSize: TabBarIndicatorSize.label",
                $"dividerColor: {new Color(0xff000001)}",
                "dividerHeight: 20.5",
                $"labelColor: {new Color(0xff000002)}",
                "labelPadding: EdgeInsets.all(20.0)",
                $"labelStyle: TextStyle(inherit: true, color: MaterialColor(primary value: {new Color(0xffffc107)}))",
                $"unselectedLabelColor: {new Color(0xff654321)}",
                "unselectedLabelStyle: TextStyle(inherit: true, color: MaterialColor(primary value: "
                    + $"{new Color(0xff2196f3)}))",
                $"overlayColor: WidgetStatePropertyAll(MaterialColor(primary value: {new Color(0xffffeb3b)}))",
                "mouseCursor: WidgetStatePropertyAll(SystemMouseCursor(contextMenu))",
                "tabAlignment: TabAlignment.center",
                "textScaler: no scaling",
                "indicatorAnimation: TabIndicatorAnimation.elastic",
            },
            description);
    }

    [Fact(DisplayName = "Local TabBarTheme overrides defaults")]
    public void LocalTabBarThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        Color indicatorColor = MaterialColors.Green;
        var dividerColor = new Color(0xff000001);
        const double dividerHeight = 20.5;
        var labelColor = new Color(0xff000002);
        var labelStyle = new TextStyle(FontSize: 32.0);
        var unselectedLabelColor = new Color(0xff654321);
        var unselectedLabelStyle = new TextStyle(FontWeight: FontWeight.Bold);

        var tabBarTheme = new TabBarThemeData(
            IndicatorColor: indicatorColor,
            DividerColor: dividerColor,
            DividerHeight: dividerHeight,
            LabelColor: labelColor,
            LabelStyle: labelStyle,
            UnselectedLabelColor: unselectedLabelColor,
            UnselectedLabelStyle: unselectedLabelStyle);

        // Test default label color and label styles.
        tester.PumpWidget(BuildTabBar(useMaterial3: true, localTabBarTheme: tabBarTheme));

        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(labelColor, selectedLabel.Text.Style!.Color);
        Assert.Equal(32.0, selectedLabel.Text.Style!.FontSize);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(unselectedLabelColor, unselectedLabel.Text.Style!.Color);
        Assert.Equal(FontWeight.Bold, unselectedLabel.Text.Style!.FontWeight);

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.Line(color: dividerColor, strokeWidth: dividerHeight).RRect(color: indicatorColor));
    }

    [Fact(DisplayName = "Tab bar defaults (primary)")]
    public void TabBarDefaultsPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test default label color and label styles.
        tester.PumpWidget(BuildTabBar(useMaterial3: true));

        var theme = new ThemeData();
        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(theme.TextTheme.TitleSmall!.FontFamily, selectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, selectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.Primary, selectedLabel.Text.Style!.Color);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(theme.TextTheme.TitleSmall!.FontFamily, unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, unselectedLabel.Text.Style!.Color);

        // Test default labelPadding.
        tester.PumpWidget(BuildTabBar(tabs: SizedTabs, isScrollable: true));

        const double indicatorWeight = 2.0;
        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));
        const double tabStartOffset = 52.0;

        // Verify tabOne coordinates.
        Assert.Equal(MaterialConstants.TabLabelPadding.Left + tabStartOffset, tabOneRect.Left);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabOneRect.Bottom);

        // Verify tabTwo coordinates.
        double tabTwoRight = tabStartOffset + MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabTwoRect.Bottom);

        // Verify tabOne and tabTwo are separated by right padding of tabOne and left padding of tabTwo.
        Assert.Equal(
            tabTwoRect.Left - MaterialConstants.TabLabelPadding.Left - MaterialConstants.TabLabelPadding.Right,
            tabOneRect.Right);

        // Test default indicator & divider color.
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints
                .Line(color: theme.ColorScheme.OutlineVariant, strokeWidth: 1.0)
                .RRect(color: theme.ColorScheme.Primary));
    }

    [Fact(DisplayName = "Tab bar defaults (secondary)")]
    public void TabBarDefaultsSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test default label color and label styles.
        tester.PumpWidget(BuildTabBar(secondaryTabBar: true, useMaterial3: true));

        var theme = new ThemeData();
        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(theme.TextTheme.TitleSmall!.FontFamily, selectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, selectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurface, selectedLabel.Text.Style!.Color);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(theme.TextTheme.TitleSmall!.FontFamily, unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, unselectedLabel.Text.Style!.Color);

        // Test default labelPadding.
        tester.PumpWidget(BuildTabBar(
            secondaryTabBar: true,
            tabs: SizedTabs,
            isScrollable: true,
            useMaterial3: true));

        const double indicatorWeight = 2.0;
        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));
        const double tabStartOffset = 52.0;

        // Verify tabOne coordinates.
        Assert.Equal(MaterialConstants.TabLabelPadding.Left + tabStartOffset, tabOneRect.Left);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabOneRect.Bottom);

        // Verify tabTwo coordinates.
        double tabTwoRight = tabStartOffset + MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabTwoRect.Bottom);

        // Verify tabOne and tabTwo are separated by right padding of tabOne and left padding of tabTwo.
        Assert.Equal(
            tabTwoRect.Left - MaterialConstants.TabLabelPadding.Left - MaterialConstants.TabLabelPadding.Right,
            tabOneRect.Right);

        // Test default indicator & divider color.
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints
                .Line(color: theme.ColorScheme.OutlineVariant, strokeWidth: 1.0)
                .Line(color: theme.ColorScheme.Primary));
    }

    [Fact(DisplayName = "Tab bar theme overrides label color (selected)")]
    public void TabBarThemeOverridesLabelColorSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        Color labelColor = MaterialColors.Black;
        var tabBarTheme = new TabBarThemeData(LabelColor: labelColor);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        RenderParagraph tabLabel = GetText(tester, Tab1Text);
        Assert.Equal(labelColor, tabLabel.Text.Style!.Color);
        RenderParagraph tabIcon = GetIcon(tester, Icons.LooksOne);
        Assert.Equal(labelColor, tabIcon.Text.Style!.Color);
    }

    [Fact(DisplayName = "Tab bar theme overrides label padding")]
    public void TabBarThemeOverridesLabelPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        const double topPadding = 10.0;
        const double bottomPadding = 7.0;
        const double rightPadding = 13.0;
        const double leftPadding = 16.0;
        const double indicatorWeight = 2.0; // default value

        EdgeInsetsGeometry labelPadding = EdgeInsets.FromLTRB(leftPadding, topPadding, rightPadding, bottomPadding);

        var tabBarTheme = new TabBarThemeData(LabelPadding: labelPadding);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme, tabs: SizedTabs, isScrollable: true));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));

        // verify coordinates of tabOne
        Assert.Equal(leftPadding, tabOneRect.Left);
        Assert.Equal(topPadding, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - bottomPadding - indicatorWeight, tabOneRect.Bottom);

        // verify coordinates of tabTwo
        Assert.Equal(tabBar.Width - rightPadding, tabTwoRect.Right);
        Assert.Equal(topPadding, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - bottomPadding - indicatorWeight, tabTwoRect.Bottom);

        // verify tabOne and tabTwo are separated by right padding of tabOne and left padding of tabTwo
        Assert.Equal(tabTwoRect.Left - leftPadding - rightPadding, tabOneRect.Right);
    }

    [Fact(DisplayName = "Tab bar theme overrides label styles")]
    public void TabBarThemeOverridesLabelStyles()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(FontFamily: "foobar");
        var unselectedLabelStyle = new TextStyle(FontFamily: "baz");
        var tabBarTheme = new TabBarThemeData(LabelStyle: labelStyle, UnselectedLabelStyle: unselectedLabelStyle);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(labelStyle.FontFamily, selectedLabel.Text.Style!.FontFamily);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(unselectedLabelStyle.FontFamily, unselectedLabel.Text.Style!.FontFamily);
    }

    [Fact(DisplayName = "Tab bar theme with just label style specified")]
    public void TabBarThemeWithJustLabelStyleSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/28784
        var labelStyle = new TextStyle(FontFamily: "foobar");
        var tabBarTheme = new TabBarThemeData(LabelStyle: labelStyle);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(labelStyle.FontFamily, selectedLabel.Text.Style!.FontFamily);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal("Roboto", unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(MaterialColors.White.WithAlpha(0xB2), unselectedLabel.Text.Style!.Color);
    }

    [Fact(DisplayName = "Tab bar label styles override theme label styles")]
    public void TabBarLabelStylesOverrideThemeLabelStyles()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(FontFamily: "1");
        var unselectedLabelStyle = new TextStyle(FontFamily: "2");
        var themeLabelStyle = new TextStyle(FontFamily: "3");
        var themeUnselectedLabelStyle = new TextStyle(FontFamily: "4");
        var tabBarTheme = new TabBarThemeData(
            LabelStyle: themeLabelStyle,
            UnselectedLabelStyle: themeUnselectedLabelStyle);
        var controller = new TabController(length: Tabs.Count, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: tabBarTheme),
            home: new Scaffold(
                body: new TabBar(
                    tabs: Tabs,
                    controller: controller,
                    labelStyle: labelStyle,
                    unselectedLabelStyle: unselectedLabelStyle))));

        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(labelStyle.FontFamily, selectedLabel.Text.Style!.FontFamily);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(unselectedLabelStyle.FontFamily, unselectedLabel.Text.Style!.FontFamily);
    }

    [Fact(DisplayName = "Material2 - Tab bar label padding overrides theme label padding")]
    public void Material2TabBarLabelPaddingOverridesThemeLabelPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        const double verticalPadding = 10.0;
        const double horizontalPadding = 10.0;
        EdgeInsetsGeometry labelPadding = EdgeInsets.Symmetric(
            vertical: verticalPadding,
            horizontal: horizontalPadding);

        const double verticalThemePadding = 20.0;
        const double horizontalThemePadding = 20.0;
        EdgeInsetsGeometry themeLabelPadding = EdgeInsets.Symmetric(
            vertical: verticalThemePadding,
            horizontal: horizontalThemePadding);

        const double indicatorWeight = 2.0; // default value

        var tabBarTheme = new TabBarThemeData(LabelPadding: themeLabelPadding);

        var controller = new TabController(length: SizedTabs.Count, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: tabBarTheme, useMaterial3: false),
            home: new Scaffold(
                body: new RepaintBoundary(
                    key: PainterKey,
                    child: new TabBar(
                        tabs: SizedTabs,
                        isScrollable: true,
                        controller: controller,
                        labelPadding: labelPadding)))));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));

        // verify coordinates of tabOne
        Assert.Equal(horizontalPadding, tabOneRect.Left);
        Assert.Equal(verticalPadding, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - verticalPadding - indicatorWeight, tabOneRect.Bottom);

        // verify coordinates of tabTwo
        Assert.Equal(tabBar.Width - horizontalPadding, tabTwoRect.Right);
        Assert.Equal(verticalPadding, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - verticalPadding - indicatorWeight, tabTwoRect.Bottom);

        // verify tabOne and tabTwo are separated by 2x horizontalPadding
        Assert.Equal(tabTwoRect.Left - (2 * horizontalPadding), tabOneRect.Right);
    }

    [Fact(DisplayName = "Material3 - Tab bar label padding overrides theme label padding")]
    public void Material3TabBarLabelPaddingOverridesThemeLabelPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        const double tabStartOffset = 52.0;
        const double verticalPadding = 10.0;
        const double horizontalPadding = 10.0;
        EdgeInsetsGeometry labelPadding = EdgeInsets.Symmetric(
            vertical: verticalPadding,
            horizontal: horizontalPadding);

        const double verticalThemePadding = 20.0;
        const double horizontalThemePadding = 20.0;
        EdgeInsetsGeometry themeLabelPadding = EdgeInsets.Symmetric(
            vertical: verticalThemePadding,
            horizontal: horizontalThemePadding);

        const double indicatorWeight = 2.0; // default value

        var tabBarTheme = new TabBarThemeData(LabelPadding: themeLabelPadding);

        var controller = new TabController(length: SizedTabs.Count, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: tabBarTheme),
            home: new Scaffold(
                body: new RepaintBoundary(
                    key: PainterKey,
                    child: new TabBar(
                        tabs: SizedTabs,
                        isScrollable: true,
                        controller: controller,
                        labelPadding: labelPadding)))));

        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));

        // verify coordinates of tabOne
        Assert.Equal(horizontalPadding + tabStartOffset, tabOneRect.Left);
        Assert.Equal(verticalPadding, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - verticalPadding - indicatorWeight, tabOneRect.Bottom);

        // verify coordinates of tabTwo
        Assert.Equal(
            tabStartOffset + horizontalThemePadding + tabOneRect.Width + tabTwoRect.Width
                + (horizontalThemePadding / 2),
            tabTwoRect.Right);
        Assert.Equal(verticalPadding, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - verticalPadding - indicatorWeight, tabTwoRect.Bottom);

        // verify tabOne and tabTwo are separated by 2x horizontalPadding
        Assert.Equal(tabTwoRect.Left - (2 * horizontalPadding), tabOneRect.Right);
    }

    [Fact(DisplayName = "Tab bar theme overrides label color (unselected)")]
    public void TabBarThemeOverridesLabelColorUnselected()
    {
        using FrameworkDartTester tester = CreateTester();
        Color unselectedLabelColor = MaterialColors.Black;
        var tabBarTheme = new TabBarThemeData(UnselectedLabelColor: unselectedLabelColor);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        RenderParagraph textRenderObject = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text));
        Assert.Equal(unselectedLabelColor, textRenderObject.Text.Style!.Color);
        RenderParagraph iconRenderObject = GetIcon(tester, Icons.LooksTwo);
        Assert.Equal(unselectedLabelColor, iconRenderObject.Text.Style!.Color);
    }

    [Fact(DisplayName = "Tab bar theme overrides tab mouse cursor")]
    public void TabBarThemeOverridesTabMouseCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabBarTheme = new TabBarThemeData(MouseCursor: WidgetStateMouseCursor.Textable);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        Offset tabBar = tester.GetCenter(Find.Ancestor(of: Find.Text("tab 1"), matching: Find.ByType<TabBar>()));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tabBar);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "TabAlignment.fill from TabBarTheme only supports non-scrollable tab bar")]
    public void TabAlignmentFillFromTabBarThemeOnlySupportsNonScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabBarTheme = new TabBarThemeData(TabAlignment: TabAlignment.Fill);

        // Test TabAlignment.fill from TabBarTheme with non-scrollable tab bar.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        Assert.Null(tester.TakeException());

        // Test TabAlignment.fill from TabBarTheme with scrollable tab bar.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme, isScrollable: true));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(
        DisplayName = "TabAlignment.start & TabAlignment.startOffset from TabBarTheme only supports scrollable "
            + "tab bar")]
    public void TabAlignmentStartTabAlignmentStartOffsetFromTabBarThemeOnlySupportsScrollableTabBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabBarTheme = new TabBarThemeData(TabAlignment: TabAlignment.Start);

        // Test TabAlignment.start from TabBarTheme with scrollable tab bar.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme, isScrollable: true));

        Assert.Null(tester.TakeException());

        // Test TabAlignment.start from TabBarTheme with non-scrollable tab bar.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());

        tabBarTheme = new TabBarThemeData(TabAlignment: TabAlignment.StartOffset);

        // Test TabAlignment.startOffset from TabBarTheme with scrollable tab bar.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme, isScrollable: true));

        Assert.Null(tester.TakeException());

        // Test TabAlignment.startOffset from TabBarTheme with non-scrollable tab bar.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "TabBarTheme.indicatorSize provides correct tab indicator (primary)")]
    public void TabBarThemeIndicatorSizeProvidesCorrectTabIndicatorPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(tabBarTheme: new TabBarThemeData(IndicatorSize: TabBarIndicatorSize.Tab));
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        var controller = new TabController(vsync: new TestVSync(), length: tabs.Count);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Container(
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
            PaintPattern.Paints
                // Divider.
                .Line(color: theme.ColorScheme.OutlineVariant, strokeWidth: 1.0)
                // Tab indicator.
                .Line(
                    color: theme.ColorScheme.Primary,
                    strokeWidth: indicatorWeight,
                    p1: new Offset(indicatorLeft, indicatorY),
                    p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "TabBarTheme.indicatorSize provides correct tab indicator (secondary)")]
    public void TabBarThemeIndicatorSizeProvidesCorrectTabIndicatorSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(tabBarTheme: new TabBarThemeData(IndicatorSize: TabBarIndicatorSize.Label));
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        var controller = new TabController(vsync: new TestVSync(), length: tabs.Count);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Container(
                    alignment: Alignment.TopLeft,
                    child: TabBar.Secondary(controller: controller, tabs: tabs)))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        const double indicatorWeight = 2.0;
        double indicatorY = 48 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints
                // Divider.
                .Line(color: theme.ColorScheme.OutlineVariant, strokeWidth: 1.0)
                // Tab indicator
                .Line(
                    color: theme.ColorScheme.Primary,
                    strokeWidth: indicatorWeight,
                    p1: new Offset(65.75, indicatorY),
                    p2: new Offset(134.25, indicatorY)));
    }

    [Fact(DisplayName = "TabBar divider can use TabBarTheme.dividerColor & TabBarTheme.dividerHeight")]
    public void TabBarDividerCanUseTabBarThemeDividerColorTabBarThemeDividerHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        var dividerColor = new Color(0xff00ff00);
        const double dividerHeight = 10.0;

        var controller = new TabController(length: 3, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                tabBarTheme: new TabBarThemeData(DividerColor: dividerColor, DividerHeight: dividerHeight)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        controller: controller,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")])))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        // Test divider color.
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.Line(color: dividerColor, strokeWidth: dividerHeight));
    }

    [Fact(DisplayName = "dividerColor & dividerHeight overrides TabBarTheme.dividerColor")]
    public void DividerColorDividerHeightOverridesTabBarThemeDividerColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var dividerColor = new Color(0xff0000ff);
        const double dividerHeight = 8.0;

        var controller = new TabController(length: 3, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                tabBarTheme: new TabBarThemeData(DividerColor: MaterialColors.Pink, DividerHeight: 5.0)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        dividerColor: dividerColor,
                        dividerHeight: dividerHeight,
                        controller: controller,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 2"), new Tab(text: "Tab 3")])))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        // Test divider color.
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.Line(color: dividerColor, strokeWidth: dividerHeight));
    }

    [Fact(DisplayName = "TabBar respects TabBarTheme.tabAlignment")]
    public void TabBarRespectsTabBarThemeTabAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => controller1.Dispose());

        // Test non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(TabAlignment: TabAlignment.Center)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        controller: controller1,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 3")])))));

        const double availableWidth = 800.0;
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        double tabOneLeft = (availableWidth / 2) - tabOneRect.Width - MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        double tabTwoRight = (availableWidth / 2) + tabTwoRect.Width + MaterialConstants.TabLabelPadding.Right;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);

        var controller2 = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => controller2.Dispose());

        // Test scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(TabAlignment: TabAlignment.Start)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        isScrollable: true,
                        controller: controller2,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 3")])))));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        tabOneLeft = MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
    }

    [Fact(DisplayName = "TabBar.tabAlignment overrides TabBarTheme.tabAlignment")]
    public void TabBarTabAlignmentOverridesTabBarThemeTabAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => controller1.Dispose());

        /// Test non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(TabAlignment: TabAlignment.Fill)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        tabAlignment: TabAlignment.Center,
                        controller: controller1,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 3")])))));

        const double availableWidth = 800.0;
        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        double tabOneLeft = (availableWidth / 2) - tabOneRect.Width - MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        double tabTwoRight = (availableWidth / 2) + tabTwoRect.Width + MaterialConstants.TabLabelPadding.Right;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);

        var controller2 = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => controller2.Dispose());

        /// Test scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(TabAlignment: TabAlignment.Center)),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        isScrollable: true,
                        tabAlignment: TabAlignment.Start,
                        controller: controller2,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 3")])))));
        tester.PumpAndSettle();

        tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        tabOneLeft = MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        tabTwoRight = MaterialConstants.TabLabelPadding.Horizontal + tabOneRect.Width
            + MaterialConstants.TabLabelPadding.Left
            + tabTwoRect.Width;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
    }

    [Fact(DisplayName = "TabBar labels use colors from TabBarTheme.labelStyle & TabBarTheme.unselectedLabelStyle")]
    public void TabBarLabelsUseColorsFromTabBarThemeLabelStyleTabBarThemeUnselectedLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelStyle = new TextStyle(Color: new Color(0xff0000ff), FontStyle: FontStyle.Italic);
        var unselectedLabelStyle = new TextStyle(Color: new Color(0x950000ff), FontStyle: FontStyle.Italic);
        var tabBarTheme = new TabBarThemeData(LabelStyle: labelStyle, UnselectedLabelStyle: unselectedLabelStyle);

        // Test tab bar with TabBarTheme labelStyle & unselectedLabelStyle.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        // Selected tab should use labelStyle color.
        Assert.Equal(labelStyle.Color, selectedTabIcon.Color);
        Assert.Equal(labelStyle.Color, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use unselectedLabelStyle color.
        Assert.Equal(unselectedLabelStyle.Color, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelStyle.Color, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);
    }

    [Fact(
        DisplayName = "TabBarTheme's labelColor & unselectedLabelColor override labelStyle & "
            + "unselectedLabelStyle colors")]
    public void TabBarThemesLabelColorUnselectedLabelColorOverrideLabelStyleUnselectedLabelStyleColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelColor = new Color(0xfff00000);
        var unselectedLabelColor = new Color(0x95ff0000);
        var labelStyle = new TextStyle(Color: new Color(0xff0000ff), FontStyle: FontStyle.Italic);
        var unselectedLabelStyle = new TextStyle(Color: new Color(0x950000ff), FontStyle: FontStyle.Italic);
        var tabBarTheme = new TabBarThemeData(LabelStyle: labelStyle, UnselectedLabelStyle: unselectedLabelStyle);

        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        // Test tab bar with TabBarTheme labelStyle & unselectedLabelStyle.
        tester.PumpWidget(BuildTabBar());

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        // Selected tab should use the labelStyle color.
        Assert.Equal(labelStyle.Color, selectedTabIcon.Color);
        Assert.Equal(labelStyle.Color, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use the unselectedLabelStyle color.
        Assert.Equal(unselectedLabelStyle.Color, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelStyle.Color, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);

        // Update the TabBarTheme with labelColor & unselectedLabelColor.
        tabBarTheme = new TabBarThemeData(
            LabelColor: labelColor,
            UnselectedLabelColor: unselectedLabelColor,
            LabelStyle: labelStyle,
            UnselectedLabelStyle: unselectedLabelStyle);
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));
        tester.PumpAndSettle();

        selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        // Selected tab should use the labelColor.
        Assert.Equal(labelColor, selectedTabIcon.Color);
        Assert.Equal(labelColor, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use the unselectedLabelColor.
        Assert.Equal(unselectedLabelColor, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelColor, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);
    }

    [Fact(
        DisplayName = "TabBarTheme's labelColor & unselectedLabelColor override TabBar.labelStyle & "
            + "TabBar.unselectedLabelStyle colors")]
    public void TabBarThemesLabelColorUnselectedLabelColorOverrideTabBarLabelStyleTabBarUnselectedLabelStyleCol()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelColor = new Color(0xfff00000);
        var unselectedLabelColor = new Color(0x95ff0000);
        var labelStyle = new TextStyle(Color: new Color(0xff0000ff), FontStyle: FontStyle.Italic);
        var unselectedLabelStyle = new TextStyle(Color: new Color(0x950000ff), FontStyle: FontStyle.Italic);

        Widget BuildTabBar(TabBarThemeData? tabBarTheme = null) => new MaterialApp(
            theme: new ThemeData(tabBarTheme: tabBarTheme),
            home: new Material.Material(
                child: new DefaultTabController(
                    length: 2,
                    child: new TabBar(
                        labelStyle: labelStyle,
                        unselectedLabelStyle: unselectedLabelStyle,
                        tabs: [new Tab(text: Tab1Text), new Tab(text: Tab2Text)]))));

        // Test tab bar with [TabBar.labelStyle] & [TabBar.unselectedLabelStyle].
        tester.PumpWidget(BuildTabBar());

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        // Selected tab should use the [TabBar.labelStyle] color.
        Assert.Equal(labelStyle.Color, selectedTabIcon.Color);
        Assert.Equal(labelStyle.Color, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use the [TabBar.unselectedLabelStyle] color.
        Assert.Equal(unselectedLabelStyle.Color, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelStyle.Color, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);

        // Add TabBarTheme with labelColor & unselectedLabelColor.
        tester.PumpWidget(BuildTabBar(
            tabBarTheme: new TabBarThemeData(LabelColor: labelColor, UnselectedLabelColor: unselectedLabelColor)));
        tester.PumpAndSettle();

        selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        // Selected tab should use the [TabBarTheme.labelColor].
        Assert.Equal(labelColor, selectedTabIcon.Color);
        Assert.Equal(labelColor, selectedTextStyle.Color);
        Assert.Equal(labelStyle.FontStyle, selectedTextStyle.FontStyle);
        // Unselected tab should use the [TabBarTheme.unselectedLabelColor].
        Assert.Equal(unselectedLabelColor, unselectedTabIcon.Color);
        Assert.Equal(unselectedLabelColor, unselectedTextStyle.Color);
        Assert.Equal(unselectedLabelStyle.FontStyle, unselectedTextStyle.FontStyle);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material 2 Tab bar defaults (primary)")]
    public void Material2TabBarDefaultsPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test default label color and label styles.
        tester.PumpWidget(BuildTabBar());

        var theme = new ThemeData(useMaterial3: false);
        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal("Roboto", selectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, selectedLabel.Text.Style!.FontSize);
        Assert.Equal(MaterialColors.White, selectedLabel.Text.Style!.Color);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal("Roboto", unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(MaterialColors.White.WithAlpha(0xB2), unselectedLabel.Text.Style!.Color);

        // Test default labelPadding.
        tester.PumpWidget(BuildTabBar(tabs: SizedTabs, isScrollable: true));

        const double indicatorWeight = 2.0;
        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));

        // Verify tabOne coordinates.
        Assert.Equal(MaterialConstants.TabLabelPadding.Left, tabOneRect.Left);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabOneRect.Bottom);

        // Verify tabTwo coordinates.
        Assert.Equal(tabBar.Width - MaterialConstants.TabLabelPadding.Right, tabTwoRect.Right);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabTwoRect.Bottom);

        // Verify tabOne and tabTwo is separated by right padding of tabOne and left padding of tabTwo.
        Assert.Equal(
            tabTwoRect.Left - MaterialConstants.TabLabelPadding.Left - MaterialConstants.TabLabelPadding.Right,
            tabOneRect.Right);

        // Test default indicator color.
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.Line(color: theme.IndicatorColor));
    }

    [Fact(DisplayName = "Material 2 Tab bar defaults (secondary)")]
    public void Material2TabBarDefaultsSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test default label color and label styles.
        tester.PumpWidget(BuildTabBar(secondaryTabBar: true));

        var theme = new ThemeData(useMaterial3: false);
        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal("Roboto", selectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, selectedLabel.Text.Style!.FontSize);
        Assert.Equal(MaterialColors.White, selectedLabel.Text.Style!.Color);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal("Roboto", unselectedLabel.Text.Style!.FontFamily);
        Assert.Equal(14.0, unselectedLabel.Text.Style!.FontSize);
        Assert.Equal(MaterialColors.White.WithAlpha(0xB2), unselectedLabel.Text.Style!.Color);

        // Test default labelPadding.
        tester.PumpWidget(BuildTabBar(tabs: SizedTabs, isScrollable: true));

        const double indicatorWeight = 2.0;
        Rect tabBar = tester.GetRect(Find.ByType<TabBar>());
        Rect tabOneRect = tester.GetRect(Find.ByKey(SizedTabs[0].Key!));
        Rect tabTwoRect = tester.GetRect(Find.ByKey(SizedTabs[1].Key!));

        // Verify tabOne coordinates.
        Assert.Equal(MaterialConstants.TabLabelPadding.Left, tabOneRect.Left);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabOneRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabOneRect.Bottom);

        // Verify tabTwo coordinates.
        Assert.Equal(tabBar.Width - MaterialConstants.TabLabelPadding.Right, tabTwoRect.Right);
        Assert.Equal(MaterialConstants.TabLabelPadding.Top, tabTwoRect.Top);
        Assert.Equal(tabBar.Bottom - MaterialConstants.TabLabelPadding.Bottom - indicatorWeight, tabTwoRect.Bottom);

        // Verify tabOne and tabTwo are separated by right padding of tabOne and left padding of tabTwo.
        Assert.Equal(
            tabTwoRect.Left - MaterialConstants.TabLabelPadding.Left - MaterialConstants.TabLabelPadding.Right,
            tabOneRect.Right);

        // Test default indicator color.
        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.Line(color: theme.IndicatorColor));
    }

    [Fact(DisplayName = "Material 2 TabBarTheme.indicatorSize provides correct tab indicator (primary)")]
    public void Material2TabBarThemeIndicatorSizeProvidesCorrectTabIndicatorPrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            tabBarTheme: new TabBarThemeData(IndicatorSize: TabBarIndicatorSize.Tab),
            useMaterial3: false);
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        var controller = new TabController(vsync: new TestVSync(), length: tabs.Count);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Container(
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
            PaintPattern.Paints
                // Tab indicator
                .Line(
                    color: theme.IndicatorColor,
                    strokeWidth: indicatorWeight,
                    p1: new Offset(indicatorLeft, indicatorY),
                    p2: new Offset(indicatorRight, indicatorY)));
    }

    [Fact(DisplayName = "Material 2 TabBarTheme.indicatorSize provides correct tab indicator (secondary)")]
    public void Material2TabBarThemeIndicatorSizeProvidesCorrectTabIndicatorSecondary()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(
            tabBarTheme: new TabBarThemeData(IndicatorSize: TabBarIndicatorSize.Label),
            useMaterial3: false);
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        var controller = new TabController(vsync: new TestVSync(), length: tabs.Count);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Container(
                    alignment: Alignment.TopLeft,
                    child: TabBar.Secondary(controller: controller, tabs: tabs)))));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        Assert.Equal(48.0, tabBarBox.Size.Height);

        const double indicatorWeight = 2.0;
        double indicatorY = 48 - (indicatorWeight / 2.0);

        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints
                // Tab indicator
                .Line(
                    color: theme.IndicatorColor,
                    strokeWidth: indicatorWeight,
                    p1: new Offset(66.0, indicatorY),
                    p2: new Offset(134.0, indicatorY)));
    }

    [Fact(DisplayName = "Material 2 TabBar respects TabBarTheme.tabAlignment")]
    public void Material2TabBarRespectsTabBarThemeTabAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        // Test non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                tabBarTheme: new TabBarThemeData(TabAlignment: TabAlignment.Center),
                useMaterial3: false),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        controller: controller,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 3")])))));

        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        double tabOneLeft = (800 / 2.0) - tabOneRect.Width - MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        double tabTwoRight = (800 / 2.0) + tabTwoRect.Width + MaterialConstants.TabLabelPadding.Right;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
    }

    [Fact(DisplayName = "Material 2 TabBar.tabAlignment overrides TabBarTheme.tabAlignment")]
    public void Material2TabBarTabAlignmentOverridesTabBarThemeTabAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TabController(length: 2, vsync: new TestVSync());
        AddTearDown(() => controller.Dispose());

        // Test non-scrollable tab bar.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                tabBarTheme: new TabBarThemeData(TabAlignment: TabAlignment.Fill),
                useMaterial3: false),
            home: new Scaffold(
                appBar: new AppBar(
                    bottom: new TabBar(
                        tabAlignment: TabAlignment.Center,
                        controller: controller,
                        tabs: [new Tab(text: "Tab 1"), new Tab(text: "Tab 3")])))));

        Rect tabOneRect = tester.GetRect(Find.ByType<Tab>().First);
        Rect tabTwoRect = tester.GetRect(Find.ByType<Tab>().Last);

        double tabOneLeft = (800 / 2.0) - tabOneRect.Width - MaterialConstants.TabLabelPadding.Left;
        Assert.Equal(tabOneLeft, tabOneRect.Left);
        double tabTwoRight = (800 / 2.0) + tabTwoRect.Width + MaterialConstants.TabLabelPadding.Right;
        Assert.Equal(tabTwoRight, tabTwoRect.Right);
    }

    [Fact(DisplayName = "Material3 - TabBar indicator respects TabBarTheme.indicatorColor")]
    public void Material3TabBarIndicatorRespectsTabBarThemeIndicatorColor()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        var controller = new TabController(vsync: new TestVSync(), length: tabs.Count);
        AddTearDown(() => controller.Dispose());

        var tabBarThemeIndicatorColor = new Color(0xffff0000);

        Widget BuildTabBar(ThemeData theme) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(controller: controller, tabs: tabs))));

        tester.PumpWidget(BuildTabBar(theme: new ThemeData()));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.RRect(color: new ThemeData().ColorScheme.Primary));

        tester.PumpWidget(BuildTabBar(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(IndicatorColor: tabBarThemeIndicatorColor))));
        tester.PumpAndSettle();

        tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.RRect(color: tabBarThemeIndicatorColor));
    }

    [Fact(DisplayName = "Material2 - TabBar indicator respects TabBarTheme.indicatorColor")]
    public void Material2TabBarIndicatorRespectsTabBarThemeIndicatorColor()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> tabs = [.. Enumerable.Range(0, 4).Select(index => new Tab(text: $"Tab {index}"))];

        var controller = new TabController(vsync: new TestVSync(), length: tabs.Count);
        AddTearDown(() => controller.Dispose());

        var tabBarThemeIndicatorColor = new Color(0xffffff00);

        Widget BuildTabBar(Color? tabBarThemeIndicatorColor = null) => new MaterialApp(
            theme: new ThemeData(
                tabBarTheme: new TabBarThemeData(IndicatorColor: tabBarThemeIndicatorColor),
                useMaterial3: false),
            home: new Material.Material(
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(controller: controller, tabs: tabs))));

        tester.PumpWidget(BuildTabBar(tabBarThemeIndicatorColor: tabBarThemeIndicatorColor));

        RenderBox tabBarBox = tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>());
        PaintAssert.Paints(tabBarBox, PaintPattern.Paints.Line(color: tabBarThemeIndicatorColor));
    }

    [Fact(DisplayName = "TabBarTheme.labelColor resolves material states")]
    public void TabBarThemeLabelColorResolvesMaterialStates()
    {
        using FrameworkDartTester tester = CreateTester();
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

        var tabBarTheme = new TabBarThemeData(LabelColor: labelColor);

        // Test labelColor correctly resolves material states.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        Assert.Equal(selectedColor, selectedTabIcon.Color);
        Assert.Equal(unselectedColor, unselectedTabIcon.Color);
        Assert.Equal(selectedColor, selectedTextStyle.Color);
        Assert.Equal(unselectedColor, unselectedTextStyle.Color);
    }

    [Fact(
        DisplayName = "TabBarTheme.labelColor & TabBarTheme.unselectedLabelColor override material state "
            + "TabBarTheme.labelColor")]
    public void TabBarThemeLabelColorTabBarThemeUnselectedLabelColorOverrideMaterialStateTabBarThemeLabelColor()
    {
        using FrameworkDartTester tester = CreateTester();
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

        var tabBarTheme = new TabBarThemeData(LabelColor: labelColor);

        // Test material state label color.
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));

        IconThemeData selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        IconThemeData unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        TextStyle unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        Assert.Equal(selectedStateColor, selectedTabIcon.Color);
        Assert.Equal(unselectedStateColor, unselectedTabIcon.Color);
        Assert.Equal(selectedStateColor, selectedTextStyle.Color);
        Assert.Equal(unselectedStateColor, unselectedTextStyle.Color);

        // Test labelColor & unselectedLabelColor override material state labelColor.
        tabBarTheme = new TabBarThemeData(LabelColor: selectedColor, UnselectedLabelColor: unselectedColor);
        tester.PumpWidget(BuildTabBar(tabBarTheme: tabBarTheme));
        tester.PumpAndSettle();

        selectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab1Text)));
        unselectedTabIcon = IconTheme.Of(tester.Element(Find.Text(Tab2Text)));
        selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab1Text)).Text.Style!;
        unselectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text(Tab2Text)).Text.Style!;

        Assert.Equal(selectedColor, selectedTabIcon.Color);
        Assert.Equal(unselectedColor, unselectedTabIcon.Color);
        Assert.Equal(selectedColor, selectedTextStyle.Color);
        Assert.Equal(unselectedColor, unselectedTextStyle.Color);
    }

    [Fact(
        DisplayName = "TabBarTheme.textScaler overrides tab label text scale, textScaleFactor = noScaling, "
            + "1.75, 2.0")]
    public void TabBarThemeTextScalerOverridesTabLabelTextScaleTextScaleFactorNoScaling17520()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> tabs = ["Tab 1", "Tab 2"];

        Widget BuildTabs(TextScaler? textScaler = null) => new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(TextScaler: textScaler)),
            home: new MediaQuery(
                data: new MediaQueryData(TextScaler: TextScaler.Linear(3.0)),
                child: new DefaultTabController(
                    length: tabs.Count,
                    child: new Scaffold(
                        appBar: new AppBar(
                            bottom: new TabBar(tabs: tabs.Select(tab => new Tab(text: tab)).ToList()))))));

        tester.PumpWidget(BuildTabs(textScaler: TextScaler.NoScaling));

        Size labelSize = tester.GetSize(Find.Text("Tab 1"));
        Assert.Equal(new Size(70.5, 20.0), labelSize);

        tester.PumpWidget(BuildTabs(textScaler: TextScaler.Linear(1.75)));
        tester.PumpAndSettle();

        labelSize = tester.GetSize(Find.Text("Tab 1"));
        Assert.Equal(new Size(123.0, 35.0), labelSize);

        tester.PumpWidget(BuildTabs(textScaler: TextScaler.Linear(2.0)));
        tester.PumpAndSettle();

        labelSize = tester.GetSize(Find.Text("Tab 1"));
        Assert.Equal(new Size(140.5, 40.0), labelSize);
    }

    [Fact(DisplayName = "TabBarTheme indicatorAnimation can customize tab indicator animation")]
    public void TabBarThemeIndicatorAnimationCanCustomizeTabIndicatorAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        const double indicatorWidth = 50.0;
        List<Widget> tabs = [
            .. Enumerable.Range(0, 4).Select(
                index => new Tab(key: new ValueKey<int>(index), child: new SizedBox(width: indicatorWidth))),
        ];

        TabController controller = CreateTabController(vsync: new TestVSync(), length: tabs.Count);

        Widget BuildTab(TabIndicatorAnimation? indicatorAnimation = null) => new MaterialApp(
            theme: new ThemeData(tabBarTheme: new TabBarThemeData(IndicatorAnimation: indicatorAnimation)),
            home: new Material.Material(
                child: new Container(
                    alignment: Alignment.TopLeft,
                    child: new TabBar(controller: controller, tabs: tabs))));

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

        // Start moving tab indicator.
        controller.Offset = 0.2;
        tester.Pump();
        toRect = Rect.FromLTRB(275.0, 0.0, 325.0, 48.0);
        PaintAssert.Paints(
            tabBarBox,
            PaintPattern.Paints.RRect(
                rrect: TabIndicatorRRectElasticAnimation(tabBarBox, currentRect, fromRect, toRect, 0.2)));
    }

    [Fact(
        DisplayName = "Tab bar inherits fontFamily from theme when labelStyle and unselectedLabelStyle are "
            + "specified")]
    public void TabBarInheritsFontFamilyFromThemeWhenLabelStyleAndUnselectedLabelStyleAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        const string fontFamily = "TestFont";
        tester.PumpWidget(BuildTabBar(fontFamily: fontFamily));

        RenderParagraph selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(fontFamily, selectedLabel.Text.Style!.FontFamily);
        RenderParagraph unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(fontFamily, unselectedLabel.Text.Style!.FontFamily);

        tester.PumpWidget(BuildTabBar(
            fontFamily: fontFamily,
            localTabBarTheme: new TabBarThemeData(
                LabelStyle: new TextStyle(),
                UnselectedLabelStyle: new TextStyle())));

        selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(fontFamily, selectedLabel.Text.Style!.FontFamily);
        unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(fontFamily, unselectedLabel.Text.Style!.FontFamily);

        tester.PumpWidget(BuildTabBar(
            fontFamily: fontFamily,
            labelStyle: new TextStyle(),
            unselectedLabelStyle: new TextStyle()));

        selectedLabel = GetText(tester, Tab1Text);
        Assert.Equal(fontFamily, selectedLabel.Text.Style!.FontFamily);
        unselectedLabel = GetText(tester, Tab2Text);
        Assert.Equal(fontFamily, unselectedLabel.Text.Style!.FontFamily);

        // if inherit is false, the fontFamily should not be applied
        tester.PumpWidget(BuildTabBar(
            fontFamily: fontFamily,
            localTabBarTheme: new TabBarThemeData(
                LabelStyle: new TextStyle(Inherit: false),
                UnselectedLabelStyle: new TextStyle(Inherit: false))));

        selectedLabel = GetText(tester, Tab1Text);
        Assert.Null(selectedLabel.Text.Style!.FontFamily);
        unselectedLabel = GetText(tester, Tab2Text);
        Assert.Null(unselectedLabel.Text.Style!.FontFamily);

        tester.PumpWidget(BuildTabBar(
            fontFamily: fontFamily,
            labelStyle: new TextStyle(Inherit: false),
            unselectedLabelStyle: new TextStyle(Inherit: false)));

        selectedLabel = GetText(tester, Tab1Text);
        Assert.Null(selectedLabel.Text.Style!.FontFamily);
        unselectedLabel = GetText(tester, Tab2Text);
        Assert.Null(unselectedLabel.Text.Style!.FontFamily);
    }

    [Fact(DisplayName = "TabBar inherits splashBorderRadius from theme")]
    public void TabBarInheritsSplashBorderRadiusFromTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xfff44336);
        const double radius = 20;
        tester.PumpWidget(new Material.Material(
            child: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new DefaultTabController(
                    length: 1,
                    child: new TabBarTheme(
                        data: new TabBarThemeData(SplashBorderRadius: BorderRadius.All(Radius.Circular(radius))),
                        child: new TabBar(
                            overlayColor: new WidgetStateMapper<Color?>(
                            [
                                new(WidgetState.Hovered, hoverColor),
                                new(WidgetStatesConstraint.Any, MaterialColors.Black54),
                            ]),
                            tabs: [new Tab(child: new Text(""))]))))));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Tab>()));
        tester.PumpAndSettle();
        Finder findInkWell = Find.ByType<InkWell>();

        BuildContext context = tester.Element(findInkWell);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(context),
            PaintPattern.Paints.RRect(
                color: hoverColor,
                rrect: RRect.FromRectAndRadius(tester.GetRect(findInkWell), Radius.Circular(radius))));
        gesture.RemovePointer();
    }
}
