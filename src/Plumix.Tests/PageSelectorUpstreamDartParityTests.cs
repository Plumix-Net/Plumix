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

// Dart parity source: material_ui/test/page_selector_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PageSelectorUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PageSelector responds correctly to setting the TabController index")]
    public void PageSelectorRespondsCorrectlyToSettingTheTabControllerIndex()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabController = new TabController(vsync: new TestVSync(), length: 3);
        AddTearDown(() => tabController.Dispose());
        tester.PumpWidget(BuildFrame(tabController));

        Assert.Equal(0, tabController.Index);
        Assert.Equal(new List<Color> { KSelectedColor, KUnselectedColor, KUnselectedColor }, IndicatorColors(tester));

        tabController.Index = 1;
        tester.Pump();
        Assert.Equal(1, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        tabController.Index = 2;
        tester.Pump();
        Assert.Equal(2, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KUnselectedColor, KSelectedColor }, IndicatorColors(tester));
    }

    [Fact(DisplayName = "PageSelector responds correctly to TabController.animateTo()")]
    public void PageSelectorRespondsCorrectlyToTabControllerAnimateTo()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabController = new TabController(vsync: new TestVSync(), length: 3);
        AddTearDown(() => tabController.Dispose());
        tester.PumpWidget(BuildFrame(tabController));

        Assert.Equal(0, tabController.Index);
        Assert.Equal(new List<Color> { KSelectedColor, KUnselectedColor, KUnselectedColor }, IndicatorColors(tester));

        tabController.AnimateTo(1, duration: Ms(200));
        tester.Pump();
        // Verify that indicator 0's color is becoming increasingly transparent,
        // and indicator 1's color is becoming increasingly opaque during the
        // 200ms animation. Indicator 2 remains transparent throughout.
        tester.Pump(Ms(10));
        List<Color> colors = IndicatorColors(tester);
        Assert.True(colors[0].Alpha > colors[1].Alpha);
        Assert.Equal(KUnselectedColor, colors[2]);
        tester.Pump(Ms(175));
        colors = IndicatorColors(tester);
        Assert.True(colors[0].Alpha < colors[1].Alpha);
        Assert.Equal(KUnselectedColor, colors[2]);
        tester.PumpAndSettle();
        Assert.Equal(1, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        tabController.AnimateTo(2, duration: Ms(200));
        tester.Pump();
        // Same animation test as above for indicators 1 and 2.
        tester.Pump(Ms(10));
        colors = IndicatorColors(tester);
        Assert.True(colors[1].Alpha > colors[2].Alpha);
        Assert.Equal(KUnselectedColor, colors[0]);
        tester.Pump(Ms(175));
        colors = IndicatorColors(tester);
        Assert.True(colors[1].Alpha < colors[2].Alpha);
        Assert.Equal(KUnselectedColor, colors[0]);
        tester.PumpAndSettle();
        Assert.Equal(2, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KUnselectedColor, KSelectedColor }, IndicatorColors(tester));
    }

    [Fact(DisplayName = "PageSelector responds correctly to TabBarView drags")]
    public void PageSelectorRespondsCorrectlyToTabBarViewDrags()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabController = new TabController(vsync: new TestVSync(), initialIndex: 1, length: 3);
        AddTearDown(() => tabController.Dispose());
        tester.PumpWidget(BuildFrame(tabController));

        Assert.Equal(1, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), PointerDeviceKind.Touch);

        // Drag to the left moving the selection towards indicator 2. Indicator 2's
        // opacity should increase and Indicator 1's opacity should decrease.
        gesture.MoveBy(new Offset(-100.0, 0.0));
        tester.PumpAndSettle();
        List<Color> colors = IndicatorColors(tester);
        Assert.True(colors[1].Alpha > colors[2].Alpha);
        Assert.Equal(KUnselectedColor, colors[0]);

        // Drag back to where we started.
        gesture.MoveBy(new Offset(100.0, 0.0));
        tester.PumpAndSettle();
        colors = IndicatorColors(tester);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        // Drag to the left moving the selection towards indicator 0. Indicator 0's
        // opacity should increase and Indicator 1's opacity should decrease.
        gesture.MoveBy(new Offset(100.0, 0.0));
        tester.PumpAndSettle();
        colors = IndicatorColors(tester);
        Assert.True(colors[1].Alpha > colors[0].Alpha);
        Assert.Equal(KUnselectedColor, colors[2]);

        // Drag back to where we started.
        gesture.MoveBy(new Offset(-100.0, 0.0));
        tester.PumpAndSettle();
        colors = IndicatorColors(tester);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        // Completing the gesture doesn't change anything
        gesture.Up();
        tester.PumpAndSettle();
        colors = IndicatorColors(tester);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        // Fling to the left, selects indicator 2
        tester.Fling(Find.ByType<TabBarView>(), new Offset(-100.0, 0.0), 1000.0);
        tester.PumpAndSettle();
        Assert.Equal(new List<Color> { KUnselectedColor, KUnselectedColor, KSelectedColor }, IndicatorColors(tester));

        // Fling to the right, selects indicator 1
        tester.Fling(Find.ByType<TabBarView>(), new Offset(100.0, 0.0), 1000.0);
        tester.PumpAndSettle();
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));
    }

    [Fact(DisplayName = "PageSelector indicatorColors")]
    public void PageSelectorIndicatorColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var kRed = new Color(0xFFFF0000);
        var kBlue = new Color(0xFF0000FF);

        var tabController = new TabController(vsync: new TestVSync(), initialIndex: 1, length: 3);
        AddTearDown(() => tabController.Dispose());
        tester.PumpWidget(BuildFrame(tabController, color: kRed, selectedColor: kBlue));

        Assert.Equal(1, tabController.Index);
        Assert.Equal(new List<Color> { kRed, kBlue, kRed }, IndicatorColors(tester));

        tabController.Index = 0;
        tester.PumpAndSettle();
        Assert.Equal(new List<Color> { kBlue, kRed, kRed }, IndicatorColors(tester));
    }

    [Fact(DisplayName = "PageSelector indicatorSize")]
    public void PageSelectorIndicatorSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabController = new TabController(vsync: new TestVSync(), initialIndex: 1, length: 3);
        AddTearDown(() => tabController.Dispose());
        tester.PumpWidget(BuildFrame(tabController, indicatorSize: 16.0));

        IEnumerable<Element> indicatorElements = Find.Descendant(
            of: Find.ByType<TabPageSelector>(),
            matching: Find.ByType<TabPageSelectorIndicator>()).Evaluate();

        // Indicators get an 8 pixel margin, 16 + 8 = 24.
        foreach (var indicatorElement in indicatorElements)
        {
            Assert.Equal(new Size(24.0, 24.0), indicatorElement.Size);
        }

        Assert.Equal(24.0, tester.GetSize(Find.ByType<TabPageSelector>()).Height);
    }

    [Fact(DisplayName = "PageSelector circle border")]
    public void PageSelectorCircleBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        var tabController = new TabController(vsync: new TestVSync(), initialIndex: 1, length: 3);
        AddTearDown(() => tabController.Dispose());

        IEnumerable<TabPageSelectorIndicator> indicators = null!;

        // Default border
        tester.PumpWidget(BuildFrame(tabController));
        indicators = tester.WidgetList<TabPageSelectorIndicator>(Find.Descendant(
            of: Find.ByType<TabPageSelector>(),
            matching: Find.ByType<TabPageSelectorIndicator>()));
        foreach (var indicator in indicators)
        {
            Assert.Equal(BorderStyle.Solid, indicator.BorderStyle);
        }

        // No border
        tester.PumpWidget(BuildFrame(tabController, borderStyle: BorderStyle.None));
        indicators = tester.WidgetList<TabPageSelectorIndicator>(Find.Descendant(
            of: Find.ByType<TabPageSelector>(),
            matching: Find.ByType<TabPageSelectorIndicator>()));
        foreach (var indicator in indicators)
        {
            Assert.Equal(BorderStyle.None, indicator.BorderStyle);
        }

        // Solid border
        tester.PumpWidget(BuildFrame(tabController, borderStyle: BorderStyle.Solid));
        indicators = tester.WidgetList<TabPageSelectorIndicator>(Find.Descendant(
            of: Find.ByType<TabPageSelector>(),
            matching: Find.ByType<TabPageSelectorIndicator>()));
        foreach (var indicator in indicators)
        {
            Assert.Equal(BorderStyle.Solid, indicator.BorderStyle);
        }
    }

    [Fact(DisplayName = "PageSelector responds correctly to TabController.animateTo() from the default tab controller")]
    public void PageSelectorRespondsCorrectlyToTabControllerAnimateToFromTheDefaultTabController()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Theme(
                    data: new ThemeData(colorScheme: ColorScheme.Light().CopyWith(secondary: KSelectedColor)),
                    child: SizedBox.Expand(child: new Center(child: SizedBox.Square(
                        dimension: 400.0,
                        child: new DefaultTabController(
                            length: 3,
                            child: new Column(children: [
                                new TabPageSelector(),
                                new Flexible(child: new TabBarView(children: [
                                    new Center(child: new Text("0")),
                                    new Center(child: new Text("1")),
                                    new Center(child: new Text("2"))
                                ]))
                            ])))))))));

        TabController tabController = DefaultTabController.Of(tester.Element(Find.ByType<TabPageSelector>()));

        Assert.Equal(0, tabController.Index);
        Assert.Equal(new List<Color> { KSelectedColor, KUnselectedColor, KUnselectedColor }, IndicatorColors(tester));

        tabController.AnimateTo(1, duration: Ms(200));
        tester.Pump();
        // Verify that indicator 0's color is becoming increasingly transparent,
        // and indicator 1's color is becoming increasingly opaque during the
        // 200ms animation. Indicator 2 remains transparent throughout.
        tester.Pump(Ms(10));
        List<Color> colors = IndicatorColors(tester);
        Assert.True(colors[0].Alpha > colors[1].Alpha);
        Assert.Equal(KUnselectedColor, colors[2]);
        tester.Pump(Ms(175));
        colors = IndicatorColors(tester);
        Assert.True(colors[0].Alpha < colors[1].Alpha);
        Assert.Equal(KUnselectedColor, colors[2]);
        tester.PumpAndSettle();
        Assert.Equal(1, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KSelectedColor, KUnselectedColor }, IndicatorColors(tester));

        tabController.AnimateTo(2, duration: Ms(200));
        tester.Pump();
        // Same animation test as above for indicators 1 and 2.
        tester.Pump(Ms(10));
        colors = IndicatorColors(tester);
        Assert.True(colors[1].Alpha > colors[2].Alpha);
        Assert.Equal(KUnselectedColor, colors[0]);
        tester.Pump(Ms(175));
        colors = IndicatorColors(tester);
        Assert.True(colors[1].Alpha < colors[2].Alpha);
        Assert.Equal(KUnselectedColor, colors[0]);
        tester.PumpAndSettle();
        Assert.Equal(2, tabController.Index);
        Assert.Equal(new List<Color> { KUnselectedColor, KUnselectedColor, KSelectedColor }, IndicatorColors(tester));
    }

    private static readonly Color KSelectedColor = new(0xFF00FF00);

    private static readonly Color KUnselectedColor = MaterialColors.Transparent;

    private static Widget BuildFrame(
        TabController tabController,
        Color? color = null,
        Color? selectedColor = null,
        double indicatorSize = 12.0,
        BorderStyle? borderStyle = null)
    {
        return new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Theme(
                    data: new ThemeData(colorScheme: ColorScheme.Light().CopyWith(secondary: KSelectedColor)),
                    child: SizedBox.Expand(child: new Center(child: SizedBox.Square(
                        dimension: 400.0,
                        child: new Column(children: [
                            new TabPageSelector(
                                controller: tabController,
                                color: color,
                                selectedColor: selectedColor,
                                indicatorSize: indicatorSize,
                                borderStyle: borderStyle),
                            new Flexible(child: new TabBarView(
                                controller: tabController,
                                children: [
                                    new Center(child: new Text("0")),
                                    new Center(child: new Text("1")),
                                    new Center(child: new Text("2"))
                                ]))
                        ])))))));
    }

    private static List<Color> IndicatorColors(FrameworkDartTester tester)
    {
        IEnumerable<TabPageSelectorIndicator> indicators = tester.WidgetList<TabPageSelectorIndicator>(Find.Descendant(
            of: Find.ByType<TabPageSelector>(),
            matching: Find.ByType<TabPageSelectorIndicator>()));
        return indicators.Select<TabPageSelectorIndicator, Color>(indicator => indicator.BackgroundColor).ToList();
    }
}
