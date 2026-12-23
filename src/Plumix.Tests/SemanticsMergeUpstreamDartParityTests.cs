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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_merge_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsMergeUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName = "MergeSemantics")]
    public void MergeSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        // not merged
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Row(
                children:
                [
                    new Semantics(container: true, child: new Text("test1")),
                    new Semantics(container: true, child: new Text("test2")),
                ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(id: 1, label: "test1"),
                    TestSemantics.RootChild(id: 2, label: "test2"),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        // merged
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Row(
                children:
                [
                    new Semantics(container: true, child: new Text("test1")),
                    new Semantics(container: true, child: new Text("test2")),
                ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [TestSemantics.RootChild(id: 3, label: "test1\n" + "test2")]),
            ignoreRect: true,
            ignoreTransform: true);

        // not merged
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Row(
                children:
                [
                    new Semantics(container: true, child: new Text("test1")),
                    new Semantics(container: true, child: new Text("test2")),
                ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(id: 6, label: "test1"),
                    TestSemantics.RootChild(id: 7, label: "test2"),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "MergeSemantics works if other nodes are implicitly merged into its node")]
    public void MergeSemanticsWorksIfOtherNodesAreImplicitlyMergedIntoItsNode()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                selected: true,
                child: new Row(
                    children:
                    [
                        new Semantics(container: true, child: new Text("test1")),
                        new Semantics(container: true, child: new Text("test2")),
                    ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected,
                        label: "test1\n" + "test2"),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "LinkUri from child is passed up to the parent when merging nodes")]
    public void LinkUriFromChildIsPassedUpToTheParentWhenMergingNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        Uri uri = new Uri("https://flutter.com");
        const string label = "test1";
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                linkUrl: uri,
                link: true,
                child: new Semantics(
                    button: true,
                    enabled: true,
                    focusable: true,
                    child: new Focus(
                        onFocusChange: value => { },
                        child: new GestureDetector(onTap: () => { }, child: new Text(label))))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        linkUrl: uri,
                        flags: SemanticsFlags.IsButton
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.IsLink,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: label),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "MergeSemantics with child delegate")]
    public void MergeSemanticsWithChildDelegate()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        ChildSemanticsConfigurationsResult Delegate(List<SemanticsConfiguration> configs)
        {
            var builder = new ChildSemanticsConfigurationsResultBuilder();
            List<SemanticsConfiguration> sibling = [];
            foreach (var config in configs)
            {
                if (config.Value == "123")
                {
                    builder.MarkAsMergeUp(config);
                }
                else
                {
                    sibling.Add(config);
                }
            }
            builder.MarkAsSiblingMergeGroup(sibling);
            return builder.Build();
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                label: "Room Height",
                child: new TestConfigDelegate(
                    @delegate: Delegate,
                    child: new Column(
                        children:
                        [
                            new Semantics(label: "height", child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(value: "123", child: new SizedBox(width: 100.0, height: 100.0)),
                            new Semantics(label: "feet", child: new SizedBox(width: 100.0, height: 100.0)),
                        ]))))));

        SemanticsNode node = tester.GetSemantics(Find.ByType<MergeSemantics>());
        SemanticsData data = node.GetSemanticsData();
        Assert.Equal("Room Height\n" + "height\n" + "feet", data.Label);
        Assert.Equal("123", data.Value);

        semantics.Dispose();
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
