using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_cross_axis_group_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverCrossAxisGroupDartParityTests
{
    private const double VIEWPORT_HEIGHT = 600.0;

    private const double VIEWPORT_WIDTH = 300.0;

    private Color kYellowColor = new Color(0xFFFFFF00);

    [Fact(DisplayName = "SliverCrossAxisGroup is laid out properly")]
    public void SliverCrossAxisGroupIsLaidOutProperly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildSliverCrossAxisGroup(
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
        Finds.OneWidget(Find.Text("Group 0 Tile 1"));
        Finds.Nothing(Find.Text("Group 0 Tile 2"));

        Finds.OneWidget(Find.Text("Group 1 Tile 0"));
        Finds.OneWidget(Find.Text("Group 1 Tile 2"));
        Finds.Nothing(Find.Text("Group 1 Tile 3"));

        const double scrollOffset = 18.0 * 300.0;
        controller.JumpTo(scrollOffset);
        tester.PumpAndSettle();

        Assert.Equal(scrollOffset, controller.Offset);
        Finds.Nothing(Find.Text("Group 0 Tile 17"));
        Finds.OneWidget(Find.Text("Group 0 Tile 18"));
        Finds.OneWidget(Find.Text("Group 0 Tile 19"));
        Finds.Nothing(Find.Text("Group 1 Tile 19"));

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(VIEWPORT_WIDTH / 2.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(VIEWPORT_WIDTH / 2.0, second.Constraints.CrossAxisExtent);

        Assert.Equal(0.0, ((SliverPhysicalParentData)first.parentData!).PaintOffset.Dx);
        Assert.Equal(VIEWPORT_WIDTH / 2.0, ((SliverPhysicalParentData)second.parentData!).PaintOffset.Dx);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "SliverExpanded is laid out properly")]
    public void SliverExpandedIsLaidOutProperly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverCrossAxisExpanded(
                    flex: 3,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverCrossAxisExpanded(
                    flex: 2,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(3.0 * VIEWPORT_WIDTH / 5.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(2.0 * VIEWPORT_WIDTH / 5.0, second.Constraints.CrossAxisExtent);

        Assert.Equal(0.0, ((SliverPhysicalParentData)first.parentData!).PaintOffset.Dx);
        Assert.Equal(3.0 * VIEWPORT_WIDTH / 5.0, ((SliverPhysicalParentData)second.parentData!).PaintOffset.Dx);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "SliverConstrainedCrossAxis is laid out properly")]
    public void SliverConstrainedCrossAxisIsLaidOutProperly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 60.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverConstrainedCrossAxis(
                    maxExtent: 120.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(60.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(120.0, second.Constraints.CrossAxisExtent);

        // Check that their parent SliverConstrainedCrossAxis have the correct paintOffsets.
        List<RenderSliverConstrainedCrossAxis> renderSliversConstrained =
            tester.RenderObjectList<RenderSliverConstrainedCrossAxis>(
            Find.ByType<SliverConstrainedCrossAxis>()).ToList();
        RenderSliverConstrainedCrossAxis firstConstrained = renderSliversConstrained[0];
        RenderSliverConstrainedCrossAxis secondConstrained = renderSliversConstrained[1];

        Assert.Equal(0.0, ((SliverPhysicalParentData)firstConstrained.parentData!).PaintOffset.Dx);
        Assert.Equal(60.0, ((SliverPhysicalParentData)secondConstrained.parentData!).PaintOffset.Dx);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "Mix of slivers is laid out properly")]
    public void MixOfSliversIsLaidOutProperly()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 30.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverCrossAxisExpanded(
                    flex: 2,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 2 Tile {item}")),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];
        RenderSliverList third = renderSlivers[2];

        Assert.Equal(30.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(180.0, second.Constraints.CrossAxisExtent);
        Assert.Equal(90.0, third.Constraints.CrossAxisExtent);

        // Check that paint offset for sliver children are correct as well.
        RenderSliverCrossAxisGroup sliverCrossAxisRenderObject = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        RenderSliver child = sliverCrossAxisRenderObject.FirstChild!;
        Assert.Equal(0.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dx);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(30.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dx);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(210.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dx);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "Mix of slivers is laid out properly when horizontal")]
    public void MixOfSliversIsLaidOutProperlyWhenHorizontal()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            scrollDirection: Axis.Horizontal,
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 30.0,
                    sliver: BuildSliverList(
                        scrollDirection: Axis.Horizontal,
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverCrossAxisExpanded(
                    flex: 2,
                    sliver: BuildSliverList(
                        scrollDirection: Axis.Horizontal,
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
                BuildSliverList(
                    scrollDirection: Axis.Horizontal,
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 2 Tile {item}")),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];
        RenderSliverList third = renderSlivers[2];

        Assert.Equal(30.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(380.0, second.Constraints.CrossAxisExtent);
        Assert.Equal(190.0, third.Constraints.CrossAxisExtent);

        // Check that paint offset for sliver children are correct as well.
        RenderSliverCrossAxisGroup sliverCrossAxisRenderObject = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        RenderSliver child = sliverCrossAxisRenderObject.FirstChild!;
        Assert.Equal(0.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dy);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(30.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dy);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(410.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dy);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "Mix of slivers is laid out properly when reversed horizontal")]
    public void MixOfSliversIsLaidOutProperlyWhenReversedHorizontal()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            scrollDirection: Axis.Horizontal,
            reverse: true,
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 30.0,
                    sliver: BuildSliverList(
                        scrollDirection: Axis.Horizontal,
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverCrossAxisExpanded(
                    flex: 2,
                    sliver: BuildSliverList(
                        scrollDirection: Axis.Horizontal,
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
                BuildSliverList(
                    scrollDirection: Axis.Horizontal,
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 2 Tile {item}")),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];
        RenderSliverList third = renderSlivers[2];

        Assert.Equal(30.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(380.0, second.Constraints.CrossAxisExtent);
        Assert.Equal(190.0, third.Constraints.CrossAxisExtent);

        // Check that paint offset for sliver children are correct as well.
        RenderSliverCrossAxisGroup sliverCrossAxisRenderObject = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        RenderSliver child = sliverCrossAxisRenderObject.FirstChild!;
        Assert.Equal(0.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dy);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(30.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dy);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(410.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dy);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "Mix of slivers is laid out properly when reversed vertical")]
    public void MixOfSliversIsLaidOutProperlyWhenReversedVertical()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            reverse: true,
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 30.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverCrossAxisExpanded(
                    flex: 2,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 2 Tile {item}")),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];
        RenderSliverList third = renderSlivers[2];

        Assert.Equal(30.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(180.0, second.Constraints.CrossAxisExtent);
        Assert.Equal(90.0, third.Constraints.CrossAxisExtent);

        // Check that paint offset for sliver children are correct as well.
        RenderSliverCrossAxisGroup sliverCrossAxisRenderObject = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        RenderSliver child = sliverCrossAxisRenderObject.FirstChild!;
        Assert.Equal(0.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dx);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(30.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dx);
        child = sliverCrossAxisRenderObject.ChildAfter(child)!;
        Assert.Equal(210.0, ((SliverPhysicalParentData)child.parentData!).PaintOffset.Dx);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [Fact(DisplayName = "Assertion error when SliverExpanded is used outside of SliverCrossAxisGroup")]
    public void AssertionErrorWhenSliverExpandedIsUsedOutsideOfSliverCrossAxisGroup()
    {
        /* TODO experimentalLeakTesting: LeakTesting.settings.withIgnoredAll() */
    }

    [Fact(DisplayName = "Hit test works properly on various parts of SliverCrossAxisGroup")]
    public void HitTestWorksProperlyOnVariousPartsOfSliverCrossAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        string? clickedTile = null;

        int group = 0;
        int tile = 0;

        tester.PumpWidget(BuildSliverCrossAxisGroup(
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
        tester.Tap(Find.ByType<GestureDetector>());
        tester.PumpAndSettle();
        Assert.Equal("Group 0 Tile 0", clickedTile);

        clickedTile = null;
        group = 1;
        tile = 2;
        tester.PumpWidget(BuildSliverCrossAxisGroup(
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
        tester.Tap(Find.ByType<GestureDetector>());
        tester.PumpAndSettle();
        Assert.Equal("Group 1 Tile 2", clickedTile);
    }

    [Fact(DisplayName = "Constrained sliver takes up remaining space")]
    public void ConstrainedSliverTakesUpRemainingSpace()
    {
        using var tester = new FrameworkDartTester();
        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 200.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverConstrainedCrossAxis(
                    maxExtent: 200.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
            ]));
        tester.PumpAndSettle();

        List<RenderSliverList> renderSlivers =
            tester.RenderObjectList<RenderSliverList>(Find.ByType<SliverList>()).ToList();
        RenderSliverList first = renderSlivers[0];
        RenderSliverList second = renderSlivers[1];

        Assert.Equal(200.0, first.Constraints.CrossAxisExtent);
        Assert.Equal(100.0, second.Constraints.CrossAxisExtent);

        // Check that their parent SliverConstrainedCrossAxis have the correct paintOffsets.
        List<RenderSliverConstrainedCrossAxis> renderSliversConstrained =
            tester.RenderObjectList<RenderSliverConstrainedCrossAxis>(
            Find.ByType<SliverConstrainedCrossAxis>()).ToList();
        RenderSliverConstrainedCrossAxis firstConstrained = renderSliversConstrained[0];
        RenderSliverConstrainedCrossAxis secondConstrained = renderSliversConstrained[1];

        Assert.Equal(0.0, ((SliverPhysicalParentData)firstConstrained.parentData!).PaintOffset.Dx);
        Assert.Equal(200.0, ((SliverPhysicalParentData)secondConstrained.parentData!).PaintOffset.Dx);

        RenderSliverCrossAxisGroup renderGroup = tester.RenderObject<RenderSliverCrossAxisGroup>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(300 * 20, renderGroup.Geometry!.ScrollExtent);
    }

    [DebugOnlyFact(DisplayName = "Assertion error when constrained widget runs out of cross axis extent")]
    public void AssertionErrorWhenConstrainedWidgetRunsOutOfCrossAxisExtent()
    {
        using var tester = new FrameworkDartTester();
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = error => errors.Add(error);

        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 400.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverConstrainedCrossAxis(
                    maxExtent: 200.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
            ]));
        tester.PumpAndSettle();
        FlutterError.OnError = oldHandler;
        Assert.NotEmpty(errors);
        var error = (AssertionError)errors[0].Exception;
        Assert.Contains("SliverCrossAxisGroup ran out of extent before child could be laid out.", error.ToString());
    }

    [DebugOnlyFact(DisplayName = "Assertion error when expanded widget runs out of cross axis extent")]
    public void AssertionErrorWhenExpandedWidgetRunsOutOfCrossAxisExtent()
    {
        using var tester = new FrameworkDartTester();
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = error => errors.Add(error);

        var items = Enumerable.Range(0, 20).Select((int i) => i).ToList();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverConstrainedCrossAxis(
                    maxExtent: 200.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 300.0,
                        items: items,
                        label: item => new Text($"Group 0 Tile {item}"))),
                new SliverConstrainedCrossAxis(
                    maxExtent: 100.0,
                    sliver: BuildSliverList(
                        itemMainAxisExtent: 200.0,
                        items: items,
                        label: item => new Text($"Group 1 Tile {item}"))),
                BuildSliverList(
                    itemMainAxisExtent: 200.0,
                    items: items,
                    label: item => new Text($"Group 2 Tile {item}")),
            ]));
        tester.PumpAndSettle();
        FlutterError.OnError = oldHandler;
        Assert.NotEmpty(errors);
        var error = (AssertionError)errors[0].Exception;
        Assert.Contains("SliverCrossAxisGroup ran out of extent before child could be laid out.", error.ToString());
    }

    [Fact(DisplayName = "applyPaintTransform is implemented properly")]
    public void ApplyPaintTransformIsImplementedProperly()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            slivers:
            [
                new SliverToBoxAdapter(child: new Text("first box")),
                new SliverToBoxAdapter(child: new Text("second box")),
            ]));
        tester.PumpAndSettle();

        // localToGlobal calculates offset via applyPaintTransform
        RenderBox first = tester.RenderObject<RenderBox>(Find.Text("first box"));
        RenderBox second = tester.RenderObject<RenderBox>(Find.Text("second box"));
        Assert.Equal(Offset.Zero, first.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(VIEWPORT_WIDTH / 2.0, 0.0), second.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "SliverPinnedPersistentHeader is painted within bounds of SliverCrossAxisGroup")]
    public void SliverPinnedPersistentHeaderIsPaintedWithinBoundsOfSliverCrossAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(), pinned: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);
        controller.JumpTo(560.0);
        tester.PumpAndSettle();
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        // Paint extent after header's layout is 60.0, so we must offset by -20.0 to fit within the 40.0 remaining
        // extent.
        Assert.Equal(60.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-20.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName = "SliverFloatingPersistentHeader is painted within bounds of SliverCrossAxisGroup")]
    public void SliverFloatingPersistentHeaderIsPaintedWithinBoundsOfSliverCrossAxisGroup()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(), floating: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);
        controller.JumpTo(600.0);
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
        "SliverPinnedPersistentHeader is painted within bounds of SliverCrossAxisGroup with different "
        + "minExtent/maxExtent")]
    public void SliverPinnedPersistentHeaderIsPaintedWithinBoundsOfSliverCrossAxisGroupWithDiffe()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 40.0), pinned: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);
        controller.JumpTo(570.0);
        tester.PumpAndSettle();
        // Paint extent of the header is 40.0, so we must provide an offset of -10.0 to make it fit in the 30.0
        // remaining paint extent of the group.
        Assert.Equal(40.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-10.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
        // Pinned headers should not expand to the maximum extent unless the scroll offset is at the top of the sliver
        // group.
        controller.JumpTo(550.0);
        tester.PumpAndSettle();
        Assert.Equal(40.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverFloatingPersistentHeader is painted within bounds of SliverCrossAxisGroup with different "
        + "minExtent/maxExtent")]
    public void SliverFloatingPersistentHeaderIsPaintedWithinBoundsOfSliverCrossAxisGroupWithDif()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 40.0), floating: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(600.0);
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
        "SliverPinnedFloatingPersistentHeader is painted within bounds of SliverCrossAxisGroup with "
        + "different minExtent/maxExtent")]
    public void SliverPinnedFloatingPersistentHeaderIsPaintedWithinBoundsOfSliverCrossAxisGroupW()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 40.0), pinned: true, floating: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(600.0);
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
        "SliverPersistentHeader with floating: false, pinned: false is painted within bounds of SliverCrossAxisGroup")]
    public void SliverPersistentHeaderWithFloatingFalsePinnedFalseIsPaintedWithinBoundsOfSliverC()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 30.0)),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(600.0);
        tester.PumpAndSettle();
        controller.JumpTo(570.0);
        tester.PumpAndSettle();

        // At a scroll offset of 570, a normal scrolling header should be out of view.
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(0.0, renderHeader.Geometry!.PaintExtent);
    }

    [Fact(DisplayName =
        "SliverPersistentHeader with floating: true, pinned: false is painted within bounds of SliverCrossAxisGroup")]
    public void SliverPersistentHeaderWithFloatingTruePinnedFalseIsPaintedWithinBoundsOfSliverCr()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 30.0), floating: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(600.0);
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();

        // Floating header appears as user scrolls back.
        Assert.Equal(10.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);

        // After gesture release, the floating header remains at its current extent.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(10.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName =
        "SliverPersistentHeader with floating: true, pinned: true is painted within bounds of SliverCrossAxisGroup")]
    public void SliverPersistentHeaderWithFloatingTruePinnedTrueIsPaintedWithinBoundsOfSliverCro()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(minExtent: 30.0), floating: true, pinned: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(600.0);
        tester.PumpAndSettle();

        TestGesture gesture = tester.StartGesture(new Offset(150.0, 300.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump();

        Assert.Equal(30.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-20.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);

        // After gesture release, the floating header remains at its current extent.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(30.0, renderHeader.Geometry!.PaintExtent);
        Assert.Equal(-20.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName = "SliverFloatingPersistentHeader scroll direction is not affected by controller.jumpTo")]
    public void SliverFloatingPersistentHeaderScrollDirectionIsNotAffectedByControllerJumpTo()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new SliverToBoxAdapter(child: new SizedBox(height: 600.0)),
                new SliverPersistentHeader(@delegate: new TestDelegate(), floating: true),
            ],
            otherSlivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2400.0))]));
        tester.PumpAndSettle();
        var renderGroup = (RenderSliverCrossAxisGroup)tester.RenderObject<RenderObject>(
            Find.ByType<SliverCrossAxisGroup>());
        var renderHeader = (RenderSliverPersistentHeader)tester.RenderObject<RenderObject>(
            Find.ByType<SliverPersistentHeader>());
        Assert.Equal(600.0, renderGroup.Geometry!.ScrollExtent);

        controller.JumpTo(600.0);
        tester.PumpAndSettle();
        controller.JumpTo(570.0);
        tester.PumpAndSettle();

        // If renderHeader._lastStartedScrollDirection is not ScrollDirection.forward, then we shouldn't see the header
        // at all.
        Assert.Equal(0.0, ((SliverPhysicalParentData)renderHeader.parentData!).PaintOffset.Dy);
    }

    [Fact(DisplayName = "SliverCrossAxisGroup skips painting invisible children")]
    public void SliverCrossAxisGroupSkipsPaintingInvisibleChildren()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        int counter = 0;
        void IncrementCounter()
        {
            counter += 1;
        }

        tester.PumpWidget(BuildSliverCrossAxisGroup(
            controller: controller,
            slivers:
            [
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 1000.0, decoration: new BoxDecoration(Color: kYellowColor))),
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 400.0, decoration: new BoxDecoration(Color: kYellowColor))),
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 500.0, decoration: new BoxDecoration(Color: kYellowColor))),
                new MockSliverToBoxAdapter(
                    incrementCounter: IncrementCounter,
                    child: new Container(height: 300.0, decoration: new BoxDecoration(Color: kYellowColor))),
            ]));
        Assert.Equal(4, counter);

        // Reset paint counter.
        counter = 0;
        controller.JumpTo(400.0);
        tester.PumpAndSettle();

        Assert.Equal(400.0, controller.Offset);
        Assert.Equal(2, counter);
    }

    [Fact(DisplayName = "SliverCrossAxisGroup pointer event positions")]
    public void SliverCrossAxisGroupPointerEventPositions()
    {
        using var tester = new FrameworkDartTester();
        List<(TapDownDetails details, int index)> tapDownLog = [];

        Widget BuildItem(int index)
        {
            return new SliverToBoxAdapter(child: new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTapDown: details => tapDownLog.Add((details: details, index: index)),
                child: SizedBox.Square(dimension: 20.0)));
        }

        void CheckTapDown(Offset tapAt, int expectedIndex, Offset expectedLocalPosition)
        {
            tester.TapAt(tapAt);
            Assert.Equal(expectedIndex, tapDownLog[^1].index);
            Assert.Equal(expectedLocalPosition, tapDownLog[^1].details.LocalPosition);
            Assert.Equal(tapAt, tapDownLog[^1].details.GlobalPosition);
        }

        // Vertical axis.
        tester.PumpWidget(new KeyedSubtree(
            key: new ObjectKey(Axis.Vertical),
            child: BuildSliverCrossAxisGroup(
                viewportWidth: 40.0,
                viewportHeight: 20.0,
                slivers: [BuildItem(0), BuildItem(1)])));

        CheckTapDown(tapAt: new Offset(5.0, 15.0), expectedIndex: 0, expectedLocalPosition: new Offset(5.0, 15.0));
        CheckTapDown(tapAt: new Offset(15.0, 15.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 15.0));
        CheckTapDown(tapAt: new Offset(25.0, 15.0), expectedIndex: 1, expectedLocalPosition: new Offset(5.0, 15.0));
        CheckTapDown(tapAt: new Offset(35.0, 15.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 15.0));

        tapDownLog.Clear();

        // Horizontal axis.
        tester.PumpWidget(new KeyedSubtree(
            key: new ObjectKey(Axis.Horizontal),
            child: BuildSliverCrossAxisGroup(
                viewportWidth: 20.0,
                viewportHeight: 40.0,
                scrollDirection: Axis.Horizontal,
                slivers: [BuildItem(0), BuildItem(1)])));

        CheckTapDown(tapAt: new Offset(15.0, 5.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 5.0));
        CheckTapDown(tapAt: new Offset(15.0, 15.0), expectedIndex: 0, expectedLocalPosition: new Offset(15.0, 15.0));
        CheckTapDown(tapAt: new Offset(15.0, 25.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 5.0));
        CheckTapDown(tapAt: new Offset(15.0, 35.0), expectedIndex: 1, expectedLocalPosition: new Offset(15.0, 15.0));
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

    private static Widget BuildSliverCrossAxisGroup(
        List<Widget> slivers,
        ScrollController? controller = null,
        double viewportHeight = VIEWPORT_HEIGHT,
        double viewportWidth = VIEWPORT_WIDTH,
        Axis scrollDirection = Axis.Vertical,
        bool reverse = false,
        List<Widget>? otherSlivers = null)
    {
        otherSlivers ??= [];
        return new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                height: viewportHeight,
                width: viewportWidth,
                child: new CustomScrollView(
                    scrollDirection: scrollDirection,
                    reverse: reverse,
                    controller: controller,
                    slivers: [new SliverCrossAxisGroup(slivers: slivers), .. otherSlivers]))));
    }

    private sealed class TestDelegate : SliverPersistentHeaderDelegate
    {
        public override double MaxExtent { get; }

        public override double MinExtent { get; }

        public TestDelegate(double maxExtent = 60.0, double minExtent = 60.0)
        {
            MaxExtent = maxExtent;
            MinExtent = minExtent;
        }

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent)
        {
            return new Container(height: MaxExtent);
        }

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate /* cast: TestDelegate */ oldDelegate) => true;
    }
}
