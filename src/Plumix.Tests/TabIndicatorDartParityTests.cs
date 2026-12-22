using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/tabs_test.dart (material_ui 1.11.1): the tests the 1.0.0 -> 1.11.1 delta
// added.

[Collection(SchedulerTestCollection.Name)]
public sealed class TabIndicatorDartParityTests
{
    private static readonly Color IndicatorColor = new(0xFF00FF00);

    private static Widget App(Widget tabBar, int length, TabBarThemeData? theme = null) => new MaterialApp(
        theme: new ThemeData(tabBarTheme: theme),
        home: new Material.Material(child: new Align(
            alignment: Alignment.TopLeft,
            child: new DefaultTabController(length: length, child: tabBar))));

    private static Widget WeightlessTabBar(bool secondary, Decoration? indicator = null)
    {
        Widget[] tabs = [new Tab(text: "A"), new Tab(text: "B")];
        return secondary
            ? TabBar.Secondary(indicator: indicator, indicatorWeight: 0.0, tabs: tabs)
            : new TabBar(indicator: indicator, indicatorWeight: 0.0, tabs: tabs);
    }

    [Fact]
    public void Material3PrimaryTabIndicatorHasAMinimumWidthOf24Dp()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            new TabBar(tabs: [new Tab(text: "A"), new Tab(text: "Medium"), new Tab(text: "Longer Tab")]),
            length: 3));

        Rect bar = tester.GetRect(Find.ByType<TabBar>());
        Rect label = tester.GetRect(Find.Text("A"));
        Assert.True(label.Width < 24.0);
        double center = label.Center.Dx - bar.Left;
        PaintAssert.Paints(
            tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>()),
            PaintPattern.Paints.RRect(
                color: Theme.Of(tester.Element(Find.ByType<TabBar>())).ColorScheme.Primary,
                rrect: RRect.FromRectAndCorners(
                    Rect.FromLTRB(center - 12.0, bar.Height - 3.0, center + 12.0, bar.Height),
                    topLeft: Radius.Circular(3.0),
                    topRight: Radius.Circular(3.0))));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AcceptsAZeroIndicatorWeightWhenTheIndicatorComesFromTheTheme(bool secondary)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            WeightlessTabBar(secondary),
            length: 2,
            theme: new TabBarThemeData(
                Indicator: new BoxDecoration(Color: IndicatorColor),
                IndicatorSize: TabBarIndicatorSize.Tab)));
        Assert.Null(tester.TakeException());

        // The tab height with no weight added by the zero indicatorWeight.
        Assert.Equal(46.0, tester.GetSize(Find.ByType<TabBar>()).Height);
        PaintAssert.Paints(
            tester.FirstRenderObject<RenderBox>(Find.ByType<TabBar>()),
            PaintPattern.Paints.Rect(rect: Rect.FromLTRB(0.0, 0.0, 400.0, 46.0), color: IndicatorColor));
    }

    [Fact]
    public void AcceptsAZeroIndicatorWeightWhenTheIndicatorIsProvidedOnTheWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(WeightlessTabBar(false, new BoxDecoration(Color: IndicatorColor)), length: 2));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void ThrowsForAZeroIndicatorWeightWithTheDefaultUnderlineIndicator(bool secondary)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(WeightlessTabBar(secondary), length: 2));
        var error = Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Contains("Invalid indicatorWeight for TabBar.", error.Message, StringComparison.Ordinal);
    }
}
