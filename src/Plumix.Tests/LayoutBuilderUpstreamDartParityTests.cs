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

// Dart parity source: flutter/packages/flutter/test/widgets/layout_builder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LayoutBuilderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "LayoutBuilder parent size")]
    public void LayoutBuilderParentSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Size layoutBuilderSize = default;
        Key childKey = new UniqueKey();
        Key parentKey = new UniqueKey();

        tester.PumpWidget(new Center(child: new ConstrainedBox(
            constraints: new BoxConstraints(MaxWidth: 100.0, MaxHeight: 200.0),
            child: new LayoutBuilder(
                key: parentKey,
                builder: (context, constraints) =>
                {
                    layoutBuilderSize = constraints.Biggest;
                    return new SizedBox(
                        key: childKey,
                        width: layoutBuilderSize.Width / 2.0,
                        height: layoutBuilderSize.Height / 2.0);
                }))));

        Assert.Equal(new Size(100.0, 200.0), layoutBuilderSize);
        RenderBox parentBox = tester.RenderObject<RenderBox>(Find.ByKey(parentKey));
        Assert.Equal(new Size(50.0, 100.0), parentBox.Size);
        RenderBox childBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(new Size(50.0, 100.0), childBox.Size);
    }

    [Fact(DisplayName = "LayoutBuilder does not crash at zero area")]
    public void LayoutBuilderDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new LayoutBuilder(builder: (_, _) => new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<LayoutBuilder>()));
    }

    [Fact(DisplayName = "LayoutBuilder stateful child")]
    public void LayoutBuilderStatefulChild()
    {
        using FrameworkDartTester tester = CreateTester();
        Size layoutBuilderSize = default;
        StateSetter setState = null!;
        Key childKey = new UniqueKey();
        Key parentKey = new UniqueKey();
        double childWidth = 10.0;
        double childHeight = 20.0;

        tester.PumpWidget(new Center(child: new LayoutBuilder(
            key: parentKey,
            builder: (context, constraints) =>
            {
                layoutBuilderSize = constraints.Biggest;
                return new StatefulBuilder(builder: (context, setter) =>
                {
                    setState = setter;
                    return new SizedBox(key: childKey, width: childWidth, height: childHeight);
                });
            })));

        Assert.Equal(new Size(800.0, 600.0), layoutBuilderSize);
        RenderBox parentBox = tester.RenderObject<RenderBox>(Find.ByKey(parentKey));
        Assert.Equal(new Size(10.0, 20.0), parentBox.Size);
        RenderBox childBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(new Size(10.0, 20.0), childBox.Size);

        setState(() =>
        {
            childWidth = 100.0;
            childHeight = 200.0;
        });
        tester.Pump();
        parentBox = tester.RenderObject<RenderBox>(Find.ByKey(parentKey));
        Assert.Equal(new Size(100.0, 200.0), parentBox.Size);
        childBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(new Size(100.0, 200.0), childBox.Size);
    }

    [Fact(DisplayName = "LayoutBuilder stateful parent")]
    public void LayoutBuilderStatefulParent()
    {
        using FrameworkDartTester tester = CreateTester();
        Size layoutBuilderSize = default;
        StateSetter setState = null!;
        Key childKey = new UniqueKey();
        double childWidth = 10.0;
        double childHeight = 20.0;

        tester.PumpWidget(new Center(child: new StatefulBuilder(builder: (context, setter) =>
        {
            setState = setter;
            return new SizedBox(
                width: childWidth,
                height: childHeight,
                child: new LayoutBuilder(builder: (context, constraints) =>
                {
                    layoutBuilderSize = constraints.Biggest;
                    return new SizedBox(
                        key: childKey,
                        width: layoutBuilderSize.Width,
                        height: layoutBuilderSize.Height);
                }));
        })));

        Assert.Equal(new Size(10.0, 20.0), layoutBuilderSize);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(new Size(10.0, 20.0), box.Size);

        setState(() =>
        {
            childWidth = 100.0;
            childHeight = 200.0;
        });
        tester.Pump();
        box = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(new Size(100.0, 200.0), box.Size);
    }

    [Fact(DisplayName = "localToGlobal works with SliverLayoutBuilder")]
    public void LocalToGlobalWorksWithSliverLayoutBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        Key childKey1 = new UniqueKey();
        Key childKey2 = new UniqueKey();
        var scrollController = new ScrollController();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: scrollController,
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(height: 300.0)),
                    new SliverLayoutBuilder(builder: (context,
                        constraint) => new SliverToBoxAdapter(child: new SizedBox(
                        key: childKey1,
                        height: 200.0))),
                    new SliverToBoxAdapter(child: new SizedBox(key: childKey2, height: 100.0)),
                ])));

        RenderBox renderChild1 = tester.RenderObject<RenderBox>(Find.ByKey(childKey1));
        RenderBox renderChild2 = tester.RenderObject<RenderBox>(Find.ByKey(childKey2));

        // Test with scrollController.scrollOffset = 0.
        Assert.Equal(new Offset(100.0, 300.0 + 100.0), renderChild1.LocalToGlobal(new Offset(100.0, 100.0)));

        Assert.Equal(new Offset(100.0, 300.0 + 200.0 + 100.0), renderChild2.LocalToGlobal(new Offset(100.0, 100.0)));

        scrollController.JumpTo(100.0);
        tester.Pump();
        Assert.Equal(new Offset(100.0, 300.0 + 100.0 - 100.0), renderChild1.LocalToGlobal(new Offset(100.0, 100.0)));

        Assert.Equal(
            new Offset(100.0, 300.0 + 100.0 + 200.0 - 100.0),
            renderChild2.LocalToGlobal(new Offset(100.0, 100.0)));
    }

    [Fact(DisplayName = "hitTest works within SliverLayoutBuilder")]
    public void HitTestWorksWithinSliverLayoutBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        List<int> hitCounts = [0, 0, 0];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Padding(
                insets: EdgeInsets.All(50.0),
                child: new CustomScrollView(
                    controller: scrollController,
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(
                            height: 200.0,
                            child: new GestureDetector(onTap: () => hitCounts[0]++))),
                        new SliverLayoutBuilder(builder: (context,
                            constraint) => new SliverToBoxAdapter(child: new SizedBox(
                            height: 200.0,
                            child: new GestureDetector(onTap: () => hitCounts[1]++)))),
                        new SliverToBoxAdapter(child: new SizedBox(
                            height: 200.0,
                            child: new GestureDetector(onTap: () => hitCounts[2]++))),
                    ]))));

        // Tap item 1.
        tester.TapAt(new Offset(300.0, 50.0 + 100.0));
        tester.Pump();
        Assert.Equal((int[])[1, 0, 0], hitCounts);

        // Tap item 2.
        tester.TapAt(new Offset(300.0, 50.0 + 100.0 + 200.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 0], hitCounts);

        // Tap item 3. Shift the touch point up to ensure the touch lands within the viewport.
        tester.TapAt(new Offset(300.0, 50.0 + 200.0 + 200.0 + 10.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 1], hitCounts);

        // Scrolling doesn't break it.
        hitCounts = [0, 0, 0];
        scrollController.JumpTo(100.0);
        tester.Pump();

        // Tap item 1.
        tester.TapAt(new Offset(300.0, 50.0 + 100.0 - 100.0));
        tester.Pump();
        Assert.Equal((int[])[1, 0, 0], hitCounts);

        // Tap item 2.
        tester.TapAt(new Offset(300.0, 50.0 + 100.0 + 200.0 - 100.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 0], hitCounts);

        // Tap item 3.
        tester.TapAt(new Offset(300.0, 50.0 + 100.0 + 200.0 + 200.0 - 100.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 1], hitCounts);

        // Tapping outside of the viewport shouldn't do anything.
        tester.TapAt(new Offset(300.0, 1.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 1], hitCounts);

        tester.TapAt(new Offset(300.0, 599.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 1], hitCounts);

        tester.TapAt(new Offset(1.0, 100.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 1], hitCounts);

        tester.TapAt(new Offset(799.0, 100.0));
        tester.Pump();
        Assert.Equal((int[])[1, 1, 1], hitCounts);

        // Tap the no-content area in the viewport shouldn't do anything
        hitCounts = [0, 0, 0];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                controller: scrollController,
                slivers:
                [
                    new SliverToBoxAdapter(child: new SizedBox(
                        height: 100.0,
                        child: new GestureDetector(onTap: () => hitCounts[0]++))),
                    new SliverLayoutBuilder(builder: (context,
                        constraint) => new SliverToBoxAdapter(child: new SizedBox(
                        height: 100.0,
                        child: new GestureDetector(onTap: () => hitCounts[1]++)))),
                    new SliverToBoxAdapter(child: new SizedBox(
                        height: 100.0,
                        child: new GestureDetector(onTap: () => hitCounts[2]++))),
                ])));

        tester.TapAt(new Offset(300.0, 301.0));
        tester.Pump();
        Assert.Equal((int[])[0, 0, 0], hitCounts);
    }

    [Fact(DisplayName = "LayoutBuilder does not call builder when layout happens but layout constraints do not change")]
    public void LayoutBuilderDoesNotCallBuilderWhenLayoutHappensButLayoutConstraintsDoNotChange()
    {
        using FrameworkDartTester tester = CreateTester();
        int builderInvocationCount = 0;

        void PumpTestWidget(Size size)
        {
            tester.PumpWidget(new Center(child: SizedBox.FromSize(
                size: size,
                child: new LayoutBuilder(builder: (context, constraints) =>
                {
                    builderInvocationCount += 1;
                    return new LayoutSpy();
                }))));
        }

        PumpTestWidget(new Size(10.0, 10.0));

        RenderLayoutSpy spy = tester.RenderObject<RenderLayoutSpy>(Find.ByType<LayoutSpy>());

        // The child is laid out once the first time.
        Assert.Equal(1, spy.PerformLayoutCount);
        Assert.Equal(1, spy.PerformResizeCount);

        // The initial `pumpWidget` will trigger `performRebuild`, asking for
        // builder invocation.
        Assert.Equal(1, builderInvocationCount);

        // Invalidate the layout without changing the constraints.
        tester.RenderObject<RenderObject>(Find.ByType<LayoutBuilder>()).MarkNeedsLayout();

        // The second pump will not go through the `performRebuild` or `update`, and
        // only judge the need for builder invocation based on constraints, which
        // didn't change, so we don't expect any counters to go up.
        tester.Pump();
        Assert.Equal(1, builderInvocationCount);
        Assert.Equal(1, spy.PerformLayoutCount);
        Assert.Equal(1, spy.PerformResizeCount);

        // Cause the `update` to be called (but not `performRebuild`), triggering
        // builder invocation.
        PumpTestWidget(new Size(10.0, 10.0));
        Assert.Equal(2, builderInvocationCount);

        // The spy does not invalidate its layout on widget update, so no
        // layout-related methods should be called.
        Assert.Equal(1, spy.PerformLayoutCount);
        Assert.Equal(1, spy.PerformResizeCount);

        // Have the child request layout and verify that the child gets laid out
        // despite layout constraints remaining constant.
        spy.MarkNeedsLayout();
        tester.Pump();

        // Builder is not invoked. This was a layout-only pump with the same parent
        // constraints.
        Assert.Equal(2, builderInvocationCount);

        // Expect performLayout to be called.
        Assert.Equal(2, spy.PerformLayoutCount);

        // performResize should not be called because the spy sets sizedByParent,
        // and the constraints did not change.
        Assert.Equal(1, spy.PerformResizeCount);

        // Change the parent size, triggering constraint change.
        PumpTestWidget(new Size(20.0, 20.0));

        // We should see everything invoked once.
        Assert.Equal(3, builderInvocationCount);
        Assert.Equal(3, spy.PerformLayoutCount);
        Assert.Equal(2, spy.PerformResizeCount);
    }

    [Fact(DisplayName = "LayoutBuilder descendant widget can access [RenderBox.size] when rebuilding during layout")]
    public void LayoutBuilderDescendantWidgetCanAccessRenderBoxSizeWhenRebuildingDuringLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Size? childSize = null;
        int buildCount = 0;

        void PumpTestWidget(Size size)
        {
            tester.PumpWidget(new Center(child: SizedBox.FromSize(
                size: size,
                child: new LayoutBuilder(builder: (context, constraints) =>
                {
                    buildCount++;
                    if (buildCount > 1)
                    {
                        RenderLayoutSpy spy = tester.RenderObject<RenderLayoutSpy>(Find.ByType<LayoutSpy>());
                        childSize = spy.Size;
                    }
                    return new ColoredBox(color: new Color(0xffffffff), child: new LayoutSpy());
                }))));
        }

        PumpTestWidget(new Size(10.0, 10.0));
        Assert.Null(childSize);
        PumpTestWidget(new Size(10.0, 10.0));
        Assert.Equal(new Size(10.0, 10.0), childSize);
    }

    [Fact(DisplayName = "LayoutBuilder will only invoke builder if updateShouldRebuild returns true")]
    public void LayoutBuilderWillOnlyInvokeBuilderIfUpdateShouldRebuildReturnsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        int buildCount = 0;
        int paintCount = 0;
        Offset? mostRecentOffset = null;
        void HandleChildWasPainted(Offset extraOffset)
        {
            paintCount++;
            mostRecentOffset = extraOffset;
        }

        void PumpWidget(string text, double offsetPercentage)
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.Square(
                    dimension: 100.0,
                    child: new SmartLayoutBuilder(
                        text: text,
                        offsetPercentage: offsetPercentage,
                        onChildWasPainted: HandleChildWasPainted,
                        builder: (context, constraints) =>
                        {
                            buildCount++;
                            return new Text(text);
                        })))));
        }

        PumpWidget("aaa", 0.2);
        Finds.OneWidget(Find.Text("aaa"));
        Assert.Equal(1, buildCount);
        Assert.Equal(1, paintCount);
        Assert.Equal(new Offset(20.0, 20.0), mostRecentOffset);
        PumpWidget("aaa", 0.4);
        Finds.OneWidget(Find.Text("aaa"));
        Assert.Equal(1, buildCount);
        Assert.Equal(2, paintCount);
        Assert.Equal(new Offset(40.0, 40.0), mostRecentOffset);
        PumpWidget("bbb", 0.6);
        Finds.Nothing(Find.Text("aaa"));
        Finds.OneWidget(Find.Text("bbb"));
        Assert.Equal(2, buildCount);
        Assert.Equal(3, paintCount);
        Assert.Equal(new Offset(60.0, 60.0), mostRecentOffset);
    }

    [Fact(DisplayName = "LayoutBuilder in a subtree that skips layout does not throw during the initial treewalk")]
    public void LayoutBuilderInASubtreeThatSkipsLayoutDoesNotThrowDuringTheInitialTreewalk()
    {
        using FrameworkDartTester tester = CreateTester();
        var overlayEntry1 = new OverlayEntry(
            maintainState: true,
            builder: context => new LayoutBuilder(builder: (context, constraints) => new Placeholder()));
        // OverlayEntry2 obstructs OverlayEntry1 and forces it to skip layout.
        var overlayEntry2 = new OverlayEntry(opaque: true, canSizeOverlay: true, builder: context => new Container());
        AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(initialEntries: [overlayEntry1, overlayEntry2]))));
        tester.Owner.Reassemble(tester.Root);
        tester.Pump();
        tester.Owner.Reassemble(tester.Root);
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "LayoutBuilder in a subtree that skips layout does not rebuild during the initial treewalk")]
    public void LayoutBuilderInASubtreeThatSkipsLayoutDoesNotRebuildDuringTheInitialTreewalk()
    {
        using FrameworkDartTester tester = CreateTester();
        bool rebuilt = false;
        var layoutBuilder = new LayoutBuilder(builder: (context, constraints) =>
        {
            rebuilt = true;
            return new Placeholder();
        });
        var overlayEntry1 = new OverlayEntry(maintainState: true, builder: context => layoutBuilder);
        // OverlayEntry2 obstructs OverlayEntry1 and forces it to skip layout.
        var overlayEntry2 = new OverlayEntry(opaque: true, canSizeOverlay: true, builder: context => new Container());
        AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(initialEntries: [overlayEntry1, overlayEntry2]))));

        Element layoutBuilderElement = tester.Element(Find.ByWidget(layoutBuilder, skipOffstage: false));
        layoutBuilderElement.MarkNeedsBuild();
        tester.Pump();
        Assert.False(rebuilt);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "LayoutBuilder in a subtree that skips layout still rebuilds")]
    public void LayoutBuilderInASubtreeThatSkipsLayoutStillRebuilds()
    {
        using FrameworkDartTester tester = CreateTester();
        bool rebuilt = false;
        var layoutBuilder = new LayoutBuilder(builder: (context, constraints) =>
        {
            rebuilt = true;
            return new Placeholder();
        });
        var overlayEntry1 = new OverlayEntry(
            maintainState: true,
            canSizeOverlay: true,
            builder: context => layoutBuilder);
        // OverlayEntry2 obstructs OverlayEntry1 and forces it to skip layout.
        var overlayEntry2 = new OverlayEntry(
            opaque: true,
            canSizeOverlay: true,
            builder: context => new Placeholder());
        AddTearDown(() => DartMatchers.Also(
            overlayEntry1,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        AddTearDown(() => DartMatchers.Also(
            overlayEntry2,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnconstrainedBox(child: new Overlay(initialEntries: [overlayEntry1]))));
        tester.State<OverlayState>(Find.ByType<Overlay>()).Insert(overlayEntry2);
        tester.Pump();

        rebuilt = false;
        Element layoutBuilderElement = tester.Element(Find.ByWidget(layoutBuilder, skipOffstage: false));
        layoutBuilderElement.MarkNeedsBuild();
        Assert.False(rebuilt);
        tester.Pump();
        Assert.True(rebuilt);
    }

    [Fact(DisplayName = "LayoutBuilder does not crash when it becomes kept-alive")]
    public void LayoutBuilderDoesNotCrashWhenItBecomesKeptAlive()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var controller = new TextEditingController();
        Widget layoutBuilderWithParent = new SizedBox(
            key: new LabeledGlobalKey<State>(null),
            child: new LayoutBuilder(builder: (_, _) =>
            {
                // The text field keeps the widget alive in the SliverList.
                return new EditableText(
                    focusNode: focusNode,
                    backgroundCursorColor: new Color(0xFFFFFFFF),
                    cursorColor: new Color(0xFFFFFFFF),
                    style: new TextStyle(),
                    controller: controller);
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    SliverList.FromChildren(
                        addRepaintBoundaries: false,
                        addSemanticIndexes: false,
                        children: [new SizedBox(height: 60.0), layoutBuilderWithParent]),
                ])));
        focusNode.RequestFocus();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    SliverList.FromChildren(
                        addRepaintBoundaries: false,
                        addSemanticIndexes: false,
                        children: [new SizedBox(height: 6000.0), layoutBuilderWithParent]),
                ])));
    }

    private sealed class SmartLayoutBuilder : ConstrainedLayoutBuilder<BoxConstraints>
    {
        public string Text { get; }

        public double OffsetPercentage { get; }

        public Action<Offset> OnChildWasPainted { get; }

        public SmartLayoutBuilder(
            string text,
            double offsetPercentage,
            Action<Offset> onChildWasPainted,
            Func<BuildContext, BoxConstraints, Widget> builder) : base(builder: builder)
        {
            Text = text;
            OffsetPercentage = offsetPercentage;
            OnChildWasPainted = onChildWasPainted;
        }

        protected internal override bool UpdateShouldRebuild(AbstractLayoutBuilder<BoxConstraints> oldWidget)
        {
            // Because this is a private widget and thus local to this file, we know
            // that only the [text] property affects the builder; the other properties
            // only affect painting.
            return Text != ((SmartLayoutBuilder)oldWidget).Text;
        }

        public override RenderSmartLayoutBuilder CreateRenderObject(BuildContext context)
        {
            return new RenderSmartLayoutBuilder(
                offsetPercentage: OffsetPercentage,
                onChildWasPainted: OnChildWasPainted);
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderSmartLayoutBuilder)renderObject).OffsetPercentage = OffsetPercentage;
            ((RenderSmartLayoutBuilder)renderObject).OnChildWasPainted = OnChildWasPainted;
        }
    }

    private sealed class RenderSmartLayoutBuilder : RenderProxyBox, IRenderAbstractLayoutBuilder<BoxConstraints>
    {
        public Action? LayoutBuilderCallback { get; set; }

        public BoxConstraints LayoutInfo => Constraints;

        private double _offsetPercentage;

        public Action<Offset> OnChildWasPainted { get; set; }

        public RenderSmartLayoutBuilder(double offsetPercentage, Action<Offset> onChildWasPainted)
        {
            OnChildWasPainted = onChildWasPainted;
            _offsetPercentage = offsetPercentage;
        }

        public double OffsetPercentage
        {
            get => _offsetPercentage;
            set
            {
                if (value != _offsetPercentage)
                {
                    _offsetPercentage = value;
                    MarkNeedsPaint();
                }
            }
        }

        protected override bool SizedByParent => true;

        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return constraints.Biggest;
        }

        protected override void PerformLayout()
        {
            RunLayoutCallback();
            Child?.Layout(Constraints);
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
            if (Child != null)
            {
                var extraOffset = new Offset(Size.Width * OffsetPercentage, Size.Height * OffsetPercentage);
                context.PaintChild(Child!, offset + extraOffset);
                OnChildWasPainted(extraOffset);
            }
        }
    }

    private sealed class LayoutSpy : LeafRenderObjectWidget
    {
        public LayoutSpy()
        {
        }

        public override LeafRenderObjectElement CreateElement() => new LayoutSpyElement(this);

        public override RenderObject CreateRenderObject(BuildContext context) => new RenderLayoutSpy();
    }

    private sealed class LayoutSpyElement : LeafRenderObjectElement
    {
        public LayoutSpyElement(LeafRenderObjectWidget widget) : base(widget: widget)
        {
        }
    }

    private sealed class RenderLayoutSpy : RenderBox
    {
        public int PerformLayoutCount { get; set; } = 0;

        public int PerformResizeCount { get; set; } = 0;

        protected override bool SizedByParent => true;

        protected override void PerformResize()
        {
            PerformResizeCount += 1;
            Size = Constraints.Biggest;
        }

        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return constraints.Biggest;
        }

        protected override void PerformLayout()
        {
            PerformLayoutCount += 1;
        }
    }
}
