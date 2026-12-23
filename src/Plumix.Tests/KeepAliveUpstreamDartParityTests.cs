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

// Dart parity source: flutter/packages/flutter/test/widgets/keep_alive_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class KeepAliveUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "KeepAlive debugTypicalAncestorWidgetClass")]
    public void KeepAliveDebugTypicalAncestorWidgetClass()
    {
        var keepAlive = new KeepAlive(keepAlive: false, child: new Container());
        Assert.Equal(
            "SliverWithKeepAliveWidget or TwoDimensionalViewport",
            keepAlive.DebugTypicalAncestorWidgetDescription);
    }

    [DebugOnlyFact(DisplayName = "KeepAlive render tree description")]
    public void KeepAliveRenderTreeDescription()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                addAutomaticKeepAlives: false,
                addRepaintBoundaries: false,
                addSemanticIndexes: false,
                itemExtent: 400.0,
                children: GenerateList(new Placeholder()))));
        // The important lines below are the ones marked with "<----"
        Assert.Equal(
            "ReusableRenderView#00000\n"
                + $" │ debug mode enabled - {PlatformOperatingSystem}\n"
                + " │ view size: Size(2400.0, 1800.0) (in physical pixels)\n"
                + " │ device pixel ratio: 3.0 (physical pixels per logical pixel)\n"
                + " │ configuration: BoxConstraints(w=800.0, h=600.0) at 3.0x (in logical pixels)\n"
                + " │\n"
                + " └─child: RenderRepaintBoundary#00000\n"
                + "   │ needs compositing\n"
                + "   │ parentData: <none>\n"
                + "   │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "   │ layer: OffsetLayer#00000\n"
                + "   │ size: Size(800.0, 600.0)\n"
                + "   │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + "   │ diagnosis: insufficient data to draw conclusion (less than five repaints)\n"
                + "   │\n"
                + "   └─child: RenderCustomPaint#00000\n"
                + "     │ needs compositing\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "     │ size: Size(800.0, 600.0)\n"
                + "     │ painter: null\n"
                + $"     │ foregroundPainter: _GlowingOverscrollIndicatorPainter(_GlowController(color: "
                + $"{new Color(0xffffffff)}, axis: vertical), _GlowController(color: {new Color(0xffffffff)}, axis: "
                + $"vertical))\n"
                + "     │\n"
                + "     └─child: RenderRepaintBoundary#00000\n"
                + "       │ needs compositing\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "       │ layer: OffsetLayer#00000\n"
                + "       │ size: Size(800.0, 600.0)\n"
                + "       │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + "       │ diagnosis: insufficient data to draw conclusion (less than five repaints)\n"
                + "       │\n"
                + "       └─child: RenderScrollSemantics#00000\n"
                + "         │ needs compositing\n"
                + "         │ parentData: <none> (can use size)\n"
                + "         │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "         │ semantics node: SemanticsNode#1\n"
                + "         │ semantic boundary\n"
                + "         │ size: Size(800.0, 600.0)\n"
                + "         │\n"
                + "         └─child: RenderPointerListener#00000\n"
                + "           │ needs compositing\n"
                + "           │ parentData: <none> (can use size)\n"
                + "           │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "           │ size: Size(800.0, 600.0)\n"
                + "           │ behavior: deferToChild\n"
                + "           │ listeners: signal\n"
                + "           │\n"
                + "           └─child: RenderSemanticsGestureHandler#00000\n"
                + "             │ needs compositing\n"
                + "             │ parentData: <none> (can use size)\n"
                + "             │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "             │ size: Size(800.0, 600.0)\n"
                + "             │ behavior: opaque\n"
                + "             │ gestures: vertical scroll\n"
                + "             │\n"
                + "             └─child: RenderPointerListener#00000\n"
                + "               │ needs compositing\n"
                + "               │ parentData: <none> (can use size)\n"
                + "               │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "               │ size: Size(800.0, 600.0)\n"
                + "               │ behavior: opaque\n"
                + "               │ listeners: down, panZoomStart\n"
                + "               │\n"
                + "               └─child: RenderSemanticsAnnotations#00000\n"
                + "                 │ needs compositing\n"
                + "                 │ parentData: <none> (can use size)\n"
                + "                 │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "                 │ size: Size(800.0, 600.0)\n"
                + "                 │\n"
                + "                 └─child: RenderIgnorePointer#00000\n"
                + "                   │ needs compositing\n"
                + "                   │ parentData: <none> (can use size)\n"
                + "                   │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "                   │ size: Size(800.0, 600.0)\n"
                + "                   │ ignoring: false\n"
                + "                   │ ignoringSemantics: null\n"
                + "                   │\n"
                + "                   └─child: RenderViewport#00000\n"
                + "                     │ needs compositing\n"
                + "                     │ parentData: <none> (can use size)\n"
                + "                     │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "                     │ layer: OffsetLayer#00000\n"
                + "                     │ size: Size(800.0, 600.0)\n"
                + "                     │ axisDirection: down\n"
                + "                     │ crossAxisDirection: right\n"
                + "                     │ offset: ScrollPositionWithSingleContext#00000(offset: 0.0, range: "
                + "0.0..39400.0, viewport: 600.0, ScrollableState, AlwaysScrollableScrollPhysics -> "
                + "ClampingScrollPhysics -> RangeMaintainingScrollPhysics, IdleScrollActivity#00000, "
                + "ScrollDirection.idle)\n"
                + "                     │ anchor: 0.0\n"
                + "                     │\n"
                + "                     └─center child: RenderSliverPadding#00000 relayoutBoundary=up1\n"
                + "                       │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)\n"
                + "                       │ constraints: SliverConstraints(AxisDirection.down, "
                + "GrowthDirection.forward, ScrollDirection.idle, scrollOffset: 0.0, precedingScrollExtent: 0.0, "
                + "remainingPaintExtent: 600.0, crossAxisExtent: 800.0, crossAxisDirection: AxisDirection.right, "
                + "viewportMainAxisExtent: 600.0, remainingCacheExtent: 850.0, cacheOrigin: 0.0)\n"
                + "                       │ geometry: SliverGeometry(scrollExtent: 40000.0, paintExtent: 600.0, "
                + "maxPaintExtent: 40000.0, hasVisualOverflow: true, cacheExtent: 850.0)\n"
                + "                       │ padding: EdgeInsets.zero\n"
                + "                       │ textDirection: ltr\n"
                + "                       │\n"
                + "                       └─child: RenderSliverFixedExtentList#00000 relayoutBoundary=up2\n"
                + "                         │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)\n"
                + "                         │ constraints: SliverConstraints(AxisDirection.down, "
                + "GrowthDirection.forward, ScrollDirection.idle, scrollOffset: 0.0, precedingScrollExtent: 0.0, "
                + "remainingPaintExtent: 600.0, crossAxisExtent: 800.0, crossAxisDirection: AxisDirection.right, "
                + "viewportMainAxisExtent: 600.0, remainingCacheExtent: 850.0, cacheOrigin: 0.0)\n"
                + "                         │ geometry: SliverGeometry(scrollExtent: 40000.0, paintExtent: 600.0, "
                + "maxPaintExtent: 40000.0, hasVisualOverflow: true, cacheExtent: 850.0)\n"
                + "                         │ currently live children: 0 to 2\n"
                + "                         │\n"
                + "                         ├─child with index 0: RenderLimitedBox#00000\n"
                + "                         │ │ parentData: index=0; layoutOffset=0.0\n"
                + "                         │ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │ │ size: Size(800.0, 400.0)\n"
                + "                         │ │ maxWidth: 400.0\n"
                + "                         │ │ maxHeight: 400.0\n"
                + "                         │ │\n"
                + "                         │ └─child: RenderCustomPaint#00000\n"
                + "                         │     parentData: <none> (can use size)\n"
                + "                         │     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │     size: Size(800.0, 400.0)\n"
                + "                         │     painter: PlaceholderPainter#00000()\n"
                + "                         │     preferredSize: Size(Infinity, Infinity)\n"
                + "                         │\n"
                + "                         ├─child with index 1: RenderLimitedBox#00000\n"
                + "                         │ │ parentData: index=1; layoutOffset=400.0\n"
                + "                         │ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │ │ size: Size(800.0, 400.0)\n"
                + "                         │ │ maxWidth: 400.0\n"
                + "                         │ │ maxHeight: 400.0\n"
                + "                         │ │\n"
                + "                         │ └─child: RenderCustomPaint#00000\n"
                + "                         │     parentData: <none> (can use size)\n"
                + "                         │     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │     size: Size(800.0, 400.0)\n"
                + "                         │     painter: PlaceholderPainter#00000()\n"
                + "                         │     preferredSize: Size(Infinity, Infinity)\n"
                + "                         │\n"
                + "                         └─child with index 2: RenderLimitedBox#00000 NEEDS-PAINT\n"
                + "                           │ parentData: index=2; layoutOffset=800.0\n"
                + "                           │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                           │ size: Size(800.0, 400.0)\n"
                + "                           │ maxWidth: 400.0\n"
                + "                           │ maxHeight: 400.0\n"
                + "                           │\n"
                + "                           └─child: RenderCustomPaint#00000 NEEDS-PAINT\n"
                + "                               parentData: <none> (can use size)\n"
                + "                               constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                               size: Size(800.0, 400.0)\n"
                + "                               painter: PlaceholderPainter#00000()\n"
                + "                               preferredSize: Size(Infinity, Infinity)\n",
            FrameworkDartTester.IgnoringHashCodes(tester.RenderView.ToStringDeep(
                minLevel: DiagnosticLevel.Info,
                wrapWidth: 600)));
        new GlobalObjectKey<LeafState>(0).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        tester.Pump();
        new GlobalObjectKey<LeafState>(3).CurrentState!.SetKeepAlive(true);
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -1000.0));
        tester.Pump();
        Assert.Equal(
            "ReusableRenderView#00000\n"
                + $" │ debug mode enabled - {PlatformOperatingSystem}\n"
                + " │ view size: Size(2400.0, 1800.0) (in physical pixels)\n"
                + " │ device pixel ratio: 3.0 (physical pixels per logical pixel)\n"
                + " │ configuration: BoxConstraints(w=800.0, h=600.0) at 3.0x (in logical pixels)\n"
                + " │\n"
                + " └─child: RenderRepaintBoundary#00000\n"
                + "   │ needs compositing\n"
                + "   │ parentData: <none>\n"
                + "   │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "   │ layer: OffsetLayer#00000\n"
                + "   │ size: Size(800.0, 600.0)\n"
                + "   │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + "   │ diagnosis: insufficient data to draw conclusion (less than five repaints)\n"
                + "   │\n"
                + "   └─child: RenderCustomPaint#00000\n"
                + "     │ needs compositing\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "     │ size: Size(800.0, 600.0)\n"
                + "     │ painter: null\n"
                + $"     │ foregroundPainter: _GlowingOverscrollIndicatorPainter(_GlowController(color: "
                + $"{new Color(0xffffffff)}, axis: vertical), _GlowController(color: {new Color(0xffffffff)}, axis: "
                + $"vertical))\n"
                + "     │\n"
                + "     └─child: RenderRepaintBoundary#00000\n"
                + "       │ needs compositing\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "       │ layer: OffsetLayer#00000\n"
                + "       │ size: Size(800.0, 600.0)\n"
                + "       │ metrics: 0.0% useful (1 bad vs 0 good)\n"
                + "       │ diagnosis: insufficient data to draw conclusion (less than five repaints)\n"
                + "       │\n"
                + "       └─child: RenderScrollSemantics#00000\n"
                + "         │ needs compositing\n"
                + "         │ parentData: <none> (can use size)\n"
                + "         │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "         │ semantics node: SemanticsNode#1\n"
                + "         │ semantic boundary\n"
                + "         │ size: Size(800.0, 600.0)\n"
                + "         │\n"
                + "         └─child: RenderPointerListener#00000\n"
                + "           │ needs compositing\n"
                + "           │ parentData: <none> (can use size)\n"
                + "           │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "           │ size: Size(800.0, 600.0)\n"
                + "           │ behavior: deferToChild\n"
                + "           │ listeners: signal\n"
                + "           │\n"
                + "           └─child: RenderSemanticsGestureHandler#00000\n"
                + "             │ needs compositing\n"
                + "             │ parentData: <none> (can use size)\n"
                + "             │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "             │ size: Size(800.0, 600.0)\n"
                + "             │ behavior: opaque\n"
                + "             │ gestures: vertical scroll\n"
                + "             │\n"
                + "             └─child: RenderPointerListener#00000\n"
                + "               │ needs compositing\n"
                + "               │ parentData: <none> (can use size)\n"
                + "               │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "               │ size: Size(800.0, 600.0)\n"
                + "               │ behavior: opaque\n"
                + "               │ listeners: down, panZoomStart\n"
                + "               │\n"
                + "               └─child: RenderSemanticsAnnotations#00000\n"
                + "                 │ needs compositing\n"
                + "                 │ parentData: <none> (can use size)\n"
                + "                 │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "                 │ size: Size(800.0, 600.0)\n"
                + "                 │\n"
                + "                 └─child: RenderIgnorePointer#00000\n"
                + "                   │ needs compositing\n"
                + "                   │ parentData: <none> (can use size)\n"
                + "                   │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "                   │ size: Size(800.0, 600.0)\n"
                + "                   │ ignoring: false\n"
                + "                   │ ignoringSemantics: null\n"
                + "                   │\n"
                + "                   └─child: RenderViewport#00000\n"
                + "                     │ needs compositing\n"
                + "                     │ parentData: <none> (can use size)\n"
                + "                     │ constraints: BoxConstraints(w=800.0, h=600.0)\n"
                + "                     │ layer: OffsetLayer#00000\n"
                + "                     │ size: Size(800.0, 600.0)\n"
                + "                     │ axisDirection: down\n"
                + "                     │ crossAxisDirection: right\n"
                + "                     │ offset: ScrollPositionWithSingleContext#00000(offset: 2000.0, range: "
                + "0.0..39400.0, viewport: 600.0, ScrollableState, AlwaysScrollableScrollPhysics -> "
                + "ClampingScrollPhysics -> RangeMaintainingScrollPhysics, IdleScrollActivity#00000, "
                + "ScrollDirection.idle)\n"
                + "                     │ anchor: 0.0\n"
                + "                     │\n"
                + "                     └─center child: RenderSliverPadding#00000 relayoutBoundary=up1\n"
                + "                       │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)\n"
                + "                       │ constraints: SliverConstraints(AxisDirection.down, "
                + "GrowthDirection.forward, ScrollDirection.idle, scrollOffset: 2000.0, precedingScrollExtent: 0.0, "
                + "remainingPaintExtent: 600.0, crossAxisExtent: 800.0, crossAxisDirection: AxisDirection.right, "
                + "viewportMainAxisExtent: 600.0, remainingCacheExtent: 1100.0, cacheOrigin: -250.0)\n"
                + "                       │ geometry: SliverGeometry(scrollExtent: 40000.0, paintExtent: 600.0, "
                + "maxPaintExtent: 40000.0, hasVisualOverflow: true, cacheExtent: 1100.0)\n"
                + "                       │ padding: EdgeInsets.zero\n"
                + "                       │ textDirection: ltr\n"
                + "                       │\n"
                + "                       └─child: RenderSliverFixedExtentList#00000 relayoutBoundary=up2\n"
                + "                         │ parentData: paintOffset=Offset(0.0, 0.0) (can use size)\n"
                + "                         │ constraints: SliverConstraints(AxisDirection.down, "
                + "GrowthDirection.forward, ScrollDirection.idle, scrollOffset: 2000.0, precedingScrollExtent: 0.0, "
                + "remainingPaintExtent: 600.0, crossAxisExtent: 800.0, crossAxisDirection: AxisDirection.right, "
                + "viewportMainAxisExtent: 600.0, remainingCacheExtent: 1100.0, cacheOrigin: -250.0)\n"
                + "                         │ geometry: SliverGeometry(scrollExtent: 40000.0, paintExtent: 600.0, "
                + "maxPaintExtent: 40000.0, hasVisualOverflow: true, cacheExtent: 1100.0)\n"
                + "                         │ currently live children: 4 to 7\n"
                + "                         │\n"
                + "                         ├─child with index 4: RenderLimitedBox#00000 NEEDS-PAINT\n"
                + "                         │ │ parentData: index=4; layoutOffset=1600.0\n"
                + "                         │ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │ │ size: Size(800.0, 400.0)\n"
                + "                         │ │ maxWidth: 400.0\n"
                + "                         │ │ maxHeight: 400.0\n"
                + "                         │ │\n"
                + "                         │ └─child: RenderCustomPaint#00000 NEEDS-PAINT\n"
                + "                         │     parentData: <none> (can use size)\n"
                + "                         │     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │     size: Size(800.0, 400.0)\n"
                + "                         │     painter: PlaceholderPainter#00000()\n"
                + "                         │     preferredSize: Size(Infinity, Infinity)\n"
                + "                         │\n"
                + "                         ├─child with index 5: RenderLimitedBox#00000\n"
                + "                         │ │ parentData: index=5; layoutOffset=2000.0\n"
                + "                         │ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │ │ size: Size(800.0, 400.0)\n"
                + "                         │ │ maxWidth: 400.0\n"
                + "                         │ │ maxHeight: 400.0\n"
                + "                         │ │\n"
                + "                         │ └─child: RenderCustomPaint#00000\n"
                + "                         │     parentData: <none> (can use size)\n"
                + "                         │     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │     size: Size(800.0, 400.0)\n"
                + "                         │     painter: PlaceholderPainter#00000()\n"
                + "                         │     preferredSize: Size(Infinity, Infinity)\n"
                + "                         │\n"
                + "                         ├─child with index 6: RenderLimitedBox#00000\n"
                + "                         │ │ parentData: index=6; layoutOffset=2400.0\n"
                + "                         │ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │ │ size: Size(800.0, 400.0)\n"
                + "                         │ │ maxWidth: 400.0\n"
                + "                         │ │ maxHeight: 400.0\n"
                + "                         │ │\n"
                + "                         │ └─child: RenderCustomPaint#00000\n"
                + "                         │     parentData: <none> (can use size)\n"
                + "                         │     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         │     size: Size(800.0, 400.0)\n"
                + "                         │     painter: PlaceholderPainter#00000()\n"
                + "                         │     preferredSize: Size(Infinity, Infinity)\n"
                + "                         │\n"
                + "                         ├─child with index 7: RenderLimitedBox#00000 NEEDS-PAINT\n"
                + "                         ╎ │ parentData: index=7; layoutOffset=2800.0\n"
                + "                         ╎ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         ╎ │ size: Size(800.0, 400.0)\n"
                + "                         ╎ │ maxWidth: 400.0\n"
                + "                         ╎ │ maxHeight: 400.0\n"
                + "                         ╎ │\n"
                + "                         ╎ └─child: RenderCustomPaint#00000 NEEDS-PAINT\n"
                + "                         ╎     parentData: <none> (can use size)\n"
                + "                         ╎     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         ╎     size: Size(800.0, 400.0)\n"
                + "                         ╎     painter: PlaceholderPainter#00000()\n"
                + "                         ╎     preferredSize: Size(Infinity, Infinity)\n"
                + "                         ╎\n"
                + "                         ╎╌child with index 0 (kept alive but not laid out): "
                + "RenderLimitedBox#00000\n"
                + "                         ╎ │ parentData: index=0; keepAlive; layoutOffset=0.0\n"
                + "                         ╎ │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         ╎ │ size: Size(800.0, 400.0)\n"
                + "                         ╎ │ maxWidth: 400.0\n"
                + "                         ╎ │ maxHeight: 400.0\n"
                + "                         ╎ │\n"
                + "                         ╎ └─child: RenderCustomPaint#00000\n"
                + "                         ╎     parentData: <none> (can use size)\n"
                + "                         ╎     constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                         ╎     size: Size(800.0, 400.0)\n"
                + "                         ╎     painter: PlaceholderPainter#00000()\n"
                + "                         ╎     preferredSize: Size(Infinity, Infinity)\n"
                + "                         ╎\n"
                + "                         └╌child with index 3 (kept alive but not laid out): "
                + "RenderLimitedBox#00000\n"
                + "                           │ parentData: index=3; keepAlive; layoutOffset=1200.0\n"
                + "                           │ constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                           │ size: Size(800.0, 400.0)\n"
                + "                           │ maxWidth: 400.0\n"
                + "                           │ maxHeight: 400.0\n"
                + "                           │\n"
                + "                           └─child: RenderCustomPaint#00000\n"
                + "                               parentData: <none> (can use size)\n"
                + "                               constraints: BoxConstraints(w=800.0, h=400.0)\n"
                + "                               size: Size(800.0, 400.0)\n"
                + "                               painter: PlaceholderPainter#00000()\n"
                + "                               preferredSize: Size(Infinity, Infinity)\n",
            FrameworkDartTester.IgnoringHashCodes(tester.RenderView.ToStringDeep(
                minLevel: DiagnosticLevel.Info,
                wrapWidth: 600)));
    }

    private sealed class Leaf : StatefulWidget
    {
        public Widget Child { get; }

        public Leaf(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new LeafState();
    }

    private sealed class LeafState : State<Leaf>
    {
        private bool _keepAlive = false;

        public void SetKeepAlive(bool value)
        {
            SetState(() => _keepAlive = value);
        }

        public override Widget Build(BuildContext context)
        {
            return new KeepAlive(keepAlive: _keepAlive, child: Widget.Child);
        }
    }

    private static List<Widget> GenerateList(Widget child)
    {
        return Enumerable.Range(0, 100).Select<int, Widget>(index => new Leaf(
            key: new GlobalObjectKey<LeafState>(index),
            child: child)).ToList();
    }
}
