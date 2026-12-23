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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [DebugOnlyFact(DisplayName = "Semantics shutdown and restart")]
    public void SemanticsShutdownAndRestart()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        SetUp();
        SemanticsTester? semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children: [TestSemantics.RootChild(label: "test1", textDirection: TextDirection.Ltr)]);

        tester.PumpWidget(new Semantics(label: "test1", textDirection: TextDirection.Ltr, child: new Container()));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);

        semantics.Dispose();
        semantics = null;

        Assert.False(tester.Binding.HasScheduledFrame);
        semantics = new SemanticsTester(tester);
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics tag only applies to immediate child")]
    public void SemanticsTagOnlyAppliesToImmediateChild()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    new SingleChildScrollView(child: new Column(
                        children: [new Container(padding: EdgeInsets.Only(top: 20.0)), new Text("label")])),
                ])));

        Assert.False(semantics.IncludesNodeWith(
            flags: SemanticsFlags.HasImplicitScrolling,
            tags: new HashSet<SemanticsTag>((SemanticsTag[])[RenderViewport.UseTwoPaneSemantics])));

        tester.Pump();
        // Semantics should stay the same after a frame update.
        Assert.False(semantics.IncludesNodeWith(
            flags: SemanticsFlags.HasImplicitScrolling,
            tags: new HashSet<SemanticsTag>((SemanticsTag[])[RenderViewport.UseTwoPaneSemantics])));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics tooltip")]
    public void SemanticsTooltip()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children: [TestSemantics.RootChild(tooltip: "test1", textDirection: TextDirection.Ltr)]);

        tester.PumpWidget(new Semantics(tooltip: "test1", textDirection: TextDirection.Ltr));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Detach and reattach assert")]
    public void DetachAndReattachAssert()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "test1",
                child: new Semantics(key: key, container: true, label: "test2a", child: new Container()))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [TestSemantics.RootChild(label: "test1", children: [new TestSemantics(label: "test2a")])]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "test1",
                child: new Semantics(
                    container: true,
                    label: "middle",
                    child: new Semantics(key: key, container: true, label: "test2b", child: new Container())))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        label: "test1",
                        children: [new TestSemantics(label: "middle", children: [new TestSemantics(label: "test2b")])]),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "different locale will not merge")]
    public void DifferentLocaleWillNotMerge()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                localeForSubtree: new Locale("AB", "CD"),
                child: new Semantics(
                    key: key,
                    localeForSubtree: new Locale("DE", "FG"),
                    child: new SizedBox(width: 10.0, height: 10.0)))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        locale: new Locale("AB", "CD"),
                        children: [new TestSemantics(locale: new Locale("DE", "FG"))]),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics and Directionality - cannot override RTL with LTR")]
    public void SemanticsAndDirectionalityCannotOverrideRTLWithLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children: [TestSemantics.RootChild(label: "test1", textDirection: TextDirection.Ltr)]);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Semantics(label: "test1", textDirection: TextDirection.Ltr, child: new Container())));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics and Directionality - cannot override LTR with RTL")]
    public void SemanticsAndDirectionalityCannotOverrideLTRWithRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children: [TestSemantics.RootChild(label: "test1", textDirection: TextDirection.Rtl)]);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(label: "test1", textDirection: TextDirection.Rtl, child: new Container())));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics value and hint can merge")]
    public void SemanticsValueAndHintCanMerge()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                child: new Column(children: [new Semantics(hint: "hint"), new Semantics(value: "value")]))));

        var expectedSemantics = TestSemantics.Root(
            children: [TestSemantics.RootChild(hint: "hint", value: "value", textDirection: TextDirection.Ltr)]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics tagForChildren works")]
    public void SemanticsTagForChildrenWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                tagForChildren: new SemanticsTag("custom tag"),
                child: new Column(
                    children:
                    [
                        new Semantics(container: true, child: new Text("child 1")),
                        new Semantics(container: true, child: new Text("child 2")),
                    ]))));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    children:
                    [
                        new TestSemantics(
                            label: "child 1",
                            tags: [new SemanticsTag("custom tag")],
                            textDirection: TextDirection.Ltr),
                        new TestSemantics(
                            label: "child 2",
                            tags: [new SemanticsTag("custom tag")],
                            textDirection: TextDirection.Ltr),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true, ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Actions can be replaced without triggering semantics update")]
    public void ActionsCanBeReplacedWithoutTriggeringSemanticsUpdate()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);

        List<string> performedActions = [];

        tester.PumpWidget(new Semantics(container: true, onTap: () => performedActions.Add("first")));

        const int expectedId = 1;
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(id: expectedId, rect: TestSemantics.FullScreen, actions: SemanticsActions.Tap),
            ]);

        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;

        semantics.ExpectHasSemantics(expectedSemantics);
        semanticsOwner.PerformAction(expectedId, SemanticsActions.Tap);
        Assert.Equal(1, semanticsUpdateCount);
        Assert.Equal((string[])["first"], performedActions);

        semanticsUpdateCount = 0;
        performedActions.Clear();

        // Updating existing handler should not trigger semantics update
        tester.PumpWidget(new Semantics(container: true, onTap: () => performedActions.Add("second")));

        semantics.ExpectHasSemantics(expectedSemantics);
        semanticsOwner.PerformAction(expectedId, SemanticsActions.Tap);
        Assert.Equal(0, semanticsUpdateCount);
        Assert.Equal((string[])["second"], performedActions);

        semanticsUpdateCount = 0;
        performedActions.Clear();

        // Adding a handler works
        tester.PumpWidget(new Semantics(
            container: true,
            onTap: () => performedActions.Add("second"),
            onLongPress: () => performedActions.Add("longPress")));

        var expectedSemanticsWithLongPress = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: expectedId,
                    rect: TestSemantics.FullScreen,
                    actions: SemanticsActions.Tap | SemanticsActions.LongPress),
            ]);

        semantics.ExpectHasSemantics(expectedSemanticsWithLongPress);
        semanticsOwner.PerformAction(expectedId, SemanticsActions.LongPress);
        Assert.Equal(1, semanticsUpdateCount);
        Assert.Equal((string[])["longPress"], performedActions);

        semanticsUpdateCount = 0;
        performedActions.Clear();

        // Removing a handler works
        tester.PumpWidget(new Semantics(container: true, onTap: () => performedActions.Add("second")));

        semantics.ExpectHasSemantics(expectedSemantics);
        Assert.Equal(1, semanticsUpdateCount);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AccessiblityFocusBlockType.blockSubtree is applied to the subtree,")]
    public void AccessiblityFocusBlockTypeBlockSubtreeIsAppliedToTheSubtree()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Semantics(
            container: true,
            accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockSubtree,
            child: new Column(
                children:
                [
                    new Semantics(
                        container: true,
                        accessibilityFocusBlockType: AccessibilityFocusBlockType.None,
                        customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                        {
                            [new CustomSemanticsAction(label: "action1")] = () => { },
                        },
                        child: new SizedBox(width: 10.0, height: 10.0)),
                    new Semantics(
                        container: true,
                        customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                        {
                            [new CustomSemanticsAction(label: "action2")] = () => { },
                        },
                        child: new SizedBox(width: 10.0, height: 10.0)),
                ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.IsAccessibilityFocusBlocked,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                flags: SemanticsFlags.IsAccessibilityFocusBlocked,
                                actions: SemanticsActions.CustomAction),
                            new TestSemantics(
                                id: 3,
                                flags: SemanticsFlags.IsAccessibilityFocusBlocked,
                                actions: SemanticsActions.CustomAction),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AccessiblityFocusBlockType.blockNode is not applied to the subtree,")]
    public void AccessiblityFocusBlockTypeBlockNodeIsNotAppliedToTheSubtree()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Semantics(
            container: true,
            accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockNode,
            child: new Column(
                children:
                [
                    new Semantics(
                        container: true,
                        accessibilityFocusBlockType: AccessibilityFocusBlockType.None,
                        customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                        {
                            [new CustomSemanticsAction(label: "action1")] = () => { },
                        },
                        child: new SizedBox(width: 10.0, height: 10.0)),
                    new Semantics(
                        container: true,
                        customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                        {
                            [new CustomSemanticsAction(label: "action2")] = () => { },
                        },
                        child: new SizedBox(width: 10.0, height: 10.0)),
                ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.IsAccessibilityFocusBlocked,
                        children:
                        [
                            new TestSemantics(id: 2, actions: SemanticsActions.CustomAction),
                            new TestSemantics(id: 3, actions: SemanticsActions.CustomAction),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "MergeSemantics merges children with AccessiblityFocusBlockType.blockNode")]
    public void MergeSemanticsMergesChildrenWithAccessiblityFocusBlockTypeBlockNode()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Column(
                children:
                [
                    new Semantics(
                        container: true,
                        accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockNode,
                        label: "node1",
                        child: new SizedBox(width: 10.0, height: 10.0)),
                    new Semantics(container: true, label: "node2", child: new SizedBox(width: 10.0, height: 10.0)),
                ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.IsAccessibilityFocusBlocked,
                        label: "node1\n" + "node2"),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "AccessiblityFocusBlockType.blockNode doesnt merge up or merge down")]
    public void AccessiblityFocusBlockTypeBlockNodeDoesntMergeUpOrMergeDown()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "root",
                child: new Semantics(
                    accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockNode,
                    label: "semantics label 0",
                    child: new Column(
                        children:
                        [
                            new Semantics(label: "semantics label 1", child: new SizedBox(width: 10.0, height: 10.0)),
                            new Semantics(label: "semantics label 2", child: new SizedBox(width: 10.0, height: 10.0)),
                        ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        label: "root",
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                label: "semantics label 0",
                                flags: SemanticsFlags.IsAccessibilityFocusBlocked,
                                children:
                                [
                                    new TestSemantics(id: 3, label: "semantics label 1"),
                                    new TestSemantics(id: 4, label: "semantics label 2"),
                                ]),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AccessiblityFocusBlockType.blockSubtree doesnt merge up")]
    public void AccessiblityFocusBlockTypeBlockSubtreeDoesntMergeUp()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                label: "root",
                child: new Semantics(
                    accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockSubtree,
                    label: "semantics label 0",
                    child: new Column(
                        children:
                        [
                            new Semantics(label: "semantics label 1", child: new SizedBox(width: 10.0, height: 10.0)),
                            new Semantics(label: "semantics label 2", child: new SizedBox(width: 10.0, height: 10.0)),
                        ])))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        label: "root",
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                label: "semantics label 0\n" + "semantics label 1\n" + "semantics label 2",
                                flags: SemanticsFlags.IsAccessibilityFocusBlocked),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "accessibilityBlockType also blocks keyboard focus")]
    public void AccessibilityBlockTypeAlsoBlocksKeyboardFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        tester.PumpWidget(new Semantics(
            container: true,
            accessibilityFocusBlockType: AccessibilityFocusBlockType.BlockSubtree,
            focused: true,
            customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
            {
                [new CustomSemanticsAction(label: "action1")] = () => { },
            },
            child: new SizedBox(width: 10.0, height: 10.0)));

        SemanticsNode node = tester.GetSemantics(Find.ByType<Semantics>());
        Assert.True(node.GetSemanticsData().HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked));
        Assert.False(node.GetSemanticsData().HasFlag(SemanticsFlags.IsFocused | SemanticsFlags.IsFocusable));
    }

    [Fact(DisplayName = "Updating accessibilityFocusBlockType on parent updates children semantics")]
    public void UpdatingAccessibilityFocusBlockTypeOnParentUpdatesChildrenSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        Widget BuildFrame(AccessibilityFocusBlockType blockType)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Semantics(
                    container: true,
                    accessibilityFocusBlockType: blockType,
                    child: new Semantics(
                        container: true,
                        label: "child",
                        child: new SizedBox(width: 10.0, height: 10.0))));
        }

        tester.PumpWidget(BuildFrame(AccessibilityFocusBlockType.None));

        SemanticsNode child = tester.Semantics.Find(Find.BySemanticsLabel("child"));
        Assert.False(child.GetSemanticsData().HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked));
        Assert.False(child.Parent!.GetSemanticsData().HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked));

        // Rebuild with blockSubtree
        tester.PumpWidget(BuildFrame(AccessibilityFocusBlockType.BlockSubtree));

        child = tester.Semantics.Find(Find.BySemanticsLabel("child"));
        Assert.True(child.GetSemanticsData().HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked));
        Assert.True(child.Parent!.GetSemanticsData().HasFlag(SemanticsFlags.IsAccessibilityFocusBlocked));
    }

    [Fact(DisplayName = "Increased/decreased values are annotated")]
    public void IncreasedDecreasedValuesAreAnnotated()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                value: "10s",
                increasedValue: "11s",
                decreasedValue: "9s",
                onIncrease: () => { },
                onDecrease: () => { })));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        actions: SemanticsActions.Increase | SemanticsActions.Decrease,
                        textDirection: TextDirection.Ltr,
                        value: "10s",
                        increasedValue: "11s",
                        decreasedValue: "9s"),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics widgets built in a widget tree are sorted properly")]
    public void SemanticsWidgetsBuiltInAWidgetTreeAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                sortKey: new CustomSortKey(0.0),
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(sortKey: new CustomSortKey(3.0), child: new Text("Label 1")),
                        new Semantics(sortKey: new CustomSortKey(2.0), child: new Text("Label 2")),
                        new Semantics(
                            sortKey: new CustomSortKey(1.0),
                            explicitChildNodes: true,
                            child: new Row(
                                children:
                                [
                                    new Semantics(sortKey: new OrdinalSortKey(3.0), child: new Text("Label 3")),
                                    new Semantics(sortKey: new OrdinalSortKey(2.0), child: new Text("Label 4")),
                                    new Semantics(sortKey: new OrdinalSortKey(1.0), child: new Text("Label 5")),
                                ])),
                    ]))));
        Assert.Equal(1, semanticsUpdateCount);
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        children:
                        [
                            new TestSemantics(
                                id: 4,
                                children:
                                [
                                    new TestSemantics(id: 7, label: "Label 5", textDirection: TextDirection.Ltr),
                                    new TestSemantics(id: 6, label: "Label 4", textDirection: TextDirection.Ltr),
                                    new TestSemantics(id: 5, label: "Label 3", textDirection: TextDirection.Ltr),
                                ]),
                            new TestSemantics(id: 3, label: "Label 2", textDirection: TextDirection.Ltr),
                            new TestSemantics(id: 2, label: "Label 1", textDirection: TextDirection.Ltr),
                        ]),
                ]),
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics widgets built with explicit sort orders are sorted properly")]
    public void SemanticsWidgetsBuiltWithExplicitSortOrdersAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Row(
                children:
                [
                    new Semantics(sortKey: new CustomSortKey(3.0), child: new Text("Label 1")),
                    new Semantics(sortKey: new CustomSortKey(1.0), child: new Text("Label 2")),
                    new Semantics(sortKey: new CustomSortKey(2.0), child: new Text("Label 3")),
                ])));
        Assert.Equal(1, semanticsUpdateCount);
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(id: 2, label: "Label 2", textDirection: TextDirection.Ltr),
                    new TestSemantics(id: 3, label: "Label 3", textDirection: TextDirection.Ltr),
                    new TestSemantics(id: 1, label: "Label 1", textDirection: TextDirection.Ltr),
                ]),
            ignoreTransform: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics widgets without sort orders are sorted properly")]
    public void SemanticsWidgetsWithoutSortOrdersAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Label 1"),
                    new Text("Label 2"),
                    new Row(children: [new Text("Label 3"), new Text("Label 4"), new Text("Label 5")]),
                ])));
        Assert.Equal(1, semanticsUpdateCount);
        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    new TestSemantics(label: "Label 1", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 2", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 3", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 4", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 5", textDirection: TextDirection.Ltr),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics widgets that are transformed are sorted properly")]
    public void SemanticsWidgetsThatAreTransformedAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Label 1"),
                    new Text("Label 2"),
                    Transform.Rotate(
                        angle: Math.PI / 2.0,
                        child: new Row(children: [new Text("Label 3"), new Text("Label 4"), new Text("Label 5")])),
                ])));
        Assert.Equal(1, semanticsUpdateCount);
        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    new TestSemantics(label: "Label 1", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 2", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 3", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 4", textDirection: TextDirection.Ltr),
                    new TestSemantics(label: "Label 5", textDirection: TextDirection.Ltr),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics widgets without sort orders are sorted properly when no Directionality is present")]
    public void SemanticsWidgetsWithoutSortOrdersAreSortedProperlyWhenNoDirectionalityIsPresent()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(new Stack(
            alignment: Alignment.Center,
            children:
            [
                new Semantics(button: true, child: new Placeholder()),
                new Positioned(
                    top: 200.0,
                    left: 100.0,
                    child: new Semantics(button: true, child: new SizedBox(width: 30.0, height: 30.0))),
                new Positioned(
                    top: 100.0,
                    left: 200.0,
                    child: new Semantics(button: true, child: new SizedBox(width: 30.0, height: 30.0))),
                new Positioned(
                    top: 100.0,
                    left: 100.0,
                    child: new Semantics(button: true, child: new SizedBox(width: 30.0, height: 30.0))),
                new Positioned(
                    top: 100.0,
                    left: 0.0,
                    child: new Semantics(button: true, child: new SizedBox(width: 30.0, height: 30.0))),
                new Positioned(
                    top: 10.0,
                    left: 100.0,
                    child: new Semantics(button: true, child: new SizedBox(width: 30.0, height: 30.0))),
            ]));
        Assert.Equal(1, semanticsUpdateCount);
        semantics.ExpectHasSemantics(
            new TestSemantics(
                children:
                [
                    new TestSemantics(flags: SemanticsFlags.IsButton),
                    new TestSemantics(flags: SemanticsFlags.IsButton),
                    new TestSemantics(flags: SemanticsFlags.IsButton),
                    new TestSemantics(flags: SemanticsFlags.IsButton),
                    new TestSemantics(flags: SemanticsFlags.IsButton),
                    new TestSemantics(flags: SemanticsFlags.IsButton),
                ]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics excludeSemantics ignores children")]
    public void SemanticsExcludeSemanticsIgnoresChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Semantics(
            label: "label",
            excludeSemantics: true,
            textDirection: TextDirection.Ltr,
            child: new Semantics(label: "other label", textDirection: TextDirection.Ltr)));

        semantics.ExpectHasSemantics(
            new TestSemantics(children: [new TestSemantics(label: "label", textDirection: TextDirection.Ltr)]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Can change handlers")]
    public void CanChangeHandlers()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onTap: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasTapAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onDismiss: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDismissAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onLongPress: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasLongPressAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onScrollLeft: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollLeftAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onScrollRight: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollRightAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onScrollUp: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollUpAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onScrollDown: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollDownAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onIncrease: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasIncreaseAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onDecrease: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDecreaseAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onCopy: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasCopyAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onCut: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasCutAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onPaste: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasPasteAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onSetSelection: _ => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasSetSelectionAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onDidGainAccessibilityFocus: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDidGainAccessibilityFocusAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(
            container: true,
            label: "foo",
            textDirection: TextDirection.Ltr,
            onDidLoseAccessibilityFocus: () => { }));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDidLoseAccessibilityFocusAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(new Semantics(container: true, label: "foo", textDirection: TextDirection.Ltr));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));
    }

    [DebugOnlyFact(DisplayName = "Semantics with zero transform gets dropped")]
    public void SemanticsWithZeroTransformGetsDropped()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/110671.
        // Construct a widget tree that will end up with a fitted box that applies
        // a zero transform because it does not actually draw its children.
        // Assert that this subtree gets dropped (the root node has no children).
        tester.PumpWidget(new Column(
            children:
            [
                new SizedBox(
                    height: 0.0,
                    width: 500.0,
                    child: new FittedBox(child: new SizedBox(
                        height: 55.0,
                        width: 266.0,
                        child: new SingleChildScrollView(child: new Column())))),
            ]));

        SemanticsNode node = tester.RenderView.DebugSemantics!;

        Assert.Null(node.Transform);
        // Make sure the zero transform didn't end up on the root somehow.
        Assert.Equal(0, node.Children.Count);
    }

    [Fact(DisplayName = "blocking user interaction works on explicit child node.")]
    public void BlockingUserInteractionWorksOnExplicitChildNode()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                blockUserActions: true,
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            key: key1,
                            label: "label1",
                            onTap: () => { },
                            child: new SizedBox(width: 10.0, height: 10.0)),
                        new Semantics(
                            key: key2,
                            label: "label2",
                            onTap: () => { },
                            child: new SizedBox(width: 10.0, height: 10.0)),
                    ]))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "label1"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "label2"));
    }

    [Fact(DisplayName = "blocking user interaction on a merged child")]
    public void BlockingUserInteractionOnAMergedChild()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key,
                container: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            blockUserActions: true,
                            label: "label1",
                            onTap: () => { },
                            child: new SizedBox(width: 10.0, height: 10.0)),
                        new Semantics(
                            label: "label2",
                            onLongPress: () => { },
                            child: new SizedBox(width: 10.0, height: 10.0)),
                    ]))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            SemanticsMatchers.MatchesSemantics(label: "label1\n" + "label2", hasLongPressAction: true));
    }

    [Fact(DisplayName = "does not merge conflicting actions even if one of them is blocked")]
    public void DoesNotMergeConflictingActionsEvenIfOneOfThemIsBlocked()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key,
                container: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            blockUserActions: true,
                            label: "label1",
                            onTap: () => { },
                            child: new SizedBox(width: 10.0, height: 10.0)),
                        new Semantics(
                            label: "label2",
                            onTap: () => { },
                            child: new SizedBox(width: 10.0, height: 10.0)),
                    ]))));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsMatchers.ExpectSemantics(
            node,
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.ContainsSemantics(label: "label1"),
                    SemanticsMatchers.ContainsSemantics(label: "label2"),
                ]));
    }

    [DebugOnlyFact(DisplayName = "applies heading semantics to semantics tree")]
    public void AppliesHeadingSemanticsToSemanticsTree()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(
                children:
                [
                    .. Enumerable.Range(1, 6 + 1 - 1).Select(level => new Semantics(
                        key: new ValueKey<string>($"heading-{level}"),
                        headingLevel: level,
                        child: new Text($"Heading level {level}"))),
                    new Text("This is not a heading"),
                ])));

        for (int level = 1; level <= 6; level++)
        {
            var key = new ValueKey<string>($"heading-{level}");
            SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
            Assert.Contains($"headingLevel: {level}", $"{node}");
        }

        SemanticsNode notHeading = tester.GetSemantics(Find.Text("This is not a heading"));
        Assert.DoesNotContain("headingLevel", notHeading.ToString());

        semantics.Dispose();
    }

    [Fact(DisplayName = "RenderSemanticsAnnotations provides validation result")]
    public void RenderSemanticsAnnotationsProvidesValidationResult()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        SemanticsConfiguration PumpValidationResult(SemanticsValidationResult result)
        {
            var key = new ValueKey<string>($"validation-{DartName(result)}");
            tester.PumpWidget(new Semantics(
                key: key,
                validationResult: result,
                child: new Text($"Validation result {DartName(result)}", textDirection: TextDirection.Ltr)));
            RenderSemanticsAnnotations @object = tester.RenderObject<RenderSemanticsAnnotations>(Find.ByKey(key));
            var config = new SemanticsConfiguration();
            @object.InvokeDescribeSemanticsConfiguration(config);
            return config;
        }

        SemanticsConfiguration noneResult = PumpValidationResult(SemanticsValidationResult.None);
        Assert.Equal(SemanticsValidationResult.None, noneResult.ValidationResult);

        SemanticsConfiguration validResult = PumpValidationResult(SemanticsValidationResult.Valid);
        Assert.Equal(SemanticsValidationResult.Valid, validResult.ValidationResult);

        SemanticsConfiguration invalidResult = PumpValidationResult(SemanticsValidationResult.Invalid);
        Assert.Equal(SemanticsValidationResult.Invalid, invalidResult.ValidationResult);

        semantics.Dispose();
    }

    [Fact(DisplayName = "semantics grafting in traversal order")]
    public void SemanticsGraftingInTraversalOrder()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        const string identifier = "111";
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(traversalParentIdentifier: identifier, child: SizedBox.Square(dimension: 10.0)),
                    new Semantics(traversalChildIdentifier: identifier, child: SizedBox.Square(dimension: 10.0)),
                    SizedBox.Square(dimension: 10.0),
                ])));

        // Semantics tree in traversal order. On web, no grafting.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        traversalParentIdentifier: identifier,
                        children: [new TestSemantics(id: 2, traversalChildIdentifier: identifier)]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        // Semantics tree in hit-test order.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(id: 1, traversalParentIdentifier: identifier),
                    new TestSemantics(id: 2, traversalChildIdentifier: identifier),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            childOrder: DebugSemanticsDumpOrder.InverseHitTest);

        semantics.Dispose();
    }

    [Fact(DisplayName = "semantics grafting in traversal order with multiple same traversalChildIdentifier")]
    public void SemanticsGraftingInTraversalOrderWithMultipleSameTraversalChildIdentifier()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        const string identifier = "111";
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(traversalParentIdentifier: identifier, child: SizedBox.Square(dimension: 10.0)),
                    new Semantics(traversalChildIdentifier: identifier, child: SizedBox.Square(dimension: 10.0)),
                    new Semantics(traversalChildIdentifier: identifier, child: SizedBox.Square(dimension: 10.0)),
                    SizedBox.Square(dimension: 10.0),
                ])));

        // Semantics tree in traversal order. On web, no grafting.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        traversalParentIdentifier: identifier,
                        children:
                        [
                            new TestSemantics(id: 2, traversalChildIdentifier: identifier),
                            new TestSemantics(id: 3, traversalChildIdentifier: identifier),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        // Semantics tree in hit-test order.
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(id: 1, traversalParentIdentifier: identifier),
                    new TestSemantics(id: 2, traversalChildIdentifier: identifier),
                    new TestSemantics(id: 3, traversalChildIdentifier: identifier),
                ]),
            ignoreRect: true,
            ignoreTransform: true,
            childOrder: DebugSemanticsDumpOrder.InverseHitTest);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics geometry can scroll to reveal hidden children in a scrollable container")]
    public void SemanticsGeometryCanScrollToRevealHiddenChildrenInAScrollableContainer()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var scrollController = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SingleChildScrollView(
                controller: scrollController,
                child: new Semantics(
                    container: true,
                    explicitChildNodes: true,
                    child: new Column(
                        children:
                        [
                            .. Enumerable.Range(0, 20).SelectMany(
                                i => (Widget[])[new Text($"Label text {i}"), new SizedBox(height: 50.0)]),
                        ])))));
        SemanticsNode label10 = tester.GetSemantics(Find.Text("Label text 10", skipOffstage: false));
        SemanticsMatchers.ExpectSemantics(label10, SemanticsMatchers.MatchesSemantics(isHidden: true));

        scrollController.JumpTo(500.0);
        tester.PumpAndSettle();
        SemanticsMatchers.ExpectSemantics(label10, SemanticsMatchers.MatchesSemantics(isHidden: false));
    }

    private sealed record CustomSortKey : OrdinalSortKey
    {
        public CustomSortKey(double order, string? name = null) : base(order: order, name: name)
        {
        }
    }
}
