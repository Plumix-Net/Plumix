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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_child_configs_delegate_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsChildConfigsDelegateUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MergeSemantics + sibling merge group on update")]
    public void MergeSemanticsWithASiblingMergeGroupOnUpdate()
    {
        using FrameworkDartTester tester = CreateTester();
        using var semantics = new SemanticsTester(tester);
        var first = new SemanticsTag("1");
        var second = new SemanticsTag("2");
        var third = new SemanticsTag("3");
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            List<SemanticsConfiguration> sibling = [];
            foreach (SemanticsConfiguration config in configs)
            {
                if (config.TagsChildrenWith(first) || config.TagsChildrenWith(third))
                {
                    sibling.Add(config);
                }
                else
                {
                    builder.MarkAsMergeUp(config);
                }
            }

            builder.MarkAsSiblingMergeGroup(sibling);
            return builder.Build();
        }

        Widget Item(string label, SemanticsTag tag) =>
            new Semantics(label: label, tagForChildren: tag, child: new SizedBox(width: 100.0, height: 100.0));

        Widget BuildTree(string label) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                label: "parent",
                child: new TestConfigDelegate(
                    @delegate: Delegate,
                    child: new Column(children: [Item(label, first), Item("2", second), Item("3", third)])))));

        tester.PumpWidget(BuildTree("1"));
        // The second update must keep the cached sibling nodes merged into their parent.
        tester.PumpWidget(BuildTree("1 updated"));

        Assert.Null(tester.TakeException());
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [TestSemantics.RootChild(label: "parent\n2\n1 updated\n3")]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
    }

    [Fact(DisplayName = "Semantics can merge sibling group")]
    public void SemanticsCanMergeSiblingGroup()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var first = new SemanticsTag("1");
        var second = new SemanticsTag("2");
        var third = new SemanticsTag("3");
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            Assert.Equal(3, configs.Count);
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            List<SemanticsConfiguration> sibling = [];
            // Merge first and third
            foreach (var config in configs)
            {
                if (config.TagsChildrenWith(first) || config.TagsChildrenWith(third))
                {
                    sibling.Add(config);
                }
                else
                {
                    builder.MarkAsMergeUp(config);
                }
            }
            builder.MarkAsSiblingMergeGroup(sibling);
            return builder.Build();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "parent",
                child: new TestConfigDelegate(
                    @delegate: Delegate,
                    child: new Column(
                        children:
                        [
                            new Semantics(
                                label: "1",
                                tagForChildren: first,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "2",
                                tagForChildren: second,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "3",
                                tagForChildren: third,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(label: "parent\n" + "2"),
                    TestSemantics.RootChild(label: "1\n" + "3"),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics can drop semantics config")]
    public void SemanticsCanDropSemanticsConfig()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var first = new SemanticsTag("1");
        var second = new SemanticsTag("2");
        var third = new SemanticsTag("3");
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            // Merge first and third
            foreach (var config in configs)
            {
                if (config.TagsChildrenWith(first) || config.TagsChildrenWith(third))
                {
                    continue;
                }
                builder.MarkAsMergeUp(config);
            }
            return builder.Build();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "parent",
                child: new TestConfigDelegate(
                    @delegate: Delegate,
                    child: new Column(
                        children:
                        [
                            new Semantics(
                                label: "1",
                                tagForChildren: first,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "2",
                                tagForChildren: second,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "3",
                                tagForChildren: third,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [TestSemantics.RootChild(label: "parent\n" + "2")]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Semantics throws when mark the same config twice case 1")]
    public void SemanticsThrowsWhenMarkTheSameConfigTwiceCase1()
    {
        using FrameworkDartTester tester = CreateTester();
        var first = new SemanticsTag("1");
        var second = new SemanticsTag("2");
        var third = new SemanticsTag("3");
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            // Marks the same one twice.
            builder.MarkAsMergeUp(configs[0]);
            builder.MarkAsMergeUp(configs[0]);
            return builder.Build();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "parent",
                child: new TestConfigDelegate(
                    @delegate: Delegate,
                    child: new Column(
                        children:
                        [
                            new Semantics(
                                label: "1",
                                tagForChildren: first,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "2",
                                tagForChildren: second,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "3",
                                tagForChildren: third,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "Semantics throws when mark the same config twice case 2")]
    public void SemanticsThrowsWhenMarkTheSameConfigTwiceCase2()
    {
        using FrameworkDartTester tester = CreateTester();
        var first = new SemanticsTag("1");
        var second = new SemanticsTag("2");
        var third = new SemanticsTag("3");
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            // Marks the same one twice.
            builder.MarkAsMergeUp(configs[0]);
            builder.MarkAsSiblingMergeGroup([configs[0]]);
            return builder.Build();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "parent",
                child: new TestConfigDelegate(
                    @delegate: Delegate,
                    child: new Column(
                        children:
                        [
                            new Semantics(
                                label: "1",
                                tagForChildren: first,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "2",
                                tagForChildren: second,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(
                                label: "3",
                                tagForChildren: third,
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "RenderObject with semantics child delegate will mark correct boundary dirty")]
    public void RenderObjectWithSemanticsChildDelegateWillMarkCorrectBoundaryDirty()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new UniqueKey();
        var boundaryParent = new UniqueKey();
        var grandBoundaryParent = new UniqueKey();
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            configs.ForEach(builder.MarkAsMergeUp);
            return builder.Build();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MarkSemanticsDirtySpy(
                key: grandBoundaryParent,
                child: new MarkSemanticsDirtySpy(
                    key: boundaryParent,
                    child: new TestConfigDelegate(
                        @delegate: Delegate,
                        child: new Column(
                            children:
                            [
                                new Semantics(
                                    label: "label",
                                    child: new MarkSemanticsDirtySpy(key: inner, child: new Text("inner"))),
                            ]))))));

        RenderMarkSemanticsDirtySpy innerObject = tester.RenderObject<RenderMarkSemanticsDirtySpy>(Find.ByKey(inner));
        RenderTestConfigDelegate objectWithDelegate = tester.RenderObject<RenderTestConfigDelegate>(
            Find.ByType<TestConfigDelegate>());
        RenderMarkSemanticsDirtySpy boundaryParentObject = tester.RenderObject<RenderMarkSemanticsDirtySpy>(Find.ByKey(
            boundaryParent));
        RenderMarkSemanticsDirtySpy grandBoundaryParentObject =
            tester.RenderObject<RenderMarkSemanticsDirtySpy>(Find.ByKey(
            grandBoundaryParent));
        void ResetBuildState()
        {
            innerObject.HasRebuildSemantics = false;
            boundaryParentObject.HasRebuildSemantics = false;
            grandBoundaryParentObject.HasRebuildSemantics = false;
        }

        // Sanity check
        Assert.True(innerObject.HasRebuildSemantics);
        Assert.True(boundaryParentObject.HasRebuildSemantics);
        Assert.True(grandBoundaryParentObject.HasRebuildSemantics);
        ResetBuildState();

        innerObject.MarkNeedsSemanticsUpdate();
        tester.Pump();
        // Inner boundary should not trigger rebuild above it.
        Assert.True(innerObject.HasRebuildSemantics);
        Assert.False(boundaryParentObject.HasRebuildSemantics);
        Assert.False(grandBoundaryParentObject.HasRebuildSemantics);
        ResetBuildState();

        objectWithDelegate.MarkNeedsSemanticsUpdate();
        tester.Pump();
        // object with delegate rebuilds up to grand parent boundary;
        Assert.True(boundaryParentObject.HasRebuildSemantics);
        Assert.True(grandBoundaryParentObject.HasRebuildSemantics);
        ResetBuildState();

        boundaryParentObject.MarkNeedsSemanticsUpdate();
        tester.Pump();
        // Render objects in between child delegate and grand boundary parent does
        // not mark the grand boundary parent dirty because it should not change the
        // generated sibling nodes.
        Assert.True(boundaryParentObject.HasRebuildSemantics);
        Assert.False(grandBoundaryParentObject.HasRebuildSemantics);
    }

    private sealed class MarkSemanticsDirtySpy : SingleChildRenderObjectWidget
    {
        public MarkSemanticsDirtySpy(Key? key = null, Widget? child = null) : base(key: key, child: child)
        {
        }

        public override RenderMarkSemanticsDirtySpy CreateRenderObject(BuildContext context) =>
            new RenderMarkSemanticsDirtySpy();
    }

    private sealed class RenderMarkSemanticsDirtySpy : RenderProxyBox
    {
        public bool HasRebuildSemantics { get; set; } = false;

        public RenderMarkSemanticsDirtySpy()
        {
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            config.IsSemanticBoundary = true;
        }

        protected override void AssembleSemanticsNode(
            SemanticsNode node,
            SemanticsConfiguration config,
            IReadOnlyList<SemanticsNode> children)
        {
            HasRebuildSemantics = true;
            base.AssembleSemanticsNode(node, config, children);
        }
    }

    private sealed class TestConfigDelegate : SingleChildRenderObjectWidget
    {
        public ChildSemanticsConfigurationsDelegate Delegate { get; }

        public TestConfigDelegate(
            ChildSemanticsConfigurationsDelegate @delegate,
            Key? key = null,
            Widget? child = null) : base(key: key, child: child)
        {
            Delegate = @delegate;
        }

        public override RenderTestConfigDelegate CreateRenderObject(BuildContext context) =>
            new RenderTestConfigDelegate(
            @delegate: Delegate);

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderTestConfigDelegate)renderObject).Delegate = Delegate;
        }
    }

    private sealed class RenderTestConfigDelegate : RenderProxyBox
    {
        private ChildSemanticsConfigurationsDelegate? _delegate;

        public RenderTestConfigDelegate(ChildSemanticsConfigurationsDelegate? @delegate = null)
        {
            _delegate = @delegate;
        }

        public ChildSemanticsConfigurationsDelegate? Delegate
        {
            get => _delegate;
            set
            {
                if (value != _delegate)
                {
                    MarkNeedsSemanticsUpdate();
                }
                _delegate = value;
            }
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            config.ChildConfigurationsDelegate = Delegate;
        }
    }
}
