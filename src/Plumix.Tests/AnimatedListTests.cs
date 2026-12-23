using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/animated_scroll_view.dart

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedListTests : IDisposable
{
    public AnimatedListTests()
    {
        SchedulerBinding.ResetForTests();
        KeyedProbeState.Reset();
    }

    public void Dispose()
    {
        KeyedProbeState.Reset();
        SchedulerBinding.ResetForTests();
    }

    [DebugOnlyFact]
    public void AnimatedLists_ExposeFlutterDefaultsAndValidateContracts()
    {
        AnimatedItemBuilder builder = (_, _, _) => new SizedBox();
        var list = new AnimatedList(builder);
        var sliver = new SliverAnimatedList(builder);

        Assert.Same(builder, list.ItemBuilder);
        Assert.Equal(0, list.InitialItemCount);
        Assert.Equal(Axis.Vertical, list.ScrollDirection);
        Assert.False(list.Reverse);
        Assert.Null(list.Controller);
        Assert.Null(list.Primary);
        Assert.Null(list.Physics);
        Assert.False(list.ShrinkWrap);
        Assert.Null(list.Padding);
        Assert.Equal(Clip.HardEdge, list.ClipBehavior);
        Assert.Null(list.ScrollCacheExtent);

        Assert.Same(builder, sliver.ItemBuilder);
        Assert.Null(sliver.FindChildIndexCallback);
        Assert.Equal(0, sliver.InitialItemCount);

        Assert.Throws<ArgumentNullException>(() => new AnimatedList(null!));
        Assert.Throws<AssertionError>(() => new AnimatedList(builder, initialItemCount: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ScrollCacheExtent.Pixels(-1));
        Assert.Equal(CacheExtentStyle.Viewport, ScrollCacheExtent.Viewport(1.5).Style);
        Assert.Throws<ArgumentNullException>(() => new SliverAnimatedList(null!));
        Assert.Throws<AssertionError>(() => new SliverAnimatedList(builder, initialItemCount: -1));
        Assert.Throws<ArgumentNullException>(() => AnimatedList.Separated(
            builder,
            separatorBuilder: null!,
            removedSeparatorBuilder: builder));
    }

    [DebugOnlyFact]
    public void AnimatedGrids_ExposeFlutterDefaultsAndValidateContracts()
    {
        AnimatedItemBuilder builder = (_, _, _) => new SizedBox();
        var gridDelegate = new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2);
        var grid = new AnimatedGrid(builder, gridDelegate);
        var sliver = new SliverAnimatedGrid(builder, gridDelegate);

        Assert.Same(builder, grid.ItemBuilder);
        Assert.Same(gridDelegate, grid.GridDelegate);
        Assert.Equal(0, grid.InitialItemCount);
        Assert.Equal(Axis.Vertical, grid.ScrollDirection);
        Assert.False(grid.Reverse);
        Assert.Null(grid.Controller);
        Assert.Null(grid.Primary);
        Assert.Null(grid.Physics);
        Assert.Null(grid.Padding);
        Assert.Equal(Clip.HardEdge, grid.ClipBehavior);
        Assert.Null(grid.ScrollCacheExtent);

        Assert.Same(builder, sliver.ItemBuilder);
        Assert.Same(gridDelegate, sliver.GridDelegate);
        Assert.Null(sliver.FindChildIndexCallback);
        Assert.Equal(0, sliver.InitialItemCount);

        Assert.Throws<ArgumentNullException>(() => new AnimatedGrid(null!, gridDelegate));
        Assert.Throws<ArgumentNullException>(() => new AnimatedGrid(builder, null!));
        Assert.Throws<AssertionError>(() =>
            new AnimatedGrid(builder, gridDelegate, initialItemCount: -1));
        Assert.Throws<ArgumentNullException>(() => new SliverAnimatedGrid(null!, gridDelegate));
        Assert.Throws<ArgumentNullException>(() => new SliverAnimatedGrid(builder, null!));
        Assert.Throws<AssertionError>(() =>
            new SliverAnimatedGrid(builder, gridDelegate, initialItemCount: -1));
    }

    [Fact]
    public void SliverAnimatedGrid_InsertAndRemoveUseFlutterLogicalIndicesAndGridLayout()
    {
        var key = new LabeledGlobalKey<SliverAnimatedGridState>("sliver-animated-grid");
        var itemBuilds = new List<(int Index, double Value, AnimationStatus Status)>();
        var removedBuilds = new List<(double Value, AnimationStatus Status)>();
        var gridDelegate = new SliverGridDelegateWithFixedCrossAxisCount(
            crossAxisCount: 2,
            mainAxisSpacing: 4,
            crossAxisSpacing: 6);
        Widget grid = new CustomScrollView(
            slivers:
            [
                new SliverAnimatedGrid(
                    itemBuilder: (_, index, animation) =>
                    {
                        itemBuilds.Add((index, animation.Value, animation.Status));
                        return new SizedBox();
                    },
                    gridDelegate: gridDelegate,
                    initialItemCount: 4,
                    key: key),
            ]);
        using WidgetRenderHarness harness = new(grid);
        harness.Pump(new Size(206, 220));

        Assert.Equal(4, key.CurrentState!.ItemsCount);
        Assert.Contains(itemBuilds, build =>
            build.Index == 0 && build.Value == 1.0 && build.Status == AnimationStatus.Completed);
        RenderSliverGrid renderGrid = Assert.Single(FindDescendants<RenderSliverGrid>(harness.RenderView));
        Assert.Same(gridDelegate, renderGrid.GridDelegate);

        itemBuilds.Clear();
        key.CurrentState.InsertItem(1);
        harness.Pump(new Size(206, 220));

        Assert.Equal(5, key.CurrentState.ItemsCount);
        Assert.Contains(itemBuilds, build =>
            build.Index == 1 && build.Value == 0.0 && build.Status == AnimationStatus.Forward);
        Assert.Contains(itemBuilds, build => build.Index == 2 && build.Value == 1.0);

        double insertStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(insertStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(insertStart + 0.35));
        harness.Pump(new Size(206, 220));

        key.CurrentState.RemoveItem(
            1,
            (_, animation) =>
            {
                removedBuilds.Add((animation.Value, animation.Status));
                return new SizedBox();
            });
        itemBuilds.Clear();
        harness.Pump(new Size(206, 220));

        Assert.Equal(5, key.CurrentState.ItemsCount);
        Assert.Contains(removedBuilds, build =>
            build.Value == 1.0 && build.Status == AnimationStatus.Reverse);
        Assert.Contains(itemBuilds, build => build.Index == 1);

        double removeStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.35));
        harness.Pump(new Size(206, 220));

        Assert.Equal(4, key.CurrentState.ItemsCount);
    }

    [Fact]
    public void AnimatedGrid_OfMaybeOfMediaPaddingClipAndCacheMatchSourceComposition()
    {
        var key = new LabeledGlobalKey<AnimatedGridState>("animated-grid");
        BuildContext? itemContext = null;
        Widget grid = new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(10, 20, 30, 40)),
            child: new AnimatedGrid(
                itemBuilder: (context, _, _) =>
                {
                    itemContext = context;
                    return new SizedBox();
                },
                gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
                initialItemCount: 1,
                clipBehavior: Clip.None,
                scrollCacheExtent: ScrollCacheExtent.Viewport(1.5),
                key: key));
        using WidgetRenderHarness harness = new(grid);
        harness.Pump(new Size(200, 160));

        Assert.NotNull(itemContext);
        Assert.Same(key.CurrentState, AnimatedGrid.Of(itemContext!));
        Assert.Same(key.CurrentState, AnimatedGrid.MaybeOf(itemContext));
        Assert.NotNull(SliverAnimatedGrid.MaybeOf(itemContext));

        RenderViewport viewport = Assert.Single(FindDescendants<RenderViewport>(harness.RenderView));
        Assert.Equal(Clip.None, viewport.ClipBehavior);
        Assert.Equal(CacheExtentStyle.Viewport, viewport.CacheExtentStyle);
        Assert.Equal(1.5, viewport.CacheExtent);
        RenderSliverPadding padding = Assert.Single(FindDescendants<RenderSliverPadding>(harness.RenderView));
        Assert.Equal(EdgeInsets.FromLTRB(0, 20, 0, 40), padding.Padding);
    }

    [Fact]
    public void SliverAnimatedGrid_BulkOperationsAndFindChildIndexMatchListStateMachine()
    {
        var ids = new List<int> { 0, 1, 2 };
        var key = new LabeledGlobalKey<SliverAnimatedGridState>("keyed-sliver-animated-grid");
        var removedValues = new List<double>();
        Widget grid = new CustomScrollView(
            slivers:
            [
                new SliverAnimatedGrid(
                    itemBuilder: (_, index, _) => new KeyedProbe(
                        ids[index],
                        new ValueKey<int>(ids[index])),
                    gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
                    findChildIndexCallback: childKey => childKey is ValueKey<int> valueKey
                        && ids.IndexOf(valueKey.Value) is int found and >= 0
                        ? found
                        : null,
                    initialItemCount: ids.Count,
                    key: key),
            ]);
        using WidgetRenderHarness harness = new(grid);
        harness.Pump(new Size(200, 180));
        Dictionary<int, Guid> initialStates = KeyedProbeState.StateIds.ToDictionary();

        ids.InsertRange(1, [8, 9]);
        key.CurrentState!.InsertAllItems(1, 2);
        harness.Pump(new Size(200, 180));

        Assert.Equal(5, key.CurrentState.ItemsCount);
        Assert.Equal(initialStates[0], KeyedProbeState.StateIds[0]);
        Assert.Equal(initialStates[1], KeyedProbeState.StateIds[1]);
        Assert.Equal(initialStates[2], KeyedProbeState.StateIds[2]);

        double insertStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(insertStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(insertStart + 0.35));
        harness.Pump(new Size(200, 180));

        ids.Clear();
        key.CurrentState.RemoveAllItems(
            (_, animation) =>
            {
                removedValues.Add(animation.Value);
                return new SizedBox();
            });
        harness.Pump(new Size(200, 180));

        Assert.Equal(5, removedValues.Count(value => value == 1.0));
        double removeStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.35));
        harness.Pump(new Size(200, 180));
        Assert.Equal(0, key.CurrentState.ItemsCount);
    }

    [Fact]
    public void SliverAnimatedList_InsertAndRemoveUseFlutterLogicalIndicesAndAnimations()
    {
        var key = new LabeledGlobalKey<SliverAnimatedListState>("sliver-animated-list");
        var itemBuilds = new List<(int Index, double Value, AnimationStatus Status)>();
        var removedBuilds = new List<(double Value, AnimationStatus Status)>();
        Animation<double>? insertedAnimation = null;
        Animation<double>? removedAnimation = null;
        Widget list = new CustomScrollView(
            slivers:
            [
                new SliverAnimatedList(
                    itemBuilder: (_, index, animation) =>
                    {
                        itemBuilds.Add((index, animation.Value, animation.Status));
                        insertedAnimation = animation.Value == 0.0 ? animation : insertedAnimation;
                        return new SizedBox(height: 30);
                    },
                    initialItemCount: 3,
                    key: key),
            ]);
        using WidgetRenderHarness harness = new(list);
        harness.Pump(new Size(200, 160));

        Assert.Equal(3, key.CurrentState!.ItemsCount);
        Assert.Contains(itemBuilds, build =>
            build.Index == 0 && build.Value == 1.0 && build.Status == AnimationStatus.Completed);
        Assert.Contains(itemBuilds, build =>
            build.Index == 2 && build.Value == 1.0 && build.Status == AnimationStatus.Completed);

        itemBuilds.Clear();
        key.CurrentState.InsertItem(1);
        harness.Pump(new Size(200, 160));

        Assert.Equal(4, key.CurrentState.ItemsCount);
        Assert.Contains(itemBuilds, build =>
            build.Index == 1 && build.Value == 0.0 && build.Status == AnimationStatus.Forward);
        Assert.Contains(itemBuilds, build => build.Index == 2 && build.Value == 1.0);

        double now = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.16));
        harness.Pump(new Size(200, 160));
        Assert.InRange(insertedAnimation!.Value, 0.01, 0.99);

        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.40));
        harness.Pump(new Size(200, 160));

        key.CurrentState.RemoveItem(
            1,
            (_, animation) =>
            {
                removedBuilds.Add((animation.Value, animation.Status));
                removedAnimation = animation;
                return new SizedBox(height: 30);
            });
        itemBuilds.Clear();
        harness.Pump(new Size(200, 160));

        Assert.Equal(4, key.CurrentState.ItemsCount);
        Assert.Contains(removedBuilds, build =>
            build.Value == 1.0 && build.Status == AnimationStatus.Reverse);
        Assert.Contains(itemBuilds, build => build.Index == 1);
        Assert.Contains(itemBuilds, build => build.Index == 2);

        double removeStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.16));
        harness.Pump(new Size(200, 160));
        Assert.InRange(removedAnimation!.Value, 0.01, 0.99);

        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.35));
        harness.Pump(new Size(200, 160));

        Assert.Equal(3, key.CurrentState.ItemsCount);
    }

    [Fact]
    public void AnimatedList_SeparatedCoordinatesItemsAndCorrespondingSeparators()
    {
        var key = new LabeledGlobalKey<AnimatedListState>("animated-separated-list");
        var builtItems = new List<int>();
        var builtSeparators = new List<int>();
        var removedSeparators = new List<int>();
        var removedItems = new List<double>();
        Widget list = AnimatedList.Separated(
            itemBuilder: (_, index, _) =>
            {
                builtItems.Add(index);
                return new SizedBox(height: 24);
            },
            separatorBuilder: (_, index, _) =>
            {
                builtSeparators.Add(index);
                return new SizedBox(height: 4);
            },
            removedSeparatorBuilder: (_, index, _) =>
            {
                removedSeparators.Add(index);
                return new SizedBox(height: 4);
            },
            initialItemCount: 3,
            key: key);
        using WidgetRenderHarness harness = new(new Directionality(
            Plumix.UI.TextDirection.Ltr,
            list));
        harness.Pump(new Size(200, 160));

        Assert.Equal([0, 1, 2], builtItems.Distinct().Order().ToArray());
        Assert.Equal([0, 1], builtSeparators.Distinct().Order().ToArray());

        key.CurrentState!.RemoveItem(
            2,
            (_, animation) =>
            {
                removedItems.Add(animation.Value);
                return new SizedBox(height: 24);
            });
        harness.Pump(new Size(200, 160));

        Assert.Contains(1, removedSeparators);
        Assert.Contains(1.0, removedItems);

        double now = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 0.35));
        harness.Pump(new Size(200, 160));

        builtItems.Clear();
        builtSeparators.Clear();
        key.CurrentState.InsertItem(2);
        harness.Pump(new Size(200, 160));

        Assert.Contains(2, builtItems);
        Assert.Contains(1, builtSeparators);
    }

    [Fact]
    public void AnimatedList_SeparatedRecognizesTheNewTailWhileAnEarlierRemovalIsStillAnimating()
    {
        // Children animating out from an earlier RemoveItem still count towards the sliver's item
        // count, so the tail check has to subtract them; otherwise removing the new last item picks
        // the trailing separator instead of the leading one.
        var key = new LabeledGlobalKey<AnimatedListState>("animated-separated-tail");
        var removedSeparators = new List<int>();
        Widget list = AnimatedList.Separated(
            itemBuilder: (_, _, _) => new SizedBox(height: 24),
            separatorBuilder: (_, _, _) => new SizedBox(height: 4),
            removedSeparatorBuilder: (_, index, _) =>
            {
                removedSeparators.Add(index);
                return new SizedBox(height: 4);
            },
            initialItemCount: 3,
            key: key);
        using WidgetRenderHarness harness = new(new Directionality(
            Plumix.UI.TextDirection.Ltr,
            list));
        harness.Pump(new Size(200, 200));

        // Remove the last item; its leading separator (index 1) goes with it.
        key.CurrentState!.RemoveItem(2, (_, _) => new SizedBox(height: 24));
        harness.Pump(new Size(200, 200));
        Assert.Equal([1], removedSeparators);

        // While that removal is still in flight, item 1 is the new tail, so its leading separator
        // (index 0) must be the one removed. (Separator 1 keeps rebuilding while it animates out,
        // so only the presence of 0 distinguishes the two branches.)
        removedSeparators.Clear();
        key.CurrentState.RemoveItem(1, (_, _) => new SizedBox(height: 24));
        harness.Pump(new Size(200, 200));
        Assert.Contains(0, removedSeparators);
    }

    [Fact]
    public void SliverAnimatedList_BulkOperationsAnimateEveryItemAndClearAfterReverseCompletes()
    {
        var key = new LabeledGlobalKey<SliverAnimatedListState>("bulk-sliver-animated-list");
        var removedValues = new List<double>();
        Widget list = new CustomScrollView(
            slivers:
            [
                new SliverAnimatedList(
                    itemBuilder: (_, _, _) => new SizedBox(height: 30),
                    initialItemCount: 1,
                    key: key),
            ]);
        using WidgetRenderHarness harness = new(list);
        harness.Pump(new Size(200, 160));

        key.CurrentState!.InsertAllItems(1, 2);
        harness.Pump(new Size(200, 160));
        Assert.Equal(3, key.CurrentState.ItemsCount);

        double insertStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(insertStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(insertStart + 0.35));
        harness.Pump(new Size(200, 160));

        key.CurrentState.RemoveAllItems(
            (_, animation) =>
            {
                removedValues.Add(animation.Value);
                return new SizedBox(height: 30);
            });
        harness.Pump(new Size(200, 160));

        Assert.Equal(3, key.CurrentState.ItemsCount);
        Assert.Equal(3, removedValues.Count(value => value == 1.0));

        double removeStart = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.01));
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(removeStart + 0.35));
        harness.Pump(new Size(200, 160));

        Assert.Equal(0, key.CurrentState.ItemsCount);
    }

    [Fact]
    public void AnimatedList_OfMaybeOfPaddingAndClipMatchSourceComposition()
    {
        var key = new LabeledGlobalKey<AnimatedListState>("animated-list");
        BuildContext? itemContext = null;
        Widget list = new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(10, 20, 30, 40)),
            child: new AnimatedList(
                itemBuilder: (context, _, _) =>
                {
                    itemContext = context;
                    return new SizedBox(height: 30);
                },
                initialItemCount: 1,
                clipBehavior: Clip.None,
                key: key));
        using WidgetRenderHarness harness = new(list);
        harness.Pump(new Size(200, 120));

        Assert.NotNull(itemContext);
        Assert.Same(key.CurrentState, AnimatedList.Of(itemContext!));
        Assert.Same(key.CurrentState, AnimatedList.MaybeOf(itemContext));
        Assert.NotNull(SliverAnimatedList.MaybeOf(itemContext));

        RenderViewport viewport = Assert.Single(FindDescendants<RenderViewport>(harness.RenderView));
        Assert.Equal(Clip.None, viewport.ClipBehavior);
        RenderSliverPadding padding = Assert.Single(FindDescendants<RenderSliverPadding>(harness.RenderView));
        Assert.Equal(EdgeInsets.FromLTRB(0, 20, 0, 40), padding.Padding);
    }

    [Fact]
    public void SliverAnimatedList_FindChildIndexPreservesKeyedStateAcrossInsertions()
    {
        var ids = new List<int> { 0, 1, 2 };
        var key = new LabeledGlobalKey<SliverAnimatedListState>("keyed-sliver-animated-list");
        Widget list = new CustomScrollView(
            slivers:
            [
                new SliverAnimatedList(
                    itemBuilder: (_, index, _) => new KeyedProbe(
                        ids[index],
                        new ValueKey<int>(ids[index])),
                    findChildIndexCallback: childKey => childKey is ValueKey<int> valueKey
                        && ids.IndexOf(valueKey.Value) is int found and >= 0
                        ? found
                        : null,
                    initialItemCount: ids.Count,
                    key: key),
            ]);
        using WidgetRenderHarness harness = new(list);
        harness.Pump(new Size(200, 160));
        Dictionary<int, Guid> initialStates = KeyedProbeState.StateIds.ToDictionary();

        ids.Insert(1, 9);
        key.CurrentState!.InsertItem(1);
        harness.Pump(new Size(200, 160));

        Assert.Equal(initialStates[0], KeyedProbeState.StateIds[0]);
        Assert.Equal(initialStates[1], KeyedProbeState.StateIds[1]);
        Assert.Equal(initialStates[2], KeyedProbeState.StateIds[2]);
        Assert.Contains(9, KeyedProbeState.StateIds.Keys);
    }

    private static List<T> FindDescendants<T>(RenderObject? root) where T : RenderObject
    {
        List<T> result = [];
        if (root is null)
        {
            return result;
        }

        if (root is T value)
        {
            result.Add(value);
        }

        root.VisitChildren(child => result.AddRange(FindDescendants<T>(child)));
        return result;
    }

    private sealed class KeyedProbe : StatefulWidget
    {
        public KeyedProbe(int id, Key key) : base(key)
        {
            Id = id;
        }

        public int Id { get; }

        public override State CreateState() => new KeyedProbeState();
    }

    private sealed class KeyedProbeState : State
    {
        public static readonly Dictionary<int, Guid> StateIds = [];

        private readonly Guid _stateId = Guid.NewGuid();

        private KeyedProbe CurrentWidget => (KeyedProbe)StateWidget;

        public static void Reset() => StateIds.Clear();

        public override Widget Build(BuildContext context)
        {
            StateIds[CurrentWidget.Id] = _stateId;
            return new SizedBox(height: 30);
        }

        public override void Dispose()
        {
            if (StateIds.TryGetValue(CurrentWidget.Id, out Guid id) && id == _stateId)
            {
                StateIds.Remove(CurrentWidget.Id);
            }

            base.Dispose();
        }
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly RootElement _root;
        private readonly PipelineOwner _pipeline;

        public WidgetRenderHarness(Widget widget)
        {
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);
            _root = new RootElement(RenderView, new ViewScope(RenderView.FlutterView, widget));
            _root.Attach(_owner);
            _root.Owner!.BuildScope(_root, () => _root.Mount(null, null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public void Dispose() => _root.UnmountRoot();

        private sealed class RootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _view;
            private Element? _child;

            public RootElement(RenderView view, Widget widget) : base(widget)
            {
                _view = view;
            }

            public override RenderObject? RenderObject => _child?.RenderObject;

            public override Element? RenderObjectAttachingChild => _child;

            protected override void OnMount()
            {
                base.OnMount();
                Rebuild();
            }

            protected override void PerformRebuild()
            {
                base.PerformRebuild();
                _child = UpdateChild(_child, new Directionality(Plumix.UI.TextDirection.Ltr, Widget), Slot);
            }

            public override void ForgetChild(Element child)
            {
                if (ReferenceEquals(_child, child))
                {
                    _child = null;
                }
            }

            public override void VisitChildren(Action<Element> visitor)
            {
                if (_child is not null)
                {
                    visitor(_child);
                }
            }

            public void InsertRenderObjectChild(RenderObject child, object? slot)
            {
                _view.Child = (RenderBox)child;
            }

            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
            {
            }

            public void RemoveRenderObjectChild(RenderObject child, object? slot)
            {
                if (ReferenceEquals(_view.Child, child))
                {
                    _view.Child = null;
                }
            }
        }
    }
}
