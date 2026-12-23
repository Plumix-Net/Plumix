using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source (reference): flutter/packages/flutter/lib/src/rendering/sliver.dart; flutter/packages/flutter/lib/src/rendering/viewport.dart; flutter/packages/flutter/lib/src/widgets/scrollable.dart (parity regression tests)

namespace Plumix.Tests;

public sealed class ScrollInfrastructureTests
{
    /// <remarks>
    /// Dart parity: <c>notification_test.dart</c>'s "Notification basics - listener null return value".
    /// </remarks>
    [Fact]
    public void ScrollMetricsNotification_CarriesItsMetricsThroughAsScrollUpdate()
    {
        var owner = TestBuildOwner.Create();
        ScrollMetricsNotification? notification = null;

        var root = new TestRootElement(
            new MetricsNotificationProbe(context => notification = new ScrollMetricsNotification(
                new FixedScrollMetrics(
                    minScrollExtent: 1.0,
                    maxScrollExtent: 2.0,
                    pixels: 3.0,
                    viewportDimension: 4.0,
                    axisDirection: AxisDirection.Down,
                    devicePixelRatio: 5.0),
                context)));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.Equal(3.0, notification!.Metrics.Pixels);
        ScrollUpdateNotification update = notification.AsScrollUpdate();
        Assert.Equal(3.0, update.Metrics.Pixels);
        Assert.Equal(5.0, update.Metrics.DevicePixelRatio);
        Assert.Equal(AxisDirection.Down, update.Metrics.AxisDirection);
    }

    [Fact]
    public void NotificationListener_ReceivesBubbledNotification()
    {
        var owner = TestBuildOwner.Create();
        int handled = 0;

        var root = new TestRootElement(
            new NotificationListener<TestScrollNotification>(
                onNotification: notification =>
                {
                    handled += notification.Value;
                    return true;
                },
                child: new NotificationEmitterWidget()));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.Equal(1, handled);
    }

    [Fact]
    public void PrimaryScrollController_Of_ResolvesControllerFromContext()
    {
        var owner = TestBuildOwner.Create();
        var injected = new ScrollController();
        ScrollController? resolved = null;

        var root = new TestRootElement(
            new PrimaryScrollController(
                controller: injected,
                child: new PrimaryControllerProbe(controller => resolved = controller)));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.Same(injected, resolved);
    }

    [Fact]
    public void PrimaryScrollController_DefaultsAndNone_MatchFlutter()
    {
        using var controller = new ScrollController();
        var primary = new PrimaryScrollController(controller, new SizedBox());
        var none = PrimaryScrollController.None(new SizedBox());

        Assert.Equal(Axis.Vertical, primary.ScrollDirection);
        Assert.Equal(
            new[] { TargetPlatform.Android, TargetPlatform.Fuchsia, TargetPlatform.IOS },
            primary.AutomaticallyInheritForPlatforms.OrderBy(platform => platform));
        Assert.Null(none.Controller);
        Assert.Null(none.ScrollDirection);
        Assert.Empty(none.AutomaticallyInheritForPlatforms);
    }

    [Fact]
    public void PrimaryScrollController_ShouldInherit_UsesConfiguredPlatformAndAxis()
    {
        bool vertical = false;
        bool horizontal = true;
        var owner = TestBuildOwner.Create();
        using var controller = new ScrollController();
        var root = new TestRootElement(
            new ScrollConfiguration(
                behavior: new FixedPlatformScrollBehavior(TargetPlatform.Android),
                child: new PrimaryScrollController(
                    controller,
                    new ScrollInheritanceProbe((verticalResult, horizontalResult) =>
                    {
                        vertical = verticalResult;
                        horizontal = horizontalResult;
                    }))));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.True(vertical);
        Assert.False(horizontal);
    }

    [Fact]
    public void PrimaryScrollController_DoesNotRebuildDependentsWhenControllerScrolls()
    {
        int builds = 0;
        var owner = TestBuildOwner.Create();
        using var controller = new TestScrollController();
        var root = new TestRootElement(
            new PrimaryScrollController(
                controller,
                new PrimaryControllerProbe(_ => builds += 1)));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();
        controller.Signal();
        owner.PumpFrame();

        Assert.Equal(1, builds);
    }

    [Fact]
    public void CustomScrollView_AutomaticallyUsesMobilePrimaryController()
    {
        var owner = TestBuildOwner.Create();
        using var controller = new ScrollController();
        var root = new TestRootElement(
            new ViewScope(
                new FlutterView(new Size(800, 600)),
                new ScrollConfiguration(
                    behavior: new FixedPlatformScrollBehavior(TargetPlatform.Android),
                    child: new PrimaryScrollController(
                        controller,
                        new CustomScrollView(
                            slivers: [new SliverToBoxAdapter(new SizedBox(width: 10, height: 100))])))));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.True(controller.HasClients);
    }

    [Fact]
    public void PrimaryScrollController_AutomaticInheritanceIsShieldedFromNestedScrollViews()
    {
        var owner = TestBuildOwner.Create();
        using var controller = new TestScrollController();
        var root = new TestRootElement(
            new ViewScope(
                new FlutterView(new Size(800, 600)),
                new ScrollConfiguration(
                    behavior: new FixedPlatformScrollBehavior(TargetPlatform.Android),
                    child: new PrimaryScrollController(
                        controller,
                        new CustomScrollView(
                            slivers:
                            [
                                new SliverToBoxAdapter(
                                    new SingleChildScrollView(
                                        child: new SizedBox(width: 10, height: 100))),
                            ])))));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.Equal(1, controller.CreatedPositions);
    }

    [Fact]
    public void ScrollConfiguration_DefaultsAndCopyWith_MatchFlutterPolicy()
    {
        var owner = TestBuildOwner.Create();
        ScrollBehavior? inherited = null;
        Widget? desktopChrome = null;
        Widget child = new SizedBox();
        var behavior = new FixedPlatformScrollBehavior(TargetPlatform.MacOS);
        using var desktopController = new ScrollController();
        var root = new TestRootElement(
            new ScrollConfiguration(
                behavior,
                new ScrollBehaviorProbe((context, value) =>
                {
                    inherited = value;
                    desktopChrome = value.BuildScrollbar(
                        context,
                        child,
                        ScrollableDetails.Vertical(controller: desktopController));
                })));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.Same(behavior, inherited);
        Assert.IsType<RawScrollbar>(desktopChrome);
        Assert.IsType<BouncingScrollPhysics>(behavior.GetScrollPhysics(root));
        Assert.Equal(
            MultitouchDragStrategy.AverageBoundaryPointers,
            behavior.GetMultitouchDragStrategy(root));
        Assert.DoesNotContain(PointerDeviceKind.Mouse, behavior.DragDevices);
        Assert.Contains(PointerDeviceKind.Trackpad, behavior.DragDevices);

        ScrollBehavior withoutChrome = behavior.CopyWith(scrollbars: false, overscroll: false);
        Widget undecorated = withoutChrome.BuildScrollbar(
            root,
            child,
            ScrollableDetails.Vertical());
        Assert.Same(child, undecorated);
        Widget restoredChrome = withoutChrome
            .CopyWith(scrollbars: true)
            .BuildScrollbar(
                root,
                child,
                ScrollableDetails.Vertical(controller: desktopController));
        Assert.IsType<RawScrollbar>(restoredChrome);
    }

    [Fact]
    public void PrimaryScrollController_RejectsPrimaryViewWithExplicitController()
    {
        using var controller = new ScrollController();

        Assert.Throws<ArgumentException>(() => new CustomScrollView(
            slivers: [],
            controller: controller,
            primary: true));
        if (Plumix.Foundation.Constants.KDebugMode)
        {
            Assert.Throws<ArgumentException>(() => new SingleChildScrollView(
                child: new SizedBox(),
                controller: controller,
                primary: true));
        }
        Assert.Throws<ArgumentException>(() => new ListView(
            controller: controller,
            primary: true));
        Assert.Throws<ArgumentException>(() => GridView.Count(
            crossAxisCount: 2,
            controller: controller,
            primary: true));
    }

    [Fact]
    public void AutomaticKeepAlive_HandlesKeepAliveNotification()
    {
        var owner = TestBuildOwner.Create();
        var handle = new KeepAliveHandle();
        bool dispatched = false;

        var root = new TestRootElement(
            new AutomaticKeepAlive(
                child: new KeepAliveNotificationEmitter(
                    handle,
                    () => dispatched = true)));

        try
        {
            root.Attach(owner);
            owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
            owner.PumpFrame();

            Assert.True(dispatched);
        }
        finally
        {
            // The first notification schedules a post-frame parent-data update. Unmount before
            // another test drives that frame, so the callback cannot report into its error handler.
            root.UnmountRoot();
            handle.Dispose();
        }
    }

    [Fact]
    public void AutomaticKeepAliveClientMixin_DispatchesAgainAfterAMoveInTheTree()
    {
        var owner = TestBuildOwner.Create();
        int notifications = 0;
        var key = new GlobalObjectKey<State>("probe");
        Widget BuildTree(bool wrap)
        {
            Widget probe = new KeyedSubtree(key: key, child: new KeepAliveClientProbeWidget(keepAlive: true));
            return new NotificationListener<KeepAliveNotification>(
                onNotification: _ =>
                {
                    notifications += 1;
                    return true;
                },
                child: wrap ? new SizedBox(width: 1, child: probe) : probe);
        }

        var root = new TestRootElement(BuildTree(wrap: false));
        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();
        Assert.Equal(1, notifications);

        // Deactivation releases the handle; the build after the reactivation makes a new one.
        root.Update(BuildTree(wrap: true));
        owner.PumpFrame();
        Assert.Equal(2, notifications);
    }

    [Fact]
    public void AutomaticKeepAliveClientMixin_DispatchesWhenEnabled()
    {
        var owner = TestBuildOwner.Create();
        int notifications = 0;
        Func<KeepAliveNotification, bool> onNotification = _ =>
        {
            notifications += 1;
            return true;
        };

        var root = new TestRootElement(
            new NotificationListener<KeepAliveNotification>(
                onNotification: onNotification,
                child: new KeepAliveClientProbeWidget(keepAlive: true)));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();
        Assert.Equal(1, notifications);

        root.Update(new NotificationListener<KeepAliveNotification>(
            onNotification: onNotification,
            child: new KeepAliveClientProbeWidget(keepAlive: false)));
        owner.PumpFrame();

        root.Update(new NotificationListener<KeepAliveNotification>(
            onNotification: onNotification,
            child: new KeepAliveClientProbeWidget(keepAlive: true)));
        owner.PumpFrame();

        Assert.Equal(2, notifications);
    }

    [Fact]
    public void ListView_Separated_AlternatesItemAndSeparatorBuilders()
    {
        var owner = TestBuildOwner.Create();
        var sampledChildren = new List<Widget?>();
        Widget? built = null;

        var root = new TestRootElement(
            new ListViewBuildProbe(
                listViewFactory: () => ListView.Separated(
                    itemCount: 3,
                    itemBuilder: (_, index) => new ItemMarker(index),
                    separatorBuilder: (_, index) => new SeparatorMarker(index),
                    addAutomaticKeepAlives: false),
                onBuilt: (scrollViewWidget, context) =>
                {
                    built = scrollViewWidget;
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    var sliver = Assert.IsType<SliverList>(Assert.Single(scrollView.Slivers));
                    sampledChildren.Add(sliver.Delegate.Build(context, 0));
                    sampledChildren.Add(sliver.Delegate.Build(context, 1));
                    sampledChildren.Add(sliver.Delegate.Build(context, 2));
                    sampledChildren.Add(sliver.Delegate.Build(context, 3));
                    sampledChildren.Add(sliver.Delegate.Build(context, 4));
                    sampledChildren.Add(sliver.Delegate.Build(context, 5));
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.NotNull(built);
        var item0 = Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[0]));
        var separator0 = Assert.IsType<SeparatorMarker>(UnwrapSemanticIndex(sampledChildren[1]));
        var item1 = Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[2]));
        var separator1 = Assert.IsType<SeparatorMarker>(UnwrapSemanticIndex(sampledChildren[3]));
        var item2 = Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[4]));
        Assert.Null(sampledChildren[5]);

        // The delegate gives items a semantic index and separators none, exactly as Flutter's
        // `ListView.separated` does through its `semanticIndexCallback`.
        Assert.Equal(0, SemanticIndexOf(sampledChildren[0]));
        Assert.Null(SemanticIndexOf(sampledChildren[1]));
        Assert.Equal(1, SemanticIndexOf(sampledChildren[2]));
        Assert.Equal(0, item0.Index);
        Assert.Equal(0, separator0.Index);
        Assert.Equal(1, item1.Index);
        Assert.Equal(1, separator1.Index);
        Assert.Equal(2, item2.Index);
    }

    [Fact]
    public void ListView_Separated_WithItemExtent_UsesSliverFixedExtentList()
    {
        var owner = TestBuildOwner.Create();
        var sampledChildren = new List<Widget?>();

        var root = new TestRootElement(
            new ListViewBuildProbe(
                listViewFactory: () => ListView.Separated(
                    itemCount: 2,
                    itemBuilder: (_, index) => new ItemMarker(index),
                    separatorBuilder: (_, index) => new SeparatorMarker(index),
                    addAutomaticKeepAlives: false),
                onBuilt: (scrollViewWidget, context) =>
                {
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    var sliver = Assert.IsType<SliverList>(Assert.Single(scrollView.Slivers));
                    sampledChildren.Add(sliver.Delegate.Build(context, 0));
                    sampledChildren.Add(sliver.Delegate.Build(context, 1));
                    sampledChildren.Add(sliver.Delegate.Build(context, 2));
                    sampledChildren.Add(sliver.Delegate.Build(context, 3));
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[0]));
        Assert.IsType<SeparatorMarker>(UnwrapSemanticIndex(sampledChildren[1]));
        Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[2]));
        Assert.Null(sampledChildren[3]);
    }

    [Fact]
    public void ListView_WithPadding_WrapsSliverIntoSliverPadding()
    {
        var owner = TestBuildOwner.Create();
        var expectedPadding = EdgeInsets.FromLTRB(4, 8, 12, 16);
        Widget? rootSliver = null;
        Widget? childSliver = null;

        var root = new TestRootElement(
            new ListViewBuildProbe(
                listViewFactory: () => ListView.Builder(
                    itemCount: 2,
                    itemBuilder: (_, index) => new ItemMarker(index),
                    padding: expectedPadding,
                    addAutomaticKeepAlives: false),
                onBuilt: (scrollViewWidget, _) =>
                {
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    rootSliver = Assert.Single(scrollView.Slivers);
                    var sliverPadding = Assert.IsType<SliverPadding>(rootSliver);
                    childSliver = sliverPadding.Child;
                    Assert.Equal(expectedPadding, sliverPadding.Padding);
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.NotNull(rootSliver);
        Assert.NotNull(childSliver);
        Assert.IsType<SliverList>(childSliver);
    }

    [Fact]
    public void GridView_Builder_UsesSliverGrid_AndBuildsChildrenFromDelegate()
    {
        var owner = TestBuildOwner.Create();
        var sampledChildren = new List<Widget?>();
        SliverGridDelegate? sampledDelegate = null;

        var root = new TestRootElement(
            new GridViewBuildProbe(
                gridViewFactory: () => GridView.Builder(
                    itemCount: 3,
                    itemBuilder: (_, index) => new ItemMarker(index),
                    gridDelegate: new SliverGridDelegateWithFixedCrossAxisCount(crossAxisCount: 2),
                    addAutomaticKeepAlives: false),
                onBuilt: (scrollViewWidget, context) =>
                {
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    var sliver = Assert.IsType<SliverGrid>(Assert.Single(scrollView.Slivers));
                    sampledDelegate = sliver.GridDelegate;
                    sampledChildren.Add(sliver.Delegate.Build(context, 0));
                    sampledChildren.Add(sliver.Delegate.Build(context, 1));
                    sampledChildren.Add(sliver.Delegate.Build(context, 2));
                    sampledChildren.Add(sliver.Delegate.Build(context, 3));
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.NotNull(sampledDelegate);
        Assert.IsType<SliverGridDelegateWithFixedCrossAxisCount>(sampledDelegate);
        Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[0]));
        Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[1]));
        Assert.IsType<ItemMarker>(UnwrapSemanticIndex(sampledChildren[2]));
        Assert.Null(sampledChildren[3]);
    }

    [Fact]
    public void GridView_Count_UsesFixedCrossAxisDelegate()
    {
        var owner = TestBuildOwner.Create();
        SliverGridDelegate? sampledDelegate = null;

        var root = new TestRootElement(
            new GridViewBuildProbe(
                gridViewFactory: () => GridView.Count(
                    crossAxisCount: 3,
                    mainAxisSpacing: 4,
                    crossAxisSpacing: 6,
                    childAspectRatio: 1.5,
                    children: [new ItemMarker(0), new ItemMarker(1)]),
                onBuilt: (scrollViewWidget, _) =>
                {
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    var sliver = Assert.IsType<SliverGrid>(Assert.Single(scrollView.Slivers));
                    sampledDelegate = sliver.GridDelegate;
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var fixedDelegate = Assert.IsType<SliverGridDelegateWithFixedCrossAxisCount>(sampledDelegate);
        Assert.Equal(3, fixedDelegate.CrossAxisCount);
        Assert.Equal(4, fixedDelegate.MainAxisSpacing);
        Assert.Equal(6, fixedDelegate.CrossAxisSpacing);
        Assert.Equal(1.5, fixedDelegate.ChildAspectRatio);
    }

    [Fact]
    public void GridView_Extent_UsesMaxCrossAxisDelegate()
    {
        var owner = TestBuildOwner.Create();
        SliverGridDelegate? sampledDelegate = null;

        var root = new TestRootElement(
            new GridViewBuildProbe(
                gridViewFactory: () => GridView.Extent(
                    maxCrossAxisExtent: 120,
                    mainAxisSpacing: 4,
                    crossAxisSpacing: 6,
                    childAspectRatio: 1.2,
                    children: [new ItemMarker(0), new ItemMarker(1)]),
                onBuilt: (scrollViewWidget, _) =>
                {
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    var sliver = Assert.IsType<SliverGrid>(Assert.Single(scrollView.Slivers));
                    sampledDelegate = sliver.GridDelegate;
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var maxExtentDelegate = Assert.IsType<SliverGridDelegateWithMaxCrossAxisExtent>(sampledDelegate);
        Assert.Equal(120, maxExtentDelegate.MaxCrossAxisExtent);
        Assert.Equal(4, maxExtentDelegate.MainAxisSpacing);
        Assert.Equal(6, maxExtentDelegate.CrossAxisSpacing);
        Assert.Equal(1.2, maxExtentDelegate.ChildAspectRatio);
    }

    [Fact]
    public void GridView_WithPadding_WrapsSliverIntoSliverPadding()
    {
        var owner = TestBuildOwner.Create();
        var expectedPadding = EdgeInsets.FromLTRB(6, 10, 14, 18);
        Widget? rootSliver = null;
        Widget? childSliver = null;

        var root = new TestRootElement(
            new GridViewBuildProbe(
                gridViewFactory: () => GridView.Count(
                    crossAxisCount: 2,
                    children: [new ItemMarker(0), new ItemMarker(1)],
                    padding: expectedPadding),
                onBuilt: (scrollViewWidget, _) =>
                {
                    var scrollView = Assert.IsType<CustomScrollView>(scrollViewWidget);
                    rootSliver = Assert.Single(scrollView.Slivers);
                    var sliverPadding = Assert.IsType<SliverPadding>(rootSliver);
                    childSliver = sliverPadding.Child;
                    Assert.Equal(expectedPadding, sliverPadding.Padding);
                }));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        Assert.NotNull(rootSliver);
        Assert.NotNull(childSliver);
        Assert.IsType<SliverGrid>(childSliver);
    }

    /// <remarks>
    /// Dart parity: <c>_RenderSingleChildViewport</c> shifts its child through a computed
    /// <c>_paintOffset</c>, not through parent data — it inherits <c>RenderProxyBoxMixin</c>'s bare
    /// <c>ParentData</c> and overrides paint, hit testing and <c>applyPaintTransform</c> itself.
    /// </remarks>
    [Fact]
    public void RenderSingleChildViewport_ShiftsItsChildThroughAComputedPaintOffset()
    {
        var child = new FixedContentBox(new Size(80, 300));
        var viewport = new RenderSingleChildViewport(
            AxisDirection.Down,
            ViewportOffset.Fixed(120.0),
            child);
        viewport.Layout(BoxConstraints.Tight(new Size(80, 100)));

        Assert.Equal(new Size(80, 100), viewport.Size);
        Assert.Equal(new Size(80, 300), child.Size);

        // The child keeps the proxy's bare parent data: the scroll offset never lands there.
        Assert.IsType<ParentData>(child.parentData);
        Assert.IsNotType<BoxParentData>(child.parentData);

        var transform = Matrix4.Identity();
        viewport.ApplyPaintTransform(child, transform);
        Assert.Equal(new Offset(10, -110), MatrixUtils.TransformPoint(transform, new Offset(10, 10)));
    }

    /// <remarks>
    /// Dart parity: <c>_RenderSingleChildViewport.hitTestChildren</c> pushes <c>_paintOffset</c>, so a
    /// scrolled child is hit at its painted position.
    /// </remarks>
    [Fact]
    public void RenderSingleChildViewport_HitTestsItsChildAtTheScrolledPosition()
    {
        var child = new FixedContentBox(new Size(80, 300));
        var viewport = new RenderSingleChildViewport(
            AxisDirection.Down,
            ViewportOffset.Fixed(120.0),
            child);
        viewport.Layout(BoxConstraints.Tight(new Size(80, 100)));

        var result = new BoxHitTestResult();
        Assert.True(viewport.HitTest(result, new Offset(10, 10)));

        BoxHitTestEntry childEntry = result.Path
            .OfType<BoxHitTestEntry>()
            .First(entry => ReferenceEquals(entry.Target, child));
        Assert.Equal(new Offset(10, 130), childEntry.LocalPosition);
    }

    /// <remarks>
    /// Dart parity: the class deliberately does not override
    /// <c>computeDistanceToActualBaseline</c> — "as you scroll, it would shift in its parent if the
    /// parent was baseline-aligned, which makes no sense".
    /// </remarks>
    [Fact]
    public void RenderSingleChildViewport_ReportsNoBaseline()
    {
        var child = new FixedContentBox(new Size(80, 300), baseline: 24.0);
        var viewport = new RenderSingleChildViewport(
            AxisDirection.Down,
            ViewportOffset.Fixed(0.0),
            child);
        viewport.Layout(BoxConstraints.Tight(new Size(80, 100)));

        Assert.Null(viewport.GetDistanceToBaseline(TextBaseline.Alphabetic, onlyReal: true));
    }

    private sealed class FixedContentBox : RenderBox
    {
        private readonly Size _size;
        private readonly double? _baseline;

        public FixedContentBox(Size size, double? baseline = null)
        {
            _size = size;
            _baseline = baseline;
        }

        protected override Size ComputeDryLayout(BoxConstraints constraints) => constraints.Constrain(_size);

        protected override double? ComputeDistanceToActualBaseline(TextBaseline baseline) => _baseline;

        protected override void PerformLayout() => Size = Constraints.Constrain(_size);

        protected override bool HitTestSelf(Offset position) => true;

        public override void Paint(PaintingContext context, Offset offset)
        {
        }
    }

    private sealed class NotificationEmitterWidget : StatelessWidget
    {
        public override Widget Build(BuildContext context)
        {
            new TestScrollNotification(1).Dispatch(context);
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class MetricsNotificationProbe(Action<BuildContext> onBuild) : StatelessWidget
    {
        public override Widget Build(BuildContext context)
        {
            onBuild(context);
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class PrimaryControllerProbe : StatelessWidget
    {
        private readonly Action<ScrollController> _onResolved;

        public PrimaryControllerProbe(Action<ScrollController> onResolved)
        {
            _onResolved = onResolved;
        }

        public override Widget Build(BuildContext context)
        {
            _onResolved(PrimaryScrollController.Of(context));
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class ScrollInheritanceProbe : StatelessWidget
    {
        private readonly Action<bool, bool> _onResolved;

        public ScrollInheritanceProbe(Action<bool, bool> onResolved)
        {
            _onResolved = onResolved;
        }

        public override Widget Build(BuildContext context)
        {
            _onResolved(
                PrimaryScrollController.ShouldInherit(context, Axis.Vertical),
                PrimaryScrollController.ShouldInherit(context, Axis.Horizontal));
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class ScrollBehaviorProbe : StatelessWidget
    {
        private readonly Action<BuildContext, ScrollBehavior> _onResolved;

        public ScrollBehaviorProbe(Action<BuildContext, ScrollBehavior> onResolved)
        {
            _onResolved = onResolved;
        }

        public override Widget Build(BuildContext context)
        {
            _onResolved(context, ScrollConfiguration.Of(context));
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class FixedPlatformScrollBehavior : ScrollBehavior
    {
        private readonly TargetPlatform _platform;

        public FixedPlatformScrollBehavior(TargetPlatform platform)
        {
            _platform = platform;
        }

        public override TargetPlatform GetPlatform(BuildContext context) => _platform;
    }

    private sealed class TestScrollController : ScrollController
    {
        public int CreatedPositions { get; private set; }

        public override ScrollPosition CreateScrollPosition(
            ScrollPhysics physics,
            IScrollContext context,
            ScrollPosition? oldPosition)
        {
            CreatedPositions += 1;
            return base.CreateScrollPosition(physics, context, oldPosition);
        }

        public void Signal()
        {
            NotifyListeners();
        }
    }

    private sealed class KeepAliveNotificationEmitter : StatelessWidget
    {
        private readonly KeepAliveHandle _handle;
        private readonly Action _onDispatched;

        public KeepAliveNotificationEmitter(KeepAliveHandle handle, Action onDispatched)
        {
            _handle = handle;
            _onDispatched = onDispatched;
        }

        public override Widget Build(BuildContext context)
        {
            new KeepAliveNotification(_handle).Dispatch(context);
            _onDispatched();
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class KeepAliveClientProbeWidget : StatefulWidget
    {
        public KeepAliveClientProbeWidget(bool keepAlive)
        {
            KeepAlive = keepAlive;
        }

        public bool KeepAlive { get; }

        public override State CreateState()
        {
            return new KeepAliveClientProbeState();
        }
    }

    private sealed class KeepAliveClientProbeState : AutomaticKeepAliveClientMixin
    {
        private KeepAliveClientProbeWidget CurrentWidget => (KeepAliveClientProbeWidget)Element.Widget;

        protected override bool WantKeepAlive => CurrentWidget.KeepAlive;

        public override void DidUpdateWidget(StatefulWidget oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            UpdateKeepAlive();
        }

        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class ListViewBuildProbe : StatelessWidget
    {
        private readonly Func<ListView> _listViewFactory;
        private readonly Action<Widget, BuildContext> _onBuilt;

        public ListViewBuildProbe(Func<ListView> listViewFactory, Action<Widget, BuildContext> onBuilt)
        {
            _listViewFactory = listViewFactory;
            _onBuilt = onBuilt;
        }

        public override Widget Build(BuildContext context)
        {
            ListView listView = _listViewFactory();
            Widget built = new CustomScrollView(slivers: listView.BuildSlivers(context));
            _onBuilt(built, context);
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class GridViewBuildProbe : StatelessWidget
    {
        private readonly Func<GridView> _gridViewFactory;
        private readonly Action<Widget, BuildContext> _onBuilt;

        public GridViewBuildProbe(Func<GridView> gridViewFactory, Action<Widget, BuildContext> onBuilt)
        {
            _gridViewFactory = gridViewFactory;
            _onBuilt = onBuilt;
        }

        public override Widget Build(BuildContext context)
        {
            GridView gridView = _gridViewFactory();
            Widget built = new CustomScrollView(slivers: gridView.BuildSlivers(context));
            _onBuilt(built, context);
            return new SizedBox(width: 1, height: 1);
        }
    }

    /// <summary>
    /// Strips the <see cref="IndexedSemantics"/> wrapper the child delegates add by default, so a test
    /// can assert on the widget the caller actually supplied.
    /// </summary>
    /// <summary>
    /// Peels the wrapper chain `SliverChildDelegate.Build` puts around every child
    /// (`KeyedSubtree > AutomaticKeepAlive > SelectionKeepAlive > IndexedSemantics > RepaintBoundary`).
    /// </summary>
    private static Widget? UnwrapSemanticIndex(Widget? widget)
    {
        while (true)
        {
            switch (widget)
            {
                case KeyedSubtree keyed:
                    widget = keyed.Child;
                    break;
                case AutomaticKeepAlive keepAlive:
                    widget = keepAlive.Child;
                    break;
                case SelectionKeepAlive selectionKeepAlive:
                    widget = selectionKeepAlive.Child;
                    break;
                case IndexedSemantics indexed:
                    widget = indexed.Child;
                    break;
                case RepaintBoundary boundary:
                    widget = boundary.Child;
                    break;
                default:
                    return widget;
            }
        }
    }

    /// <summary>The semantic index the delegate gave a built child, or null when it gave it none.</summary>
    private static int? SemanticIndexOf(Widget? widget)
    {
        while (widget is not null)
        {
            switch (widget)
            {
                case IndexedSemantics indexed:
                    return indexed.Index;
                case KeyedSubtree keyed:
                    widget = keyed.Child;
                    break;
                case AutomaticKeepAlive keepAlive:
                    widget = keepAlive.Child;
                    break;
                case SelectionKeepAlive selectionKeepAlive:
                    widget = selectionKeepAlive.Child;
                    break;
                default:
                    return null;
            }
        }

        return null;
    }

    private sealed class ItemMarker : StatelessWidget
    {
        public ItemMarker(int index)
        {
            Index = index;
        }

        public int Index { get; }

        public override Widget Build(BuildContext context)
        {
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class SeparatorMarker : StatelessWidget
    {
        public SeparatorMarker(int index)
        {
            Index = index;
        }

        public int Index { get; }

        public override Widget Build(BuildContext context)
        {
            return new SizedBox(width: 1, height: 1);
        }
    }

    private sealed class TestScrollNotification(int value) : ScrollNotification(
        new FixedScrollMetrics(
            minScrollExtent: 0,
            maxScrollExtent: 0,
            pixels: 0,
            viewportDimension: 0,
            axisDirection: AxisDirection.Down,
            devicePixelRatio: 1.0))
    {
        public int Value { get; } = value;
    }

    private sealed class TestRootElement : Element, IRenderObjectHost
    {
        private Element? _child;

        public TestRootElement(Widget widget) : base(widget)
        {
        }

        protected override void OnMount()
        {
            base.OnMount();
            Rebuild();
        }

        protected override void PerformRebuild()
        {
            base.PerformRebuild();
            _child = UpdateChild(_child, Widget, Slot);
        }

        public override void Update(Widget newWidget)
        {
            base.Update(newWidget);
            Owner!.BuildScope(this, () => Rebuild(force: true));
        }

        public override void VisitChildren(Action<Element> visitor)
        {
            if (_child != null)
            {
                visitor(_child);
            }
        }

        public override void ForgetChild(Element child)
        {
            if (ReferenceEquals(_child, child))
            {
                _child = null;
            }
        }

        public void InsertRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }

        public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
        {
            if (!Equals(oldSlot, newSlot))
            {
                throw new InvalidOperationException("TestRootElement does not support slot moves.");
            }
        }

        public void RemoveRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }

    }
}
