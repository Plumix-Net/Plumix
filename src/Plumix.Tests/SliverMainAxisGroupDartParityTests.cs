using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_main_axis_group_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverMainAxisGroupDartParityTests
{
    private const double VIEWPORT_HEIGHT = 600.0;

    private const double VIEWPORT_WIDTH = 300.0;

    private static readonly Color DebugAmber = new Color(0xFFFFC107);

    [Fact(DisplayName = "SliverMainAxisGroup is laid out properly")]
    public void SliverMainAxisGroupIsLaidOutProperly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                BuildSliverList(
                    itemMainAxisExtent: 300.0,
                    items: items,
                    label: item => new Text($"Group 0 Tile {item}")),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 1 Tile {item}")),
            ]));
        tester.PumpAndSettle();

        Assert.Equal(0.0, controller.Offset);

        Finds.OneWidget(Find.Text("Group 0 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 300.0), tester.GetRect(Find.Text("Group 0 Tile 0")));
        Finds.OneWidget(Find.Text("Group 0 Tile 1"));
        Assert.Equal(Rect.FromLTRB(0.0, 300.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 1")));
        Finds.Nothing(Find.Text("Group 0 Tile 2"));
        Finds.Nothing(Find.Text("Group 1 Tile 0"));

        const double scrollOffset = 19.0 * 300.0;
        controller.JumpTo(scrollOffset);
        tester.PumpAndSettle();

        Assert.Equal(scrollOffset, controller.Offset);
        Finds.Nothing(Find.Text("Group 0 Tile 18"));
        Finds.OneWidget(Find.Text("Group 0 Tile 19"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 300.0), tester.GetRect(Find.Text("Group 0 Tile 19")));
        Finds.OneWidget(Find.Text("Group 1 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 300.0, 300.0, 500.0), tester.GetRect(Find.Text("Group 1 Tile 0")));

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(300.0, first.Geometry!.LayoutExtent);
        Assert.Equal(300.0, second.Geometry!.LayoutExtent);
        Assert.Equal(20.0 * 300.0, first.Geometry!.ScrollExtent);
        Assert.Equal(20.0 * 200.0, second.Geometry!.ScrollExtent);

        Assert.Equal(0.0, ((SliverPhysicalParentData)first.parentData!).PaintOffset.Dy);
        Assert.Equal(19.0 * 300.0, first.Constraints.ScrollOffset);
        Assert.Equal(1.0 * 300.0, ((SliverPhysicalParentData)second.parentData!).PaintOffset.Dy);

        RenderSliverMainAxisGroup renderGroup = tester.RenderObject<RenderSliverMainAxisGroup>(
            Find.ByType<SliverMainAxisGroup>());
        Assert.Equal(300 * 20 + 200 * 20, renderGroup.Geometry!.ScrollExtent);
        Assert.True(renderGroup.Geometry!.HasVisualOverflow);
    }

    [Fact(DisplayName = "SliverMainAxisGroup is laid out properly when reversed")]
    public void SliverMainAxisGroupIsLaidOutProperlyWhenReversed()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            reverse: true,
            slivers:
            [
                BuildSliverList(
                    itemMainAxisExtent: 300.0,
                    items: items,
                    label: item => new Text($"Group 0 Tile {item}")),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 1 Tile {item}")),
            ]));
        tester.PumpAndSettle();

        Assert.Equal(0.0, controller.Offset);

        Finds.OneWidget(Find.Text("Group 0 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 300.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 0")));
        Finds.OneWidget(Find.Text("Group 0 Tile 1"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 300.0), tester.GetRect(Find.Text("Group 0 Tile 1")));
        Finds.Nothing(Find.Text("Group 0 Tile 2"));
        Finds.Nothing(Find.Text("Group 1 Tile 0"));

        const double scrollOffset = 19.0 * 300.0;
        controller.JumpTo(scrollOffset);
        tester.PumpAndSettle();

        Assert.Equal(scrollOffset, controller.Offset);
        Finds.Nothing(Find.Text("Group 0 Tile 18"));
        Finds.OneWidget(Find.Text("Group 0 Tile 19"));
        Assert.Equal(Rect.FromLTRB(0.0, 300.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 19")));
        Finds.OneWidget(Find.Text("Group 1 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 100.0, 300.0, 300.0), tester.GetRect(Find.Text("Group 1 Tile 0")));

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(300.0, first.Geometry!.LayoutExtent);
        Assert.Equal(300.0, second.Geometry!.LayoutExtent);
        Assert.Equal(20.0 * 300.0, first.Geometry!.ScrollExtent);
        Assert.Equal(20.0 * 200.0, second.Geometry!.ScrollExtent);

        Assert.Equal(300.0, ((SliverPhysicalParentData)first.parentData!).PaintOffset.Dy);
        Assert.Equal(19.0 * 300.0, first.Constraints.ScrollOffset);
        Assert.Equal(0.0, ((SliverPhysicalParentData)second.parentData!).PaintOffset.Dy);

        RenderSliverMainAxisGroup renderGroup = tester.RenderObject<RenderSliverMainAxisGroup>(
            Find.ByType<SliverMainAxisGroup>());
        Assert.Equal(300 * 20 + 200 * 20, renderGroup.Geometry!.ScrollExtent);
        Assert.True(renderGroup.Geometry!.HasVisualOverflow);
    }

    [Fact(DisplayName = "SliverMainAxisGroup is laid out properly when horizontal")]
    public void SliverMainAxisGroupIsLaidOutProperlyWhenHorizontal()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            scrollDirection: Axis.Horizontal,
            slivers:
            [
                BuildSliverList(
                    itemMainAxisExtent: 300.0,
                    items: items,
                    label: item => new Text($"Group 0 Tile {item}"),
                    scrollDirection: Axis.Horizontal),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 1 Tile {item}"),
                    scrollDirection: Axis.Horizontal),
            ]));
        tester.PumpAndSettle();

        Assert.Equal(0.0, controller.Offset);

        Finds.OneWidget(Find.Text("Group 0 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 0")));
        Finds.Nothing(Find.Text("Group 0 Tile 1"));
        Finds.Nothing(Find.Text("Group 1 Tile 0"));

        const double scrollOffset = 19.0 * 300.0;
        controller.JumpTo(scrollOffset);
        tester.PumpAndSettle();

        Assert.Equal(scrollOffset, controller.Offset);
        Finds.Nothing(Find.Text("Group 0 Tile 18"));
        Finds.OneWidget(Find.Text("Group 0 Tile 19"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 19")));
        Finds.Nothing(Find.Text("Group 1 Tile 0"));

        const double scrollOffset2 = 20.0 * 300.0;
        controller.JumpTo(scrollOffset2);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Group 0 Tile 19"));
        Finds.OneWidget(Find.Text("Group 1 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 600.0), tester.GetRect(Find.Text("Group 1 Tile 0")));

        List<RenderSliverList> renderSlivers = tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>(
            skipOffstage: false)).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(0.0, first.Geometry!.LayoutExtent);
        Assert.Equal(300.0, second.Geometry!.LayoutExtent);
        Assert.Equal(20.0 * 300.0, first.Geometry!.ScrollExtent);
        Assert.Equal(20.0 * 200.0, second.Geometry!.ScrollExtent);

        Assert.Equal(0.0, ((SliverPhysicalParentData)first.parentData!).PaintOffset.Dy);
        Assert.Equal(20.0 * 300.0, first.Constraints.ScrollOffset);
        Assert.Equal(0.0, ((SliverPhysicalParentData)second.parentData!).PaintOffset.Dy);

        RenderSliverMainAxisGroup renderGroup = tester.RenderObject<RenderSliverMainAxisGroup>(
            Find.ByType<SliverMainAxisGroup>());
        Assert.Equal(300 * 20 + 200 * 20, renderGroup.Geometry!.ScrollExtent);
        Assert.True(renderGroup.Geometry!.HasVisualOverflow);
    }

    [Fact(DisplayName = "SliverMainAxisGroup is laid out properly when horizontal, reversed")]
    public void SliverMainAxisGroupIsLaidOutProperlyWhenHorizontalReversed()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            scrollDirection: Axis.Horizontal,
            reverse: true,
            slivers:
            [
                BuildSliverList(
                    itemMainAxisExtent: 300.0,
                    items: items,
                    label: item => new Text($"Group 0 Tile {item}"),
                    scrollDirection: Axis.Horizontal),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 1 Tile {item}"),
                    scrollDirection: Axis.Horizontal),
            ]));
        tester.PumpAndSettle();

        Assert.Equal(0.0, controller.Offset);

        Finds.OneWidget(Find.Text("Group 0 Tile 0"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 0")));
        Finds.Nothing(Find.Text("Group 0 Tile 1"));
        Finds.Nothing(Find.Text("Group 1 Tile 0"));

        const double scrollOffset = 19.0 * 300.0;
        controller.JumpTo(scrollOffset);
        tester.PumpAndSettle();

        Assert.Equal(scrollOffset, controller.Offset);
        Finds.Nothing(Find.Text("Group 0 Tile 18"));
        Finds.OneWidget(Find.Text("Group 0 Tile 19"));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 0 Tile 19")));
        Finds.Nothing(Find.Text("Group 1 Tile 0"));

        const double scrollOffset2 = 20.0 * 300.0;
        controller.JumpTo(scrollOffset2);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Group 0 Tile 19"));
        Finds.OneWidget(Find.Text("Group 1 Tile 0"));
        Assert.Equal(Rect.FromLTRB(100.0, 0.0, 300.0, 600.0), tester.GetRect(Find.Text("Group 1 Tile 0")));

        List<RenderSliverList> renderSlivers = tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>(
            skipOffstage: false)).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(0.0, first.Geometry!.LayoutExtent);
        Assert.Equal(300.0, second.Geometry!.LayoutExtent);
        Assert.Equal(20.0 * 300.0, first.Geometry!.ScrollExtent);
        Assert.Equal(20.0 * 200.0, second.Geometry!.ScrollExtent);

        Assert.Equal(0.0, ((SliverPhysicalParentData)first.parentData!).PaintOffset.Dy);
        Assert.Equal(20.0 * 300.0, first.Constraints.ScrollOffset);
        Assert.Equal(0.0, ((SliverPhysicalParentData)second.parentData!).PaintOffset.Dy);

        RenderSliverMainAxisGroup renderGroup = tester.RenderObject<RenderSliverMainAxisGroup>(
            Find.ByType<SliverMainAxisGroup>());
        Assert.Equal(300 * 20 + 200 * 20, renderGroup.Geometry!.ScrollExtent);
        Assert.True(renderGroup.Geometry!.HasVisualOverflow);
    }

    [Fact(DisplayName = "Hit test works properly on various parts of SliverMainAxisGroup")]
    public void HitTestWorksProperlyOnVariousPartsOfSliverMainAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        string? clickedTile = null;

        int group = 0;
        int tile = 0;

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                BuildSliverList(
                    itemMainAxisExtent: 300.0,
                    items: items,
                    label: item => tile == item && group == 0
                        ? new GestureDetector(
                            onTap: () => clickedTile = $"Group 0 Tile {item}",
                            child: new Text($"Group 0 Tile {item}"))
                        : new Text($"Group 0 Tile {item}")),
                BuildSliverList(
                    items: items,
                    label: item => tile == item && group == 1
                        ? new GestureDetector(
                            onTap: () => clickedTile = $"Group 1 Tile {item}",
                            child: new Text($"Group 1 Tile {item}"))
                        : new Text($"Group 1 Tile {item}")),
            ]));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Group 0 Tile 0"));
        tester.PumpAndSettle();
        Assert.Equal("Group 0 Tile 0", clickedTile);

        clickedTile = null;
        group = 1;
        tile = 2;
        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                BuildSliverList(
                    itemMainAxisExtent: 300.0,
                    items: items,
                    label: item => tile == item && group == 0
                        ? new GestureDetector(
                            onTap: () => clickedTile = $"Group 0 Tile {item}",
                            child: new Text($"Group 0 Tile {item}"))
                        : new Text($"Group 0 Tile {item}")),
                BuildSliverList(
                    items: items,
                    label: item => tile == item && group == 1
                        ? new GestureDetector(
                            onTap: () => clickedTile = $"Group 1 Tile {item}",
                            child: new Text($"Group 1 Tile {item}"))
                        : new Text($"Group 1 Tile {item}")),
            ]));
        controller.JumpTo(300.0 * 20.0);
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Group 1 Tile 2"));
        tester.PumpAndSettle();
        Assert.Equal("Group 1 Tile 2", clickedTile);
    }

    [Fact(DisplayName = "applyPaintTransform is implemented properly")]
    public void ApplyPaintTransformIsImplementedProperly()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverMainAxisGroup(
            slivers:
            [
                new SliverToBoxAdapter(child: new Text("first box")),
                new SliverToBoxAdapter(child: new Text("second box")),
            ]));
        tester.PumpAndSettle();

        // localToGlobal calculates offset via applyPaintTransform
        var first = (RenderBox)tester.RenderObject<RenderObject>(Find.Text("first box"));
        RenderBox second = tester.RenderObject<RenderBox>(Find.Text("second box"));
        Assert.Equal(Offset.Zero, first.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, first.Size.Height), second.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "visitChildrenForSemantics visits children in the correct order")]
    public void VisitChildrenForSemanticsVisitsChildrenInTheCorrectOrder()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 200.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 300.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 500.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
            ]));
        controller.JumpTo(RenderAbstractViewport.DefaultCacheExtent + 200.0);
        tester.PumpAndSettle();

        List<RenderSliver> visitedChildren = [];
        RenderSliverMainAxisGroup renderGroup = tester.RenderObject<RenderSliverMainAxisGroup>(
            Find.ByType<SliverMainAxisGroup>());
        void Visitor(RenderObject child)
        {
            visitedChildren.Add((RenderSliver)child);
        }

        renderGroup.VisitChildrenForSemantics(Visitor);
        Assert.Equal(3, visitedChildren.Count);
        Assert.Equal(300.0, visitedChildren[0].Geometry!.ScrollExtent);
        Assert.Equal(500.0, visitedChildren[1].Geometry!.ScrollExtent);
        Assert.Equal(400.0, visitedChildren[2].Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "SliverPinnedPersistentHeader is painted within bounds of SliverMainAxisGroup")]
    public void SliverPinnedPersistentHeaderIsPaintedWithinBoundsOfSliverMainAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new TestDelegate(), pinned: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        // Scroll extent is the total of the box sliver and the sliver persistent header.
        Assert.Equal(600.0 + 60.0, renderGroup.Geometry!.ScrollExtent);
        controller.JumpTo(620.0);
        tester.PumpAndSettle();
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        // Paint extent after header's layout is 60.0, so we must offset by -20.0 to fit within the 40.0 remaining
        // extent.
        Assert.Equal(60.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-20.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName = "SliverFloatingPersistentHeader is painted within bounds of SliverMainAxisGroup")]
    public void SliverFloatingPersistentHeaderIsPaintedWithinBoundsOfSliverMainAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new TestDelegate(), floating: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);
        controller.JumpTo(660.0);
        tester.PumpAndSettle();
        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 40.0));
        tester.Pump();
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        // Paint extent after header's layout is 40.0, so no need to correct the paintOffset.
        Assert.Equal(40.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverPinnedPersistentHeader is painted within bounds of SliverMainAxisGroup with different "
        + "minExtent/maxExtent")]
    public void SliverPinnedPersistentHeaderIsPaintedWithinBoundsOfSliverMainAxisGroupWithDiffer()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 40.0), pinned: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);
        controller.JumpTo(630.0);
        tester.PumpAndSettle();
        // Paint extent of the header is 40.0, so we must provide an offset of -10.0 to make it fit in the 30.0
        // remaining paint extent of the group.
        Assert.Equal(40.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-10.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
        controller.JumpTo(610.0);
        tester.PumpAndSettle();
        Assert.Equal(40.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverFloatingPersistentHeader is painted within bounds of SliverMainAxisGroup with different "
        + "minExtent/maxExtent")]
    public void SliverFloatingPersistentHeaderIsPaintedWithinBoundsOfSliverMainAxisGroupWithDiff()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 40.0), floating: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(660.0);
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 30.0));
        tester.Pump();
        // Paint extent after header's layout is 30.0, so no need to correct the paintOffset.
        Assert.Equal(30.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
        // Floating headers should expand to maximum extent as we continue scrolling.
        gesture.MoveBy(new Offset(0.0, 20.0));
        tester.Pump();
        Assert.Equal(50.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverPinnedFloatingPersistentHeader is painted within bounds of SliverMainAxisGroup with "
        + "different minExtent/maxExtent")]
    public void SliverPinnedFloatingPersistentHeaderIsPaintedWithinBoundsOfSliverMainAxisGroupWi()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 40.0), pinned: true, floating: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(660.0);
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 30.0));
        tester.Pump();
        // Paint extent after header's layout is 40.0, so we need to adjust by -10.0.
        Assert.Equal(40.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-10.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
        // Pinned floating headers should expand to maximum extent as we continue scrolling.
        gesture.MoveBy(new Offset(0.0, 20.0));
        tester.Pump();
        Assert.Equal(50.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverPersistentHeader with floating: false, pinned: false, snap: false is painted within bounds "
        + "of SliverMainAxisGroup")]
    public void SliverPersistentHeaderWithFloatingFalsePinnedFalseSnapFalseIsPaintedWithinBounds()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 30.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(660.0);
        tester.PumpAndSettle();
        controller.JumpTo(630.0);
        tester.PumpAndSettle();

        // At a scroll offset of 630, a normal scrolling header should be out of view.
        var renderHeader =
            (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(Find.ByType<SliverPersistentHeader>(
            skipOffstage: false));
        Assert.Equal(630.0, renderHeader.Constraints.ScrollOffset);
        Assert.Equal(0.0, renderHeader.Geometry!.LayoutExtent);
    }

    [Fact(DisplayName =
        "SliverPersistentHeader with floating: true, pinned: false, snap: true is painted within bounds of "
        + "SliverMainAxisGroup")]
    public void SliverPersistentHeaderWithFloatingTruePinnedFalseSnapTrueIsPaintedWithinBoundsOf()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SnapPersistentHeader(floating: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(660.0);
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();

        // The snap animation does not go through until the gesture is released.
        Assert.Equal(10.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);

        // Once it is released, the header's paint extent becomes the maximum and the group sets an offset of -50.0.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(60.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-50.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverPersistentHeader with floating: true, pinned: true, snap: true is painted within bounds of "
        + "SliverMainAxisGroup")]
    public void SliverPersistentHeaderWithFloatingTruePinnedTrueSnapTrueIsPaintedWithinBoundsOfS()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new SnapPersistentHeader(floating: true, pinned: true),
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(660.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(660.0);
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();

        Assert.Equal(30.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-20.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);

        // Once we lift the gesture up, the animation should finish.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(60.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-50.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName = "SliverMainAxisGroup skips painting invisible children")]
    public void SliverMainAxisGroupSkipsPaintingInvisibleChildren()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        int counter = 0;
        void IncrementCounter()
        {
            counter += 1;
        }

        tester.PumpWidget(BuildSliverMainAxisGroup(
            controller: controller,
            slivers:
            [
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 1000.0, decoration: new BoxDecoration(Color: DebugAmber))),
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 400.0, decoration: new BoxDecoration(Color: DebugAmber))),
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 500.0, decoration: new BoxDecoration(Color: DebugAmber))),
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 300.0, decoration: new BoxDecoration(Color: DebugAmber))),
            ]));

        // Can only see top sliver.
        Assert.Equal(1, counter);

        // Reset paint counter.
        counter = 0;
        controller.JumpTo(1000.0);
        tester.PumpAndSettle();

        // Can only see second and third slivers.
        Assert.Equal(1000.0, controller.Offset);
        Assert.Equal(2, counter);
    }

    [Fact(DisplayName = "SliverMainAxisGroup does not cause extra builds for lazy sliver children")]
    public void SliverMainAxisGroupDoesNotCauseExtraBuildsForLazySliverChildren()
    {
        using var tester = new FrameworkDartTester();
        // By setting the correct SliverGeometry in the first SliverMainAxisGroup,
        // the following SliverMainAxisGroups will not perform extra work.
        Dictionary<int, int> buildsPerGroup = new Dictionary<int, int>
        {
            [0] = 0,
            [1] = 0,
            [2] = 0,
        };
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                .. Enumerable.Range(0, 3).Select(groupIndex => new SliverMainAxisGroup(
                    slivers:
                    [
                        SliverList.Builder(
                            itemCount: 100,
                            itemBuilder: (context, index) =>
                            {
                                buildsPerGroup[groupIndex] = buildsPerGroup[groupIndex]! + 1;
                                return SizedBox.Square(dimension: 50.0);
                            }),
                    ])),
            ])));
        tester.PumpAndSettle();
        Assert.Equal(17, buildsPerGroup[0]);
        // First sliver filled the screen and cache extent
        Assert.Equal(1, buildsPerGroup[1]);
        // Second only lays out one child
        Assert.Equal(1, buildsPerGroup[2]);
        // Third only lays out one child
        var renderGroup = (RenderSliverMainAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverMainAxisGroup>().First);
        Assert.Equal(850.0, renderGroup.Geometry!.CacheExtent);
    }

    [Fact(DisplayName = "SliverMainAxisGroup has consistent cacheOrigin")]
    public void SliverMainAxisGroupHasConsistentCacheOrigin()
    {
        using var tester = new FrameworkDartTester();
        Widget item = SizedBox.Square(dimension: 50.0);

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new PinnedHeaderSliver(child: new SizedBox(height: 500.0)),
                        SliverList.Builder(itemCount: 100, itemBuilder: (context, index) => item),
                        new SliverToBoxAdapter(child: item),
                    ]),
            ])));

        tester.ScrollUntilVisible(Find.ByType<SliverToBoxAdapter>(), 500.0);
        tester.PumpAndSettle();

        var sliverList = (RenderSliver)Find.ByType<SliverList>().Evaluate().Single().FindRenderObject()!;

        Assert.Equal(-250.0, sliverList.Constraints.CacheOrigin);
        Assert.Equal(1100.0, sliverList.Constraints.RemainingCacheExtent);
    }

    [Fact(DisplayName = "SliverMainAxisGroup correctly handles ensureVisible")]
    public void SliverMainAxisGroupCorrectlyHandlesEnsureVisible()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildSliverMainAxisGroup(
            viewportHeight: 300.0,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 300.0)),
                new SliverToBoxAdapter(child: new SizedBox(key: key, height: 100.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 300.0)),
            ]));
        Scrollable.EnsureVisible(key.CurrentContext!);
        tester.PumpAndSettle();
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByKey(key)));
    }

    [Fact(DisplayName =
        "Nesting SliverMainAxisGroups does not break ShowCaretOnScreen for text fields inside nested "
        + "SliverMainAxisGroup")]
    public void NestingSliverMainAxisGroupsDoesNotBreakShowCaretOnScreenForTextFieldsInsideNeste()
    {
        using var tester = new FrameworkDartTester();
        // The number of groups and items per group needs to be high enough to reproduce the bug.
        const int sliverGroupsCount = 3;
        const int sliverGroupItemsCount = 60;
        // To make working with the scroll offset easier, each item is a fixed height.
        const double itemHeight = 72.0;

        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        Widget widget = new TestWidgetsApp(home: new CustomScrollView(
            controller: scrollController,
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        .. Enumerable.Range(1, sliverGroupsCount + 1 - 1).Select(i => new SliverMainAxisGroup(
                            slivers:
                            [
                                SliverList.Builder(
                                    itemCount: sliverGroupItemsCount,
                                    itemBuilder: (_, index) =>
                                    {
                                        string label = $"Field {i}.{index + 1}";

                                        return new Builder(builder: context => new GestureDetector(
                                            key: new ValueKey<string>(label),
                                            behavior: HitTestBehavior.Opaque,
                                            onTap: () => Scrollable.EnsureVisible(context),
                                            child: new SizedBox(
                                                height: itemHeight,
                                                child: new Padding(
                                                    insets: EdgeInsets.Symmetric(vertical: 8.0),
                                                    child: new Text(label)))));
                                    }),
                            ])),
                    ]),
            ]));

        tester.PumpWidget(widget);

        // Scroll down to the first field in the second group, so that it is at the top of the screen.
        const double offset = sliverGroupItemsCount * itemHeight;
        scrollController.JumpTo(offset);

        tester.PumpAndSettle();

        // Tap the field so that it gains focus and requests the scrollable to scroll it into view.
        // However, since the field is at the top of the screen, far away from the keyboard,
        // the scroll position should not change.
        tester.Tap(Find.ByKey(new ValueKey<string>("Field 2.1")));
        tester.PumpAndSettle();

        Assert.Equal(offset, scrollController.Offset);
    }

    [Fact(DisplayName = "SliverMainAxisGroup offstage child")]
    public void SliverMainAxisGroupOffstageChild()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverMainAxisGroup(
            viewportHeight: 300.0,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 300.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 100.0, child: new Text("1"))),
            ]));
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("1", skipOffstage: false));
    }

    [Fact(DisplayName = "The localToGlobal of SliverMainAxisGroup's children works in reverse.")]
    public void TheLocalToGlobalOfSliverMainAxisGroupsChildrenWorksInReverse()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverMainAxisGroup(
            viewportHeight: 400.0,
            reverse: true,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 70.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 20.0, child: new Text("1"))),
                new SliverToBoxAdapter(child: new SizedBox(height: 700.0)),
            ]));
        var renderBox = (RenderBox)tester.RenderObject<RenderObject>(Find.Text("1"));
        Assert.Equal(new Offset(0.0, 310.0), renderBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 310.0), tester.GetTopLeft(Find.Text("1")));
    }

    [Fact(DisplayName = "SliverMainAxisGroup multiple PinnedHeaderSliver children")]
    public void SliverMainAxisGroupMultiplePinnedHeaderSliverChildren()
    {
        using var tester = new FrameworkDartTester();
        Size screenSize = tester.View.PhysicalSize / tester.View.DevicePixelRatio;
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        void PumpWidget(Axis scrollDirection = Axis.Vertical, bool reverse = false)
        {
            Widget BuildExtentBox(double size, Widget? child = null)
            {
                return scrollDirection switch
                {
                    Axis.Vertical => new SizedBox(height: size, child: child),
                    Axis.Horizontal => new SizedBox(width: size, child: child),
                };
            }

            tester.PumpWidget(BuildSliverMainAxisGroup(
                controller: controller,
                viewportHeight: screenSize.Height,
                viewportWidth: screenSize.Width,
                scrollDirection: scrollDirection,
                reverse: reverse,
                slivers:
                [
                    new PinnedHeaderSliver(child: BuildExtentBox(30.0)),
                    new SliverToBoxAdapter(child: BuildExtentBox(30.0)),
                    new PinnedHeaderSliver(child: BuildExtentBox(20.0, child: new Text("1"))),
                    new SliverToBoxAdapter(child: BuildExtentBox(1000.0)),
                ]));
        }

        PumpWidget();
        controller.JumpTo(500.0);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 30.0), tester.GetTopLeft(Find.Text("1")));

        PumpWidget(scrollDirection: Axis.Horizontal);
        controller.JumpTo(500.0);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(30.0, 0.0), tester.GetTopLeft(Find.Text("1")));

        PumpWidget(reverse: true);
        controller.JumpTo(500.0);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, screenSize.Height - 50.0), tester.GetTopLeft(Find.Text("1")));

        PumpWidget(scrollDirection: Axis.Horizontal, reverse: true);
        controller.JumpTo(500.0);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(screenSize.Width - 50.0, 0.0), tester.GetTopLeft(Find.Text("1")));
    }

    [Fact(DisplayName = "SliverMainAxisGroup precision error")]
    public void SliverMainAxisGroupPrecisionError()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 201.0,
            child: new CustomScrollView(
                controller: controller,
                slivers:
                [
                    new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverToBoxAdapter(child: new SizedBox(height: 70.0)),
                            new PinnedHeaderSliver(child: new SizedBox(height: 70.0)),
                            new SliverToBoxAdapter(child: new SizedBox(height: 70.0)),
                            new PinnedHeaderSliver(child: new SizedBox(height: 70.0)),
                            new SliverToBoxAdapter(child: new SizedBox(height: 70.0)),
                            new PinnedHeaderSliver(child: new SizedBox(height: 70.0)),
                        ]),
                ])))));
        controller.JumpTo(60.22678428085297);
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "SliverMainAxisGroup reverse hitTest")]
    public void SliverMainAxisGroupReverseHitTest()
    {
        using var tester = new FrameworkDartTester();
        bool onTapCalled = false;
        tester.PumpWidget(BuildSliverMainAxisGroup(
            reverse: true,
            viewportHeight: 70.0,
            slivers:
            [
                new SliverToBoxAdapter(child: new GestureDetector(
                    behavior: HitTestBehavior.Opaque,
                    onTap: () => onTapCalled = true,
                    child: new SizedBox(height: 50.0))),
                new SliverToBoxAdapter(child: new SizedBox(height: 20.0)),
            ]));
        tester.TapAt(new Offset(0.0, 10.0));
        tester.PumpAndSettle();
        Assert.False(onTapCalled);
        tester.TapAt(new Offset(0.0, 69.0));
        tester.PumpAndSettle();
        Assert.True(onTapCalled);
    }

    [Fact(DisplayName = "SliverMainAxisGroup with center")]
    public void SliverMainAxisGroupWithCenter()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        var centerKey = new ValueKey<string>("center");
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            center: centerKey,
            controller: controller,
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(height: 50.0, child: new Text("-2"))),
                        new SliverToBoxAdapter(child: new SizedBox(height: 50.0, child: new Text("-1"))),
                    ]),
                new SliverMainAxisGroup(
                    key: centerKey,
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(height: 50.0, child: new Text("1"))),
                        new SliverToBoxAdapter(child: new SizedBox(height: 50.0, child: new Text("2"))),
                    ]),
            ])));
        controller.JumpTo(-51.0);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 1.0), tester.GetTopLeft(Find.Text("-1")));
        Assert.Equal(new Offset(0.0, 51.0), tester.GetTopLeft(Find.Text("1")));
        Assert.Equal(new Offset(0.0, 101.0), tester.GetTopLeft(Find.Text("2")));
        Assert.Equal(new Offset(0.0, -49.0), tester.GetTopLeft(Find.Text("-2")));
    }

    [Fact(DisplayName = "showOnScreen reveals the Sliver after a pinned child in SliverMainAxisGroup")]
    public void ShowOnScreenRevealsTheSliverAfterAPinnedChildInSliverMainAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverMainAxisGroup(
            viewportHeight: 100.0,
            controller: controller,
            slivers:
            [
                new PinnedHeaderSliver(child: new SizedBox(height: 50.0)),
                new SliverToBoxAdapter(child: new SizedBox(height: 50.0, child: new Text("1"))),
                new SliverToBoxAdapter(child: new SizedBox(height: 400.0)),
            ]));
        controller.JumpTo(200.0);
        tester.PumpAndSettle();
        RenderObject renderObject = tester.RenderObject<RenderObject>(Find.Text("1", skipOffstage: false));
        renderObject.ShowOnScreen();
        tester.PumpAndSettle();
        Assert.Equal(new Offset(0.0, 50.0), tester.GetTopLeft(Find.Text("1")));
    }

    [Fact(DisplayName = "In multiple SliverMainAxisGroups, children after a PinnedHeaderSliver do not overscroll.")]
    public void InMultipleSliverMainAxisGroupsChildrenAfterAPinnedHeaderSliverDoNotOverscroll()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        Key key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                height: 100.0,
                child: new CustomScrollView(
                    controller: controller,
                    slivers:
                    [
                        new SliverMainAxisGroup(
                            slivers:
                            [
                                new PinnedHeaderSliver(child: new SizedBox(height: 20.0)),
                                new SliverToBoxAdapter(child: new SizedBox(height: 20.0)),
                                new SliverToBoxAdapter(child: new SizedBox(height: 60.0, key: key)),
                            ]),
                        new SliverMainAxisGroup(
                            slivers:
                            [
                                new PinnedHeaderSliver(child: new SizedBox(height: 20.0)),
                                new SliverToBoxAdapter(child: new SizedBox(height: 20.0)),
                                new SliverToBoxAdapter(child: new SizedBox(height: 60.0)),
                            ]),
                    ])))));
        controller.JumpTo(70.0);
        tester.PumpAndSettle();
        Offset offset = tester.GetBottomRight(Find.ByKey(key));
        controller.JumpTo(80.0);
        tester.PumpAndSettle();
        Assert.Equal(offset - new Offset(0.0, 10.0), tester.GetBottomRight(Find.ByKey(key)));
        controller.JumpTo(90.0);
        tester.PumpAndSettle();
        Assert.Equal(offset - new Offset(0.0, 20.0), tester.GetBottomRight(Find.ByKey(key)));
    }

    [Fact(DisplayName = "SliverMainAxisGroup pointer event positions")]
    public void SliverMainAxisGroupPointerEventPositions()
    {
        using var tester = new FrameworkDartTester();
        List<(TapDownDetails details, int index)> tapDownLog = [];

        Widget BuildItem(int index)
        {
            return new SliverToBoxAdapter(child: new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTapDown: details => tapDownLog.Add((details: details, index: index)),
                child: new SizedBox(height: 20.0)));
        }

        void CheckTapDown(Offset tapAt, int expectedIndex, Offset expectedLocalPosition)
        {
            tester.TapAt(tapAt);
            Assert.Equal(expectedIndex, tapDownLog[^1].index);
            Assert.Equal(expectedLocalPosition, tapDownLog[^1].details.LocalPosition);
            Assert.Equal(tapAt, tapDownLog[^1].details.GlobalPosition);
        }

        // Forward direction.
        var controller1 = new ScrollController();
        tester.AddTearDown(controller1.Dispose);
        tester.PumpWidget(new KeyedSubtree(
            key: new ObjectKey("froward"),
            child: BuildSliverMainAxisGroup(
                viewportHeight: 30.0,
                viewportWidth: 30.0,
                controller: controller1,
                slivers: [BuildItem(0), BuildItem(1)])));

        CheckTapDown(tapAt: new Offset(15.0, 5.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 5.0));
        CheckTapDown(tapAt: new Offset(15.0, 15.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 15.0));
        CheckTapDown(tapAt: new Offset(15.0, 25.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 5.0));

        // Scroll to the end to fully reveal the second item.
        controller1.JumpTo(10.0);
        tester.Pump();

        CheckTapDown(tapAt: new Offset(15.0, 5.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 15.0));
        CheckTapDown(tapAt: new Offset(15.0, 15.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 5.0));
        CheckTapDown(tapAt: new Offset(15.0, 25.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 15.0));

        tapDownLog.Clear();

        // Reverse direction.
        var controller2 = new ScrollController();
        tester.AddTearDown(controller2.Dispose);
        tester.PumpWidget(new KeyedSubtree(
            key: new ObjectKey("reverse"),
            child: BuildSliverMainAxisGroup(
                reverse: true,
                viewportHeight: 30.0,
                viewportWidth: 30.0,
                controller: controller2,
                slivers: [BuildItem(0), BuildItem(1)])));

        CheckTapDown(tapAt: new Offset(15.0, 5.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 15.0));
        CheckTapDown(tapAt: new Offset(15.0, 15.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 5.0));
        CheckTapDown(tapAt: new Offset(15.0, 25.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 15.0));

        // Scroll to the end to fully reveal the second item.
        controller2.JumpTo(10.0);
        tester.Pump();

        CheckTapDown(tapAt: new Offset(15.0, 5.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 5.0));
        CheckTapDown(tapAt: new Offset(15.0, 15.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 15.0));
        CheckTapDown(tapAt: new Offset(15.0, 25.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 5.0));
    }

    [Fact(DisplayName = "With SliverList can handle inaccurate scroll offset due to changes in children list")]
    public void WithSliverListCanHandleInaccurateScrollOffsetDueToChangesInChildrenList()
    {
        using var tester = new FrameworkDartTester();
        bool skip = true;
        Widget BuildItem(BuildContext context, int index)
        {
            return !skip || index % 2 == 0
                ? new Padding(
                    insets: EdgeInsets.All(4.0),
                    child: new TestListTile(title: new Text($"item{index}", style: new TextStyle(FontSize: 80.0))))
                : new Container();
        }

        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers: [new SliverList(@delegate: new SliverChildBuilderDelegate(BuildItem, childCount: 30))]),
            ])));
        // Only even items 0~12 are on the screen.
        for (int index = 0; index <= 12; index++)
        {
            Finds.NWidgets(Find.Text($"item{index}"), index % 2 == 0 ? 1 : 0);
        }
        Finds.OneWidget(Find.Text("item12"));
        Finds.Nothing(Find.Text("item14"));

        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, -750.0));
        tester.Pump();
        // Only even items 16~28 are on the screen.
        Finds.Nothing(Find.Text("item15"));
        Finds.OneWidget(Find.Text("item16"));
        Finds.OneWidget(Find.Text("item28"));

        skip = false;
        tester.PumpWidget(new TestWidgetsApp(home: new CustomScrollView(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers: [new SliverList(@delegate: new SliverChildBuilderDelegate(BuildItem, childCount: 30))]),
            ])));

        // Only items 12~19 are on the screen.
        Finds.Nothing(Find.Text("item11"));
        Finds.OneWidget(Find.Text("item12"));
        Finds.OneWidget(Find.Text("item19"));
        Finds.Nothing(Find.Text("item20"));

        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();

        // Only items 10~16 are on the screen.
        Finds.Nothing(Find.Text("item9"));
        Finds.OneWidget(Find.Text("item10"));
        Finds.OneWidget(Find.Text("item16"));
        Finds.Nothing(Find.Text("item17"));

        // The inaccurate scroll offset should reach zero at this point
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();

        // Only items 7~13 are on the screen.
        Finds.Nothing(Find.Text("item6"));
        Finds.OneWidget(Find.Text("item7"));
        Finds.OneWidget(Find.Text("item13"));
        Finds.Nothing(Find.Text("item14"));

        // It will be corrected as we scroll, so we have to drag multiple times.
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();
        tester.Drag(Find.ByType<CustomScrollView>(), new Offset(0.0, 250.0));
        tester.Pump();

        // Only items 0~6 are on the screen.
        Finds.OneWidget(Find.Text("item0"));
        Finds.OneWidget(Find.Text("item6"));
        Finds.Nothing(Find.Text("item7"));
    }

    [Fact(DisplayName = "SliverMainAxisGroup ensure semantics")]
    public void SliverMainAxisGroupEnsureSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(BuildSliverMainAxisGroup(
            slivers:
            [
                new SliverEnsureSemantics(sliver: new SliverToBoxAdapter(child: new Text("a"))),
                new SliverList(@delegate: new SliverChildBuilderDelegate(
                    (context, index) => new Padding(
                        insets: EdgeInsets.All(8.0),
                        child: new Text($"Lorem Ipsum {index}")),
                    childCount: 50,
                    semanticIndexOffset: 1)),
                new SliverEnsureSemantics(sliver: new SliverToBoxAdapter(child: new Text("b"))),
            ]));

        // Even though 'b' is outside of the Viewport and cacheExtent, since it is
        // wrapped with a `SliverEnsureSemantics` it will still be included in the
        // semantics tree.
        Assert.Equal(1, semantics.NodesWith(label: "b").Count);
        Finds.Nothing(Find.Text("b"));
        Finds.NWidgets(Find.ByType<SliverEnsureSemantics>(skipOffstage: false), 2);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverMainAxisGroup includes items in cacheExtent in semantics")]
    public void SliverMainAxisGroupIncludesItemsInCacheExtentInSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(BuildSliverMainAxisGroup(
            viewportHeight: 300.0,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 300.0, child: new Text("a"))),
                new SliverToBoxAdapter(child: new SizedBox(height: 100.0, child: new Text("b"))),
            ]));

        // 'b' is not visible, but it should be in the cache extent.
        Finds.Nothing(Find.Text("b"));
        // So it should be in the semantics tree.
        Assert.Equal(1, semantics.NodesWith(label: "b").Count);
        semantics.Dispose();
    }

    [Fact(DisplayName = "nested SliverMainAxisGroup with multiple PinnedHeaderSlivers positions correctly on scroll")]
    public void NestedSliverMainAxisGroupWithMultiplePinnedHeaderSliversPositionsCorrectlyOnScro()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        List<Key> keys =
        [
            new LabeledGlobalKey<State>(null),
            new LabeledGlobalKey<State>(null),
            new LabeledGlobalKey<State>(null),
            new LabeledGlobalKey<State>(null),
        ];

        void PumpWidget(bool reverse = false)
        {
            tester.PumpWidget(BuildSliverMainAxisGroup(
                controller: controller,
                reverse: reverse,
                viewportHeight: 300.0,
                precedingSlivers: [new PinnedHeaderSliver(child: new SizedBox(height: 30.0, key: keys[0]))],
                otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 300.0))],
                slivers:
                [
                    new PinnedHeaderSliver(child: new SizedBox(height: 30.0, key: keys[1])),
                    new SliverMainAxisGroup(
                        slivers:
                        [
                            new PinnedHeaderSliver(child: new SizedBox(height: 30.0, key: keys[2])),
                            new SliverToBoxAdapter(child: new SizedBox(height: 30.0)),
                            new PinnedHeaderSliver(child: new SizedBox(height: 30.0, key: keys[3])),
                            new SliverToBoxAdapter(child: new SizedBox(height: 30.0)),
                        ]),
                    new SliverToBoxAdapter(child: new SizedBox(height: 30.0)),
                ]));
        }

        void VerifyPositions(Dictionary<double, List<double>> offsetToPositions)
        {
            foreach (KeyValuePair<double, List<double>> entry in offsetToPositions)
            {
                controller.JumpTo(entry.Key);
                tester.PumpAndSettle();
                for (int i = 0; i < keys.Count; i++)
                {
                    Assert.Equal(entry.Value[i], tester.GetTopLeft(Find.ByKey(keys[i])).Dy);
                }
            }
        }

        // Forward direction
        PumpWidget();
        VerifyPositions(new Dictionary<double, List<double>>
        {
            [10.0] = [0.0, 30.0, 60.0, 110.0],
            [40.0] = [0.0, 30.0, 60.0, 90.0],
            [70.0] = [0.0, 30.0, 50.0, 80.0],
            [100.0] = [0.0, 30.0, 20.0, 50.0],
        });

        // Reverse direction
        PumpWidget(reverse: true);
        VerifyPositions(new Dictionary<double, List<double>>
        {
            [10.0] = [270.0, 240.0, 210.0, 160.0],
            [40.0] = [270.0, 240.0, 210.0, 180.0],
            [70.0] = [270.0, 240.0, 220.0, 190.0],
            [100.0] = [270.0, 240.0, 250.0, 220.0],
        });
    }

    private static Widget BuildSliverList(
        Func<int, Widget> label,
        double itemMainAxisExtent = 100.0,
        List<int>? items = null,
        Axis scrollDirection = Axis.Vertical)
    {
        items ??= [];
        return new SliverList(@delegate: new SliverChildBuilderDelegate(
            (context, i) => scrollDirection == Axis.Vertical
                ? new SizedBox(key: new ValueKey<int>(items[i]), height: itemMainAxisExtent, child: label(items[i]))
                : new SizedBox(key: new ValueKey<int>(items[i]), width: itemMainAxisExtent, child: label(items[i])),
            findChildIndexCallback: key =>
            {
                var valueKey = (ValueKey<int>)key;
                int index = items.IndexOf(valueKey.Value);
                return index == -1 ? null : index;
            },
            childCount: items.Count));
    }

    private static Widget BuildSliverMainAxisGroup(
        List<Widget> slivers,
        ScrollController? controller = null,
        double viewportHeight = VIEWPORT_HEIGHT,
        double viewportWidth = VIEWPORT_WIDTH,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        List<Widget>? otherSlivers = null,
        List<Widget>? precedingSlivers = null)
    {
        otherSlivers ??= [];
        precedingSlivers ??= [];
        return new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                height: viewportHeight,
                width: viewportWidth,
                child: new CustomScrollView(
                    scrollDirection: scrollDirection,
                    reverse: reverse,
                    controller: controller,
                    slivers: [.. precedingSlivers, new SliverMainAxisGroup(slivers: slivers), .. otherSlivers]))));
    }

    private sealed class TestDelegate : SliverPersistentHeaderDelegate
    {
        public override double MaxExtent { get; }

        public override double MinExtent { get; }

        public bool Snap { get; }

        public ITickerProvider? TickerProvider { get; }

        public TestDelegate(
            double maxExtent = 60.0,
            double minExtent = 60.0,
            bool snap = false,
            ITickerProvider? tickerProvider = null)
        {
            MaxExtent = maxExtent;
            MinExtent = minExtent;
            Snap = snap;
            TickerProvider = tickerProvider;
        }

        public override ITickerProvider? Vsync => TickerProvider;

        public override FloatingHeaderSnapConfiguration? SnapConfiguration => Snap
            ? new FloatingHeaderSnapConfiguration()
            : null;

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return new Container(height: MaxExtent);
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate /* cast: TestDelegate */ oldDelegate) => true;
    }

    private sealed class SnapPersistentHeader : StatefulWidget
    {
        public bool Floating { get; }

        public bool Pinned { get; }

        public SnapPersistentHeader(bool floating = false, bool pinned = false)
        {
            Floating = floating;
            Pinned = pinned;
        }

        public override State CreateState() => new SnapPersistentHeaderState();
    }

    private sealed class SnapPersistentHeaderState : State<SnapPersistentHeader>
    {
        public override Widget Build(BuildContext context)
        {
            return new SliverPersistentHeader(
                floating: Widget.Floating,
                pinned: Widget.Pinned,
                @delegate: new TestDelegate(minExtent: 30.0, snap: true, tickerProvider: this));
        }
    }
}
