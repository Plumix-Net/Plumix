using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/slivers_keepalive_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliversKeepaliveDartParityTests
{
    [Fact(DisplayName = "Sliver with keep alive without key - should dispose after reordering")]
    public void SliverWithKeepAliveWithoutKeyShouldDisposeAfterReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", keepAlive: true),
            new WidgetTest1(text: "child 1", keepAlive: true),
            new WidgetTest2(text: "child 2", keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 0", skipOffstage: false));

        Assert.True(state0.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver without keep alive without key - should dispose after reordering")]
    public void SliverWithoutKeepAliveWithoutKeyShouldDisposeAfterReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0"),
            new WidgetTest1(text: "child 1"),
            new WidgetTest2(text: "child 2"),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 0", skipOffstage: false));

        Assert.True(state0.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver without keep alive with key - should dispose after reordering")]
    public void SliverWithoutKeepAliveWithKeyShouldDisposeAfterReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new LabeledGlobalKey<State>(null)),
            new WidgetTest1(text: "child 1", key: new LabeledGlobalKey<State>(null)),
            new WidgetTest2(text: "child 2", key: new LabeledGlobalKey<State>(null)),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 0", skipOffstage: false));

        Assert.True(state0.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver with keep alive with key - should not dispose after reordering")]
    public void SliverWithKeepAliveWithKeyShouldNotDisposeAfterReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new LabeledGlobalKey<State>(null), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new LabeledGlobalKey<State>(null), keepAlive: true),
            new WidgetTest2(text: "child 2", key: new LabeledGlobalKey<State>(null), keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));
        Assert.False(state0.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver with keep alive with Unique key - should not dispose after reordering")]
    public void SliverWithKeepAliveWithUniqueKeyShouldNotDisposeAfterReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new UniqueKey(), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new UniqueKey(), keepAlive: true),
            new WidgetTest2(text: "child 2", key: new UniqueKey(), keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));
        Assert.False(state0.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver with keep alive with Value key - should not dispose after reordering")]
    public void SliverWithKeepAliveWithValueKeyShouldNotDisposeAfterReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new ValueKey<int>(0), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new ValueKey<int>(1), keepAlive: true),
            new WidgetTest2(text: "child 2", key: new ValueKey<int>(2), keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));
        Assert.False(state0.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver complex case 1")]
    public void SliverComplexCase1()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new LabeledGlobalKey<State>(null), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new LabeledGlobalKey<State>(null), keepAlive: true),
            new WidgetTest2(text: "child 2", keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest1State state1 = tester.State<WidgetTest1State>(Find.ByType<WidgetTest1>());
        Finds.OneWidget(Find.Text("child 1"));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 1, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        Finds.OneWidget(Find.Text("child 0"));
        Finds.OneWidget(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        Assert.False(state0.HasBeenDisposed);
        Assert.False(state1.HasBeenDisposed);
        // Child 2 does not have a key.
        Assert.True(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver complex case 2")]
    public void SliverComplexCase2()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new LabeledGlobalKey<State>(null), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new UniqueKey()),
            new WidgetTest2(text: "child 2", keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        WidgetTest1State state1 = tester.State<WidgetTest1State>(Find.ByType<WidgetTest1>());
        Finds.OneWidget(Find.Text("child 1"));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 1, 2);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildListTest(children: childList));
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        Assert.False(state0.HasBeenDisposed);
        Assert.True(state1.HasBeenDisposed);
        Assert.True(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "Sliver with SliverChildBuilderDelegate")]
    public void SliverWithSliverChildBuilderDelegate()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new UniqueKey(), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new LabeledGlobalKey<State>(null)),
            new WidgetTest2(text: "child 2", keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildBuilderTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildBuilderTest(children: childList));
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 2"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildBuilderTest(children: childList));
        WidgetTest1State state1 = tester.State<WidgetTest1State>(Find.ByType<WidgetTest1>());
        Finds.OneWidget(Find.Text("child 1"));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 1, 2);
        tester.PumpWidget(new SwitchingChildBuilderTest(children: childList));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.OneWidget(Find.Text("child 0", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildBuilderTest(children: childList));
        Finds.OneWidget(Find.Text("child 0"));
        Finds.Nothing(Find.Text("child 1", skipOffstage: false));
        Finds.Nothing(Find.Text("child 2", skipOffstage: false));

        Assert.False(state0.HasBeenDisposed);
        Assert.True(state1.HasBeenDisposed);
        Assert.True(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "SliverFillViewport should not dispose widget with key during in screen reordering")]
    public void SliverFillViewportShouldNotDisposeWidgetWithKeyDuringInScreenReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new UniqueKey(), keepAlive: true),
            new WidgetTest1(text: "child 1", key: new UniqueKey()),
            new WidgetTest2(text: "child 2", keepAlive: true),
        ];
        tester.PumpWidget(new SwitchingChildListTest(viewportFraction: 0.1, children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        WidgetTest1State state1 = tester.State<WidgetTest1State>(Find.ByType<WidgetTest1>());
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.OneWidget(Find.Text("child 2"));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingChildListTest(viewportFraction: 0.1, children: childList));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildListTest(viewportFraction: 0.1, children: childList));

        childList = CreateSwitchedChildList(childList, 1, 2);
        tester.PumpWidget(new SwitchingChildListTest(viewportFraction: 0.1, children: childList));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingChildListTest(viewportFraction: 0.1, children: childList));

        Assert.False(state0.HasBeenDisposed);
        Assert.False(state1.HasBeenDisposed);
        Assert.True(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "SliverList should not dispose widget with key during in screen reordering")]
    public void SliverListShouldNotDisposeWidgetWithKeyDuringInScreenReordering()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new UniqueKey(), keepAlive: true),
            new WidgetTest1(text: "child 1", keepAlive: true),
            new WidgetTest2(text: "child 2", key: new UniqueKey()),
        ];
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        WidgetTest1State state1 = tester.State<WidgetTest1State>(Find.ByType<WidgetTest1>());
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.OneWidget(Find.Text("child 2"));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));

        childList = CreateSwitchedChildList(childList, 1, 2);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));

        childList = CreateSwitchedChildList(childList, 1, 2);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));

        childList = CreateSwitchedChildList(childList, 0, 2);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));

        childList = CreateSwitchedChildList(childList, 0, 1);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));
        Assert.False(state0.HasBeenDisposed);
        Assert.True(state1.HasBeenDisposed);
        Assert.False(state2.HasBeenDisposed);
    }

    [Fact(DisplayName = "SliverList remove child from child list")]
    public void SliverListRemoveChildFromChildList()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> childList =
        [
            new WidgetTest0(text: "child 0", key: new UniqueKey(), keepAlive: true),
            new WidgetTest1(text: "child 1", keepAlive: true),
            new WidgetTest2(text: "child 2", key: new UniqueKey()),
        ];
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));
        WidgetTest0State state0 = tester.State<WidgetTest0State>(Find.ByType<WidgetTest0>());
        WidgetTest1State state1 = tester.State<WidgetTest1State>(Find.ByType<WidgetTest1>());
        WidgetTest2State state2 = tester.State<WidgetTest2State>(Find.ByType<WidgetTest2>());
        Finds.OneWidget(Find.Text("child 0"));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.OneWidget(Find.Text("child 2"));

        childList = CreateSwitchedChildList(childList, 0, 1);
        childList.RemoveAt(2);
        tester.PumpWidget(new SwitchingSliverListTest(children: childList));
        Finds.OneWidget(Find.Text("child 0"));
        Finds.OneWidget(Find.Text("child 1"));
        Finds.Nothing(Find.Text("child 2"));
        Assert.False(state0.HasBeenDisposed);
        Assert.True(state1.HasBeenDisposed);
        Assert.True(state2.HasBeenDisposed);
    }

    private static List<Widget> CreateSwitchedChildList(List<Widget> childList, int i, int j)
    {
        Widget w = childList[i];
        childList[i] = childList[j];
        childList[j] = w;
        return childList.ToList();
    }

    private sealed class SwitchingChildBuilderTest : StatefulWidget
    {
        public List<Widget> Children { get; }

        public SwitchingChildBuilderTest(List<Widget> children, Key? key = null) : base(key: key)
        {
            Children = children;
        }

        public override State CreateState() => new SwitchingChildBuilderTestState();
    }

    private sealed class SwitchingChildBuilderTestState : State<SwitchingChildBuilderTest>
    {
        public List<Widget> Children { get; set; } = null!;

        private Dictionary<Key, int> _mapKeyToIndex = null!;

        public override void InitState()
        {
            base.InitState();
            Children = Widget.Children;
            _mapKeyToIndex = new Dictionary<Key, int>();
            for (int index = 0; index < Children.Count; index += 1)
            {
                Key? key = Children[index].Key;
                if (key != null)
                {
                    _mapKeyToIndex[key] = index;
                }
            }
        }

        public override void DidUpdateWidget(SwitchingChildBuilderTest oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (oldWidget.Children != Widget.Children)
            {
                Children = Widget.Children;
                _mapKeyToIndex = new Dictionary<Key, int>();
                for (int index = 0; index < Children.Count; index += 1)
                {
                    Key? key = Children[index].Key;
                    if (key != null)
                    {
                        _mapKeyToIndex[key] = index;
                    }
                }
            }
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new SizedBox(
                    height: 100.0,
                    child: new CustomScrollView(
                        cacheExtent: 0.0,
                        slivers:
                        [
                            new SliverFillViewport(@delegate: new SliverChildBuilderDelegate(
                                (context, index) => Children[index],
                                childCount: Children.Count,
                                findChildIndexCallback: key => _mapKeyToIndex.GetValueOrDefault(key, -1))),
                        ]))));
        }
    }

    private sealed class SwitchingChildListTest : StatelessWidget
    {
        public List<Widget> Children { get; }

        public double ViewportFraction { get; }

        public SwitchingChildListTest(List<Widget> children, double viewportFraction = 1.0,
            Key? key = null) : base(key: key)
        {
            Children = children;
            ViewportFraction = viewportFraction;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new SizedBox(
                    height: 100.0,
                    child: new CustomScrollView(
                        cacheExtent: 0.0,
                        slivers:
                        [
                            new SliverFillViewport(
                                viewportFraction: ViewportFraction,
                                @delegate: new SliverChildListDelegate(Children)),
                        ]))));
        }
    }

    private sealed class SwitchingSliverListTest : StatelessWidget
    {
        public List<Widget> Children { get; }

        public SwitchingSliverListTest(List<Widget> children, Key? key = null) : base(key: key)
        {
            Children = children;
        }

        public override Widget Build(BuildContext context)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new SizedBox(
                    height: 100.0,
                    child: new CustomScrollView(
                        cacheExtent: 0.0,
                        slivers: [new SliverList(new SliverChildListDelegate(Children))]))));
        }
    }

    private sealed class WidgetTest0 : StatefulWidget
    {
        public string Text { get; }

        public bool KeepAlive { get; }

        public WidgetTest0(string text, bool keepAlive = false, Key? key = null) : base(key: key)
        {
            Text = text;
            KeepAlive = keepAlive;
        }

        public override State CreateState() => new WidgetTest0State();
    }

    private sealed class WidgetTest0State : AutomaticKeepAliveClientMixin<WidgetTest0>
    {
        public bool HasBeenDisposed { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            return new Text(Widget.Text);
        }

        public override void Dispose()
        {
            HasBeenDisposed = true;
            base.Dispose();
        }

        protected override bool WantKeepAlive => Widget.KeepAlive;
    }

    private sealed class WidgetTest1 : StatefulWidget
    {
        public string Text { get; }

        public bool KeepAlive { get; }

        public WidgetTest1(string text, bool keepAlive = false, Key? key = null) : base(key: key)
        {
            Text = text;
            KeepAlive = keepAlive;
        }

        public override State CreateState() => new WidgetTest1State();
    }

    private sealed class WidgetTest1State : AutomaticKeepAliveClientMixin<WidgetTest1>
    {
        public bool HasBeenDisposed { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            return new Text(Widget.Text);
        }

        public override void Dispose()
        {
            HasBeenDisposed = true;
            base.Dispose();
        }

        protected override bool WantKeepAlive => Widget.KeepAlive;
    }

    private sealed class WidgetTest2 : StatefulWidget
    {
        public string Text { get; }

        public bool KeepAlive { get; }

        public WidgetTest2(string text, bool keepAlive = false, Key? key = null) : base(key: key)
        {
            Text = text;
            KeepAlive = keepAlive;
        }

        public override State CreateState() => new WidgetTest2State();
    }

    private sealed class WidgetTest2State : AutomaticKeepAliveClientMixin<WidgetTest2>
    {
        public bool HasBeenDisposed { get; set; } = false;

        public override Widget Build(BuildContext context)
        {
            return new Text(Widget.Text);
        }

        public override void Dispose()
        {
            HasBeenDisposed = true;
            base.Dispose();
        }

        protected override bool WantKeepAlive => Widget.KeepAlive;
    }
}
