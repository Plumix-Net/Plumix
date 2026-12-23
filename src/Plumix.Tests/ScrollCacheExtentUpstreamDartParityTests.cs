using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_cache_extent_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollCacheExtentUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CustomScrollView respects scrollCacheExtent")]
    public void CustomScrollViewRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(scrollCacheExtent: ScrollCacheExtent.Viewport(1.0))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "ListView respects scrollCacheExtent")]
    public void ListViewRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(scrollCacheExtent: ScrollCacheExtent.Viewport(1.0))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "ListView.builder respects scrollCacheExtent")]
    public void ListViewBuilderRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
                itemBuilder: (context, index) => new Text(""),
                itemCount: 0)));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "ListView.separated respects scrollCacheExtent")]
    public void ListViewSeparatedRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Separated(
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
                itemBuilder: (context, index) => new Text(""),
                separatorBuilder: (context, index) => new Text(""),
                itemCount: 0)));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "ListView.custom respects scrollCacheExtent")]
    public void ListViewCustomRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Custom(
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
                childrenDelegate: new SliverChildListDelegate([]))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "GridView respects scrollCacheExtent")]
    public void GridViewRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new GridView(
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
                gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 1))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "GridView.builder respects scrollCacheExtent")]
    public void GridViewBuilderRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: GridView.Builder(
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
                gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 1),
                itemBuilder: (context, index) => new Text(""),
                itemCount: 0)));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "GridView.custom respects scrollCacheExtent")]
    public void GridViewCustomRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: GridView.Custom(
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.0),
                gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 1),
                childrenDelegate: new SliverChildListDelegate([]))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "GridView.count respects scrollCacheExtent")]
    public void GridViewCountRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: GridView.Count(scrollCacheExtent: ScrollCacheExtent.Viewport(1.0), crossAxisCount: 1)));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "GridView.extent respects scrollCacheExtent")]
    public void GridViewExtentRespectsScrollCacheExtent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: GridView.Extent(scrollCacheExtent: ScrollCacheExtent.Viewport(1.0), maxCrossAxisExtent: 100.0)));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(1.0), viewport.ScrollCacheExtent);
    }

    [Fact(DisplayName = "shrinkWrap in unbounded context with scrollCacheExtent style viewport")]
    public void ShrinkWrapInUnboundedContextWithScrollCacheExtentStyleViewport()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(child: ListView.Builder(
                scrollCacheExtent: ScrollCacheExtent.Viewport(0.5),
                shrinkWrap: true,
                itemCount: 20,
                itemBuilder: (context, index) => new Text($"{index}")))));

        Finds.OneWidget(Find.Text("0"));
        Finds.OneWidget(Find.Text("19"));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ScrollView respects scrollCacheExtent (pixels)")]
    public void ScrollViewRespectsScrollCacheExtentPixels()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(scrollCacheExtent: ScrollCacheExtent.Pixels(100.0))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Pixels(100.0), viewport.ScrollCacheExtent);
        // The deprecated getter should still return the value.
        Assert.Equal(100.0, viewport.CacheExtent);
        Assert.Equal(CacheExtentStyle.Pixel, viewport.CacheExtentStyle);
    }

    [Fact(DisplayName = "ScrollView respects scrollCacheExtent (viewport)")]
    public void ScrollViewRespectsScrollCacheExtentViewport()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(scrollCacheExtent: ScrollCacheExtent.Viewport(2.0))));
        RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
        Assert.Equal(ScrollCacheExtent.Viewport(2.0), viewport.ScrollCacheExtent);
        // The deprecated getter should still return the value.
        Assert.Equal(2.0, viewport.CacheExtent);
        Assert.Equal(CacheExtentStyle.Viewport, viewport.CacheExtentStyle);
    }

    [Fact(DisplayName = "Semantics nodes in cache extent are marked as hidden")]
    public void SemanticsNodesInCacheExtentAreMarkedAsHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                scrollCacheExtent: ScrollCacheExtent.Pixels(100.0),
                itemCount: 20,
                itemBuilder: (context, index) => new SizedBox(height: 100.0, child: new Text($"Item {index}")))));

        // Viewport height is 600 by default.
        // Items 0-5 are visible (0-600).
        // Item 6 is in cache extent (600-700).
        // Item 7 is outside (700-800).
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 5"));
        Finds.OneWidget(Find.Text("Item 6", skipOffstage: false));
        Finds.Nothing(Find.Text("Item 7", skipOffstage: false));

        // Check semantics
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Item 5")),
            SemanticsMatchers.MatchesSemantics(label: "Item 5"));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Item 6", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(label: "Item 6", isHidden: true));

        handle.Dispose();
    }

    [Fact(DisplayName = "Semantics nodes in cache extent (viewport) are marked as hidden")]
    public void SemanticsNodesInCacheExtentViewportAreMarkedAsHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: ListView.Builder(
                scrollCacheExtent: ScrollCacheExtent.Viewport(2.0),
                itemCount: 20,
                itemBuilder: (context, index) => new SizedBox(height: 100.0, child: new Text($"Item {index}")))));

        // Viewport height is 600 by default.
        // Cache extent is 2.0 * 600 = 1200.
        // Items 0-5 are visible (0-600).
        // Items 6-17 are in cache extent (600-1800).
        // Item 18 starts at 1800, so it is just outside.
        Finds.OneWidget(Find.Text("Item 0"));
        Finds.OneWidget(Find.Text("Item 5"));
        Finds.OneWidget(Find.Text("Item 6", skipOffstage: false));
        Finds.OneWidget(Find.Text("Item 17", skipOffstage: false));
        Finds.Nothing(Find.Text("Item 18", skipOffstage: false));

        // Check semantics
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Item 5")),
            SemanticsMatchers.MatchesSemantics(label: "Item 5"));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Item 6", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(label: "Item 6", isHidden: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.Text("Item 17", skipOffstage: false)),
            SemanticsMatchers.MatchesSemantics(label: "Item 17", isHidden: true));

        handle.Dispose();
    }
}
