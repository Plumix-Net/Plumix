using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_fill_viewport_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverFillViewportDartParityTests
{
    private static Widget Build(Widget sliver) => new Directionality(
        textDirection: TextDirection.Ltr,
        child: new CustomScrollView(slivers: [sliver]));

    private static SliverChildListDelegate Delegate(params Widget[] children) => new(
        children,
        addAutomaticKeepAlives: false,
        addSemanticIndexes: false);

    private static void ExpectPages(params int[] visible)
    {
        for (int page = 0; page < 5; page += 1)
        {
            Finder text = Find.Text($"{page}");
            if (visible.Contains(page))
            {
                Finds.OneWidget(text);
            }
            else
            {
                Finds.Nothing(text);
            }
        }
    }

    [DebugOnlyFact(DisplayName = "SliverFillViewport control test")]
    public void SliverFillViewportControlTest()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        tester.PumpWidget(Build(new SliverFillViewport(Delegate(
        [
            .. Enumerable.Range(0, 20).Select(i => new ColoredBox(
                color: new Color(0xff00ff00),
                child: new Text($"{i}", textDirection: TextDirection.Ltr))),
        ]))));

        Assert.Equal(600.0, tester.RenderObject<RenderBox>(Find.ByType<ColoredBox>().First).Size.Height);
        ExpectPages(0);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, -700.0));
        tester.Pump();
        ExpectPages(1, 2);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 200.0));
        tester.Pump();
        ExpectPages(0, 1);

        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 700.0));
        tester.Pump();
        Assert.Equal(600.0, tester.RenderObject<RenderBox>(Find.ByType<ColoredBox>().First).Size.Height);
        ExpectPages(0);

        // The textScaler lines are not in Dart's dump: there a SystemTextScaler with a factor of 1.0 equals
        // TextScaler.noScaling, which a C# record of another type cannot.
        RenderObject viewport = tester.RenderObject<RenderObject>(Find.ByType<SliverFillViewport>().First);
        Assert.Equal(
            """
            RenderSliverFractionalPadding#00000 relayoutBoundary=up1
             │ needs compositing
             │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)
             │ constraints: SliverConstraints(AxisDirection.down,
             │   GrowthDirection.forward, ScrollDirection.idle, scrollOffset:
             │   0.0, precedingScrollExtent: 0.0, remainingPaintExtent: 600.0,
             │   crossAxisExtent: 800.0, crossAxisDirection:
             │   AxisDirection.right, viewportMainAxisExtent: 600.0,
             │   remainingCacheExtent: 850.0, cacheOrigin: 0.0)
             │ geometry: SliverGeometry(scrollExtent: 12000.0, paintExtent:
             │   600.0, maxPaintExtent: 12000.0, hasVisualOverflow: true,
             │   cacheExtent: 850.0)
             │
             └─child: RenderSliverFillViewport#00000 relayoutBoundary=up2
               │ needs compositing
               │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)
               │ constraints: SliverConstraints(AxisDirection.down,
               │   GrowthDirection.forward, ScrollDirection.idle, scrollOffset:
               │   0.0, precedingScrollExtent: 0.0, remainingPaintExtent: 600.0,
               │   crossAxisExtent: 800.0, crossAxisDirection:
               │   AxisDirection.right, viewportMainAxisExtent: 600.0,
               │   remainingCacheExtent: 850.0, cacheOrigin: 0.0)
               │ geometry: SliverGeometry(scrollExtent: 12000.0, paintExtent:
               │   600.0, maxPaintExtent: 12000.0, hasVisualOverflow: true,
               │   cacheExtent: 850.0)
               │ currently live children: 0 to 1
               │
               ├─child with index 0: RenderRepaintBoundary#00000
               │ │ needs compositing
               │ │ parentData: index=0; layoutOffset=0.0
               │ │ constraints: BoxConstraints(w=800.0, h=600.0)
               │ │ layer: OffsetLayer#00000
               │ │ size: Size(800.0, 600.0)
               │ │ metrics: 66.7% useful (1 bad vs 2 good)
               │ │ diagnosis: insufficient data to draw conclusion (less than five
               │ │   repaints)
               │ │
               │ └─child: RenderColoredBox#00000
               │   │ parentData: <none> (can use size)
               │   │ constraints: BoxConstraints(w=800.0, h=600.0)
               │   │ size: Size(800.0, 600.0)
               │   │ behavior: opaque
               │   │
               │   └─child: RenderParagraph#00000
               │     │ parentData: <none> (can use size)
               │     │ constraints: BoxConstraints(w=800.0, h=600.0)
               │     │ semantics node: SemanticsNode#2
               │     │ size: Size(800.0, 600.0)
               │     │ textAlign: start
               │     │ textDirection: ltr
               │     │ softWrap: wrapping at box width
               │     │ overflow: clip
               │     │ textScaler: SystemTextScaler (no scaling)
               │     │ maxLines: unlimited
               │     │ devicePixelRatio: 3.0
               │     ╘═╦══ text ═══
               │       ║ TextSpan:
               │       ║   <all styles inherited>
               │       ║   "0"
               │       ╚═══════════
               └─child with index 1: RenderRepaintBoundary#00000
                 │ needs compositing
                 │ parentData: index=1; layoutOffset=600.0
                 │ constraints: BoxConstraints(w=800.0, h=600.0)
                 │ layer: OffsetLayer#00000 DETACHED
                 │ size: Size(800.0, 600.0)
                 │ metrics: 50.0% useful (1 bad vs 1 good)
                 │ diagnosis: insufficient data to draw conclusion (less than five
                 │   repaints)
                 │
                 └─child: RenderColoredBox#00000
                   │ parentData: <none> (can use size)
                   │ constraints: BoxConstraints(w=800.0, h=600.0)
                   │ size: Size(800.0, 600.0)
                   │ behavior: opaque
                   │
                   └─child: RenderParagraph#00000
                     │ parentData: <none> (can use size)
                     │ constraints: BoxConstraints(w=800.0, h=600.0)
                     │ semantics node: SemanticsNode#3
                     │ size: Size(800.0, 600.0)
                     │ textAlign: start
                     │ textDirection: ltr
                     │ softWrap: wrapping at box width
                     │ overflow: clip
                     │ textScaler: SystemTextScaler (no scaling)
                     │ maxLines: unlimited
                     │ devicePixelRatio: 3.0
                     ╘═╦══ text ═══
                       ║ TextSpan:
                       ║   <all styles inherited>
                       ║   "1"
                       ╚═══════════

            """,
            FrameworkDartTester.IgnoringHashCodes(viewport.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }

    [Fact(DisplayName = "SliverFillViewport padding test")]
    public void SliverFillViewportPaddingTest()
    {
        using var tester = new FrameworkDartTester();
        SliverChildListDelegate @delegate = Delegate(new Text("0"));

        tester.PumpWidget(Build(new SliverFillViewport(@delegate, viewportFraction: 0.5)));
        RenderSliver withPadding = tester.RenderObject<RenderSliver>(Find.ByType<SliverFillViewport>());
        Assert.Equal(600.0, withPadding.Geometry!.PaintExtent);

        tester.PumpWidget(Build(new SliverFillViewport(@delegate, padEnds: false, viewportFraction: 0.5)));
        RenderSliver withoutPadding = tester.RenderObject<RenderSliver>(Find.ByType<SliverFillViewport>());
        Assert.Equal(300.0, withoutPadding.Geometry!.PaintExtent);
    }

    [Fact(DisplayName = "SliverFillViewport semantics respects allowImplicitScrolling")]
    public void SliverFillViewportSemanticsRespectsAllowImplicitScrolling()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(Build(new SliverFillViewport(
            Delegate(new Text("Page 1"), new Text("Page 2")),
            allowImplicitScrolling: false)));
        semantics.ExpectIncludesNodeWith(label: "Page 1");
        Assert.False(semantics.IncludesNodeWith(label: "Page 2"));

        tester.PumpWidget(Build(new SliverFillViewport(Delegate(new Text("Page 1"), new Text("Page 2")))));
        semantics.ExpectIncludesNodeWith(label: "Page 1");
        semantics.ExpectIncludesNodeWith(label: "Page 2");

        semantics.Dispose();
    }
}
