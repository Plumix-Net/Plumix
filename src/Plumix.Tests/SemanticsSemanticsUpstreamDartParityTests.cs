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

// Dart parity source: flutter/packages/flutter/test/semantics/semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [DebugOnlyFact(DisplayName =
        "SemanticsNode SemanticsConfiguration can set both string label/value/hint and attributed version")]
    public void SemanticsConfigurationCanSetBothStringLabelValueHintAndAttributedVersion()
    {
        SetUp();
        var config = new SemanticsConfiguration();
        config.Label = "label1";
        Assert.Equal("label1", config.Label);
        Assert.Equal("label1", config.AttributedLabel.String);
        Assert.True(config.AttributedLabel.Attributes.Count == 0);
        Assert.Equal(
            "SemanticsNode#1(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label1\")",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.AttributedLabel = new AttributedString(
            "label2",
            attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 1))]);
        Assert.Equal("label2", config.Label);
        Assert.Equal("label2", config.AttributedLabel.String);
        Assert.Equal(1, config.AttributedLabel.Attributes.Count);
        Assert.True(config.AttributedLabel.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 0, End: 1), config.AttributedLabel.Attributes[0].Range);
        Assert.Equal(
            "SemanticsNode#2(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label2\" "
                + "[SpellOutStringAttribute(TextRange(start: 0, end: 1))])",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.Label = "label3";
        Assert.Equal("label3", config.Label);
        Assert.Equal("label3", config.AttributedLabel.String);
        Assert.True(config.AttributedLabel.Attributes.Count == 0);
        Assert.Equal(
            "SemanticsNode#3(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\")",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.Value = "value1";
        Assert.Equal("value1", config.Value);
        Assert.Equal("value1", config.AttributedValue.String);
        Assert.True(config.AttributedValue.Attributes.Count == 0);
        Assert.Equal(
            "SemanticsNode#4(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\", "
                + "value: \"value1\")",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.AttributedValue = new AttributedString(
            "value2",
            attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 1))]);
        Assert.Equal("value2", config.Value);
        Assert.Equal("value2", config.AttributedValue.String);
        Assert.Equal(1, config.AttributedValue.Attributes.Count);
        Assert.True(config.AttributedValue.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 0, End: 1), config.AttributedValue.Attributes[0].Range);
        Assert.Equal(
            "SemanticsNode#5(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\", "
                + "value: \"value2\" [SpellOutStringAttribute(TextRange(start: 0, end: 1))])",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.Value = "value3";
        Assert.Equal("value3", config.Value);
        Assert.Equal("value3", config.AttributedValue.String);
        Assert.True(config.AttributedValue.Attributes.Count == 0);
        Assert.Equal(
            "SemanticsNode#6(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\", "
                + "value: \"value3\")",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.Hint = "hint1";
        Assert.Equal("hint1", config.Hint);
        Assert.Equal("hint1", config.AttributedHint.String);
        Assert.True(config.AttributedHint.Attributes.Count == 0);
        Assert.Equal(
            "SemanticsNode#7(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\", "
                + "value: \"value3\", hint: \"hint1\")",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.AttributedHint = new AttributedString(
            "hint2",
            attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 1))]);
        Assert.Equal("hint2", config.Hint);
        Assert.Equal("hint2", config.AttributedHint.String);
        Assert.Equal(1, config.AttributedHint.Attributes.Count);
        Assert.True(config.AttributedHint.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 0, End: 1), config.AttributedHint.Attributes[0].Range);
        Assert.Equal(
            "SemanticsNode#8(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\", "
                + "value: \"value3\", hint: \"hint2\" [SpellOutStringAttribute(TextRange(start: 0, end: 1))])",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());

        config.Hint = "hint3";
        Assert.Equal("hint3", config.Hint);
        Assert.Equal("hint3", config.AttributedHint.String);
        Assert.True(config.AttributedHint.Attributes.Count == 0);
        Assert.Equal(
            "SemanticsNode#9(STALE, owner: null, Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), invisible, label: \"label3\", "
                + "value: \"value3\", hint: \"hint3\")",
            (DartMatchers.Also(
                new SemanticsNode(),
                it =>
                {
                    it.UpdateWith(config: config);
                })).ToString());
    }

    [Fact(DisplayName = "SemanticsNode provides the correct isMergedIntoParent value")]
    public void ProvidesTheCorrectIsMergedIntoParentValue()
    {
        SetUp();
        var root = new SemanticsNode();
        root.Rect = Rect.FromLTRB(0.0, 0.0, 10.0, 10.0);
        var node1 = new SemanticsNode();
        node1.Rect = Rect.FromLTRB(1.0, 0.0, 10.0, 10.0);
        var node11 = new SemanticsNode();
        node11.Rect = Rect.FromLTRB(2.0, 0.0, 10.0, 10.0);
        var node12 = new SemanticsNode();
        node12.Rect = Rect.FromLTRB(3.0, 0.0, 10.0, 10.0);

        var noMergeConfig = new SemanticsConfiguration();
        noMergeConfig.IsSemanticBoundary = true;
        noMergeConfig.IsMergingSemanticsOfDescendants = false;

        var mergeConfig = new SemanticsConfiguration();
        mergeConfig.IsSemanticBoundary = true;
        mergeConfig.IsMergingSemanticsOfDescendants = true;

        node1.UpdateWith(config: noMergeConfig, childrenInInversePaintOrder: [node11, node12]);

        Assert.False(node1.IsMergedIntoParent);
        Assert.False(node1.MergeAllDescendantsIntoThisNode);
        Assert.False(node11.IsMergedIntoParent);
        Assert.False(node12.IsMergedIntoParent);
        Assert.False(root.IsMergedIntoParent);

        root.UpdateWith(config: mergeConfig, childrenInInversePaintOrder: [node1]);
        Assert.True(node1.IsMergedIntoParent);
        Assert.False(node1.MergeAllDescendantsIntoThisNode);
        Assert.True(node11.IsMergedIntoParent);
        Assert.True(node12.IsMergedIntoParent);
        Assert.False(root.IsMergedIntoParent);
        Assert.True(root.MergeAllDescendantsIntoThisNode);

        // Change config
        node1.UpdateWith(config: mergeConfig, childrenInInversePaintOrder: [node11, node12]);
        Assert.True(node1.IsMergedIntoParent);
        Assert.True(node1.MergeAllDescendantsIntoThisNode);
        Assert.True(node11.IsMergedIntoParent);
        Assert.True(node12.IsMergedIntoParent);
        Assert.False(root.IsMergedIntoParent);
        Assert.True(root.MergeAllDescendantsIntoThisNode);

        root.UpdateWith(config: noMergeConfig, childrenInInversePaintOrder: [node1]);
        Assert.False(node1.IsMergedIntoParent);
        Assert.True(node1.MergeAllDescendantsIntoThisNode);
        Assert.True(node11.IsMergedIntoParent);
        Assert.True(node12.IsMergedIntoParent);
        Assert.False(root.IsMergedIntoParent);
        Assert.False(root.MergeAllDescendantsIntoThisNode);
    }

    [DebugOnlyFact(DisplayName = "SemanticsNode sendSemanticsUpdate verifies no invisible nodes")]
    public void SendSemanticsUpdateVerifiesNoInvisibleNodes()
    {
        SetUp();
        var invisibleRect = Rect.FromLTRB(0.0, 0.0, 0.0, 10.0);
        var visibleRect = Rect.FromLTRB(0.0, 0.0, 10.0, 10.0);

        var owner = new SemanticsOwner(onSemanticsUpdate: _ => { });
        var root = SemanticsNode.Root(owner: owner);
        root.Rect = invisibleRect;
        var child = new SemanticsNode();

        // It's ok to have an invisible root.
        owner.SendSemanticsUpdate();

        // It's ok to have an invisible child if it's merged to an ancestor.
        root.Rect = visibleRect;
        root.UpdateWith(
            config: new SemanticsConfiguration() { IsSemanticBoundary = true, IsMergingSemanticsOfDescendants = true },
            childrenInInversePaintOrder:
            [
                DartMatchers.Also(
                    child,
                    it =>
                    {
                        it.Rect = invisibleRect;
                    }),
            ]);
        owner.SendSemanticsUpdate();

        // It's ok if all nodes are visible.
        root.Rect = visibleRect;
        root.UpdateWith(
            config: new SemanticsConfiguration() { IsSemanticBoundary = true, IsMergingSemanticsOfDescendants = false },
            childrenInInversePaintOrder:
            [
                DartMatchers.Also(
                    child,
                    it =>
                    {
                        it.Rect = visibleRect;
                    }),
            ]);
        owner.SendSemanticsUpdate();

        // Invisible root with children bad.
        root.Rect = invisibleRect;
        root.UpdateWith(
            config: new SemanticsConfiguration() { IsSemanticBoundary = true, IsMergingSemanticsOfDescendants = true },
            childrenInInversePaintOrder:
            [
                DartMatchers.Also(
                    child,
                    it =>
                    {
                        it.Rect = invisibleRect;
                    }),
            ]);
        FlutterError error1 = Assert.ThrowsAny<FlutterError>(owner.SendSemanticsUpdate);
        Assert.Equal(
            "Invisible SemanticsNodes should not be added to the tree.\n"
                + "The following invisible SemanticsNodes were added to the tree:\n"
                + "SemanticsNode#0(dirty, merge boundary ⛔️, Rect.fromLTRB(0.0, 0.0, 0.0, 10.0), invisible)\n"
                + "which was added as the root SemanticsNode\n"
                + "An invisible SemanticsNode is one whose rect is not on screen hence not reachable for users, and "
                + "its semantic information is not merged into a visible parent.\n"
                + "An invisible SemanticsNode makes the accessibility experience confusing, as it does not provide "
                + "any visual indication when the user selects it via accessibility technologies.\n"
                + "Consider removing the above invisible SemanticsNodes if they were added by your "
                + "RenderObject.assembleSemanticsNode implementation, or filing a bug on GitHub:\n"
                + "  https://github.com/flutter/flutter/issues/new?template=02_bug.yml",
            error1.Message);

        // Invisible children bad.
        root.Rect = visibleRect;
        root.UpdateWith(
            config: new SemanticsConfiguration() { IsSemanticBoundary = true, IsMergingSemanticsOfDescendants = false },
            childrenInInversePaintOrder:
            [
                DartMatchers.Also(
                    child,
                    it =>
                    {
                        it.Rect = invisibleRect;
                    }),
            ]);
        FlutterError error2 = Assert.ThrowsAny<FlutterError>(owner.SendSemanticsUpdate);
        Assert.Equal(
            "Invisible SemanticsNodes should not be added to the tree.\n"
                + "The following invisible SemanticsNodes were added to the tree:\n"
                + "SemanticsNode#1(dirty, Rect.fromLTRB(0.0, 0.0, 0.0, 10.0), invisible)\n"
                + "which was added as a child of:\n"
                + "  SemanticsNode#0(dirty, Rect.fromLTRB(0.0, 0.0, 10.0, 10.0))\n"
                + "An invisible SemanticsNode is one whose rect is not on screen hence not reachable for users, and "
                + "its semantic information is not merged into a visible parent.\n"
                + "An invisible SemanticsNode makes the accessibility experience confusing, as it does not provide "
                + "any visual indication when the user selects it via accessibility technologies.\n"
                + "Consider removing the above invisible SemanticsNodes if they were added by your "
                + "RenderObject.assembleSemanticsNode implementation, or filing a bug on GitHub:\n"
                + "  https://github.com/flutter/flutter/issues/new?template=02_bug.yml",
            error2.Message);
    }

    [DebugOnlyFact(DisplayName = "SemanticsNode mutate existing semantic node list errors")]
    public void MutateExistingSemanticNodeListErrors()
    {
        SetUp();
        var node = new SemanticsNode();
        node.Rect = Rect.FromLTRB(0.0, 0.0, 10.0, 10.0);

        var config = new SemanticsConfiguration();
        config.IsSemanticBoundary = true;
        config.IsMergingSemanticsOfDescendants = true;

        List<SemanticsNode> children = [new SemanticsNode() { Rect = Rect.FromLTRB(5.0, 5.0, 10.0, 10.0) }];

        node.UpdateWith(config: config, childrenInInversePaintOrder: children);

        children.Add(new SemanticsNode() { Rect = Rect.FromLTRB(42.0, 42.0, 52.0, 52.0) });

        {
            FlutterError error = null!;
            try
            {
                node.UpdateWith(config: config, childrenInInversePaintOrder: children);
            }
            catch (FlutterError e)
            {
                error = e;
            }
            Assert.Equal(
                "Failed to replace child semantics nodes because the list of `SemanticsNode`s was mutated.\n"
                    + "Instead of mutating the existing list, create a new list containing the desired "
                    + "`SemanticsNode`s.\n"
                    + "Error details:\n"
                    + "The list's length has changed from 1 to 2.",
                FrameworkDartTester.IgnoringHashCodes(error.ToString()));
            Assert.Equal(
                "Instead of mutating the existing list, create a new list containing the desired `SemanticsNode`s.",
                error.Diagnostics.Single(node => node.Level == DiagnosticLevel.Hint).ToString());
        }

        {
            FlutterError error = null!;
            List<SemanticsNode> modifiedChildren =
            [
                new SemanticsNode() { Rect = Rect.FromLTRB(5.0, 5.0, 10.0, 10.0) },
                new SemanticsNode() { Rect = Rect.FromLTRB(10.0, 10.0, 20.0, 20.0) },
            ];
            node.UpdateWith(config: config, childrenInInversePaintOrder: modifiedChildren);
            try
            {
                modifiedChildren[0] = new SemanticsNode() { Rect = Rect.FromLTRB(0.0, 0.0, 20.0, 20.0) };
                modifiedChildren[1] = new SemanticsNode() { Rect = Rect.FromLTRB(40.0, 14.0, 60.0, 60.0) };
                node.UpdateWith(config: config, childrenInInversePaintOrder: modifiedChildren);
            }
            catch (FlutterError e)
            {
                error = e;
            }
            Assert.Equal(
                "FlutterError\n"
                    + "   Failed to replace child semantics nodes because the list of\n"
                    + "   `SemanticsNode`s was mutated.\n"
                    + "   Instead of mutating the existing list, create a new list\n"
                    + "   containing the desired `SemanticsNode`s.\n"
                    + "   Error details:\n"
                    + "   Child node at position 0 was replaced:\n"
                    + "   Previous child: SemanticsNode#4(STALE, owner: null, merged up ⬆️, Rect.fromLTRB(5.0, "
                    + "5.0, 10.0, 10.0))\n"
                    + "   New child: SemanticsNode#6(STALE, owner: null, merged up ⬆️, Rect.fromLTRB(0.0, 0.0, "
                    + "20.0, 20.0))\n"
                    + "\n"
                    + "   Child node at position 1 was replaced:\n"
                    + "   Previous child: SemanticsNode#5(STALE, owner: null, merged up ⬆️, Rect.fromLTRB(10.0, "
                    + "10.0, 20.0, 20.0))\n"
                    + "   New child: SemanticsNode#7(STALE, owner: null, merged up ⬆️, Rect.fromLTRB(40.0, 14.0, "
                    + "60.0, 60.0))\n",
                FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));

            Assert.Equal(
                "Instead of mutating the existing list, create a new list containing the desired `SemanticsNode`s.",
                error.Diagnostics.Single(node => node.Level == DiagnosticLevel.Hint).ToString());
            // Two previous children and two new children.
            Assert.Equal(4, error.Diagnostics.Where(node => node.Value is SemanticsNode).Count());
        }
    }

    [DebugOnlyFact(DisplayName =
        "SemanticsNode after markNeedsSemanticsUpdate() all render objects between two semantic boundaries "
        + "are asked for annotations")]
    public void AfterMarkNeedsSemanticsUpdateAllRenderObjectsBetweenTwoSemanticBoundariesAreAske()
    {
        SetUp();
        SemanticsHandle handle = TestRenderingFlutterBinding.Instance.EnsureSemantics();
        AddTearDown(handle.Dispose);

        TestRender middle = null!;
        var root = new TestRender(
            hasTapAction: true,
            isSemanticBoundary: true,
            child: new TestRender(
                hasLongPressAction: true,
                child: middle = new TestRender(
                    hasScrollLeftAction: true,
                    child: new TestRender(
                        hasScrollRightAction: true,
                        child: new TestRender(hasScrollUpAction: true, isSemanticBoundary: true)))));

        Layout(root);
        PumpFrame(phase: EnginePhase.FlushSemantics);

        SemanticsActions expectedActions = SemanticsActions.Tap
            | SemanticsActions.LongPress
            | SemanticsActions.ScrollLeft
            | SemanticsActions.ScrollRight;
        Assert.Equal(expectedActions, root.DebugSemantics!.GetSemanticsData().Actions);

        middle.HasScrollLeftAction = false;
        middle.HasScrollDownAction = true;
        middle.MarkNeedsSemanticsUpdate();

        PumpFrame(phase: EnginePhase.FlushSemantics);

        expectedActions = SemanticsActions.Tap
            | SemanticsActions.LongPress
            | SemanticsActions.ScrollDown
            | SemanticsActions.ScrollRight;
        Assert.Equal(expectedActions, root.DebugSemantics!.GetSemanticsData().Actions);
    }

    [DebugOnlyFact(DisplayName = "SemanticsNode updateWith marks node as dirty when role changes")]
    public void UpdateWithMarksNodeAsDirtyWhenRoleChanges()
    {
        SetUp();
        var node = new SemanticsNode();

        Assert.Equal(SemanticsRole.None, node.Role);
        Assert.False(node.DebugIsDirty);

        var config = new SemanticsConfiguration();
        config.Role = SemanticsRole.Tab;
        node.UpdateWith(config: config);

        Assert.Equal(config.Role, node.Role);
        Assert.True(node.DebugIsDirty);
    }

    [DebugOnlyFact(DisplayName = "SemanticsNode updateWith marks node as dirty when customSemanticsActions changes")]
    public void UpdateWithMarksNodeAsDirtyWhenCustomSemanticsActionsChanges()
    {
        SetUp();
        var owner = new SemanticsOwner(onSemanticsUpdate: _ => { });
        var node = SemanticsNode.Root(owner: owner);
        node.Rect = Rect.FromLTRB(0.0, 0.0, 10.0, 10.0);

        var action1 = new CustomSemanticsAction(label: "Action 1");
        var config1 = new SemanticsConfiguration();
        config1.IsSemanticBoundary = true;
        config1.CustomSemanticsActions = new Dictionary<CustomSemanticsAction, Action>
        {
            [action1] = () => { },
        };

        node.UpdateWith(config: config1);
        Assert.True(node.DebugIsDirty);

        owner.SendSemanticsUpdate();
        Assert.False(node.DebugIsDirty);

        var action2 = new CustomSemanticsAction(label: "Action 2");
        var config2 = new SemanticsConfiguration();
        config2.IsSemanticBoundary = true;
        config2.CustomSemanticsActions = new Dictionary<CustomSemanticsAction, Action>
        {
            [action2] = () => { },
        };

        node.UpdateWith(config: config2);
        Assert.True(node.DebugIsDirty);
    }

    [DebugOnlyFact(DisplayName = "Incompatible OrdinalSortKey throw AssertionError when compared")]
    public void IncompatibleOrdinalSortKeyThrowAssertionErrorWhenCompared()
    {
        SetUp();
        // Different types.
        Assert.ThrowsAny<AssertionError>(() => new OrdinalSortKey(0.0).CompareTo(new CustomSortKey(0.0)));
    }

    [DebugOnlyFact(DisplayName = "OrdinalSortKey compares correctly when names are the same")]
    public void OrdinalSortKeyComparesCorrectlyWhenNamesAreTheSame()
    {
        SetUp();
        List<List<SemanticsSortKey>> tests =
        [
            [new OrdinalSortKey(0.0), new OrdinalSortKey(0.0)],
            [new OrdinalSortKey(0.0), new OrdinalSortKey(1.0)],
            [new OrdinalSortKey(1.0), new OrdinalSortKey(0.0)],
            [new OrdinalSortKey(1.0), new OrdinalSortKey(1.0)],
            [new OrdinalSortKey(0.0, name: "a"), new OrdinalSortKey(0.0, name: "a")],
            [new OrdinalSortKey(0.0, name: "a"), new OrdinalSortKey(1.0, name: "a")],
            [new OrdinalSortKey(1.0, name: "a"), new OrdinalSortKey(0.0, name: "a")],
            [new OrdinalSortKey(1.0, name: "a"), new OrdinalSortKey(1.0, name: "a")],
        ];
        List<int> expectedResults = [0, -1, 1, 0, 0, -1, 1, 0];
        Assert.True(tests.Count == expectedResults.Count);
        List<int> results = [.. tests.Select(tuple => tuple[0].CompareTo(tuple[1]))];
        Assert.Equal(expectedResults, results);

        // Differing types should throw an assertion.
        Assert.ThrowsAny<AssertionError>(() => new OrdinalSortKey(0.0).CompareTo(new CustomSortKey(0.0)));
    }

    [Fact(DisplayName = "OrdinalSortKey compares correctly when the names are different")]
    public void OrdinalSortKeyComparesCorrectlyWhenTheNamesAreDifferent()
    {
        SetUp();
        List<List<SemanticsSortKey>> tests =
        [
            [new OrdinalSortKey(0.0), new OrdinalSortKey(0.0, name: "bar")],
            [new OrdinalSortKey(0.0), new OrdinalSortKey(1.0, name: "bar")],
            [new OrdinalSortKey(1.0), new OrdinalSortKey(0.0, name: "bar")],
            [new OrdinalSortKey(1.0), new OrdinalSortKey(1.0, name: "bar")],
            [new OrdinalSortKey(0.0, name: "foo"), new OrdinalSortKey(0.0)],
            [new OrdinalSortKey(0.0, name: "foo"), new OrdinalSortKey(1.0)],
            [new OrdinalSortKey(1.0, name: "foo"), new OrdinalSortKey(0.0)],
            [new OrdinalSortKey(1.0, name: "foo"), new OrdinalSortKey(1.0)],
            [new OrdinalSortKey(0.0, name: "foo"), new OrdinalSortKey(0.0, name: "bar")],
            [new OrdinalSortKey(0.0, name: "foo"), new OrdinalSortKey(1.0, name: "bar")],
            [new OrdinalSortKey(1.0, name: "foo"), new OrdinalSortKey(0.0, name: "bar")],
            [new OrdinalSortKey(1.0, name: "foo"), new OrdinalSortKey(1.0, name: "bar")],
            [new OrdinalSortKey(0.0, name: "bar"), new OrdinalSortKey(0.0, name: "foo")],
            [new OrdinalSortKey(0.0, name: "bar"), new OrdinalSortKey(1.0, name: "foo")],
            [new OrdinalSortKey(1.0, name: "bar"), new OrdinalSortKey(0.0, name: "foo")],
            [new OrdinalSortKey(1.0, name: "bar"), new OrdinalSortKey(1.0, name: "foo")],
        ];
        List<int> expectedResults = [-1, -1, -1, -1, 1, 1, 1, 1, 1, 1, 1, 1, -1, -1, -1, -1];
        Assert.True(tests.Count == expectedResults.Count);
        List<int> results = [.. tests.Select(tuple => tuple[0].CompareTo(tuple[1]))];
        Assert.Equal(expectedResults, results);
    }

    [Fact(DisplayName = "performActionAt can hit test on merged semantics node")]
    public void PerformActionAtCanHitTestOnMergedSemanticsNode()
    {
        SetUp();
        bool tapped = false;
        var owner = new SemanticsOwner(onSemanticsUpdate: _ => { });
        var root = SemanticsNode.Root(owner: owner);
        root.Rect = Rect.FromLTRB(0.0, 0.0, 10.0, 10.0);
        var merged = new SemanticsNode();
        merged.Rect = Rect.FromLTRB(0.0, 0.0, 10.0, 10.0);
        var mergeConfig = new SemanticsConfiguration();
        mergeConfig.IsSemanticBoundary = true;
        mergeConfig.IsMergingSemanticsOfDescendants = true;
        mergeConfig.OnTap = () => tapped = true;
        var rootConfig = new SemanticsConfiguration();
        rootConfig.IsSemanticBoundary = true;

        merged.UpdateWith(config: mergeConfig, childrenInInversePaintOrder: []);
        root.UpdateWith(config: rootConfig, childrenInInversePaintOrder: [merged]);

        owner.PerformActionAt(new Offset(5.0, 5.0), SemanticsActions.Tap);
        Assert.True(tapped);
    }

    [Fact(DisplayName = "SemanticsConfiguration getter/setter")]
    public void SemanticsConfigurationGetterSetter()
    {
        SetUp();
        var config = new SemanticsConfiguration();
        var customAction = new CustomSemanticsAction(label: "test");

        Assert.False(config.IsSemanticBoundary);
        Assert.False(config.IsButton);
        Assert.False(config.IsLink);
        Assert.False(config.IsMergingSemanticsOfDescendants);
        Assert.Null(config.IsEnabled);
        Assert.Null(config.IsChecked);
        Assert.False(config.IsSelected);
        Assert.False(config.IsBlockingSemanticsOfPreviouslyPaintedNodes);
        Assert.Null(config.IsFocused);
        Assert.False(config.IsTextField);

        Assert.Null(config.OnShowOnScreen);
        Assert.Null(config.OnScrollDown);
        Assert.Null(config.OnScrollUp);
        Assert.Null(config.OnScrollLeft);
        Assert.Null(config.OnScrollRight);
        Assert.Null(config.OnScrollToOffset);
        Assert.Null(config.OnLongPress);
        Assert.Null(config.OnDecrease);
        Assert.Null(config.OnIncrease);
        Assert.Null(config.OnMoveCursorForwardByCharacter);
        Assert.Null(config.OnMoveCursorBackwardByCharacter);
        Assert.Null(config.OnTap);
        Assert.Null(config.CustomSemanticsActions.GetValueOrDefault(customAction));

        config.IsSemanticBoundary = true;
        config.IsButton = true;
        config.IsLink = true;
        config.IsMergingSemanticsOfDescendants = true;
        config.IsEnabled = true;
        config.IsChecked = true;
        config.IsSelected = true;
        config.IsBlockingSemanticsOfPreviouslyPaintedNodes = true;
        config.IsFocused = true;
        config.IsTextField = true;

        void OnShowOnScreen()
        {
        }
        void OnScrollDown()
        {
        }
        void OnScrollUp()
        {
        }
        void OnScrollLeft()
        {
        }
        void OnScrollRight()
        {
        }
        void OnScrollToOffset(Offset _)
        {
        }
        void OnLongPress()
        {
        }
        void OnDecrease()
        {
        }
        void OnIncrease()
        {
        }
        void OnMoveCursorForwardByCharacter(bool _)
        {
        }
        void OnMoveCursorBackwardByCharacter(bool _)
        {
        }
        void OnTap()
        {
        }
        void OnCustomAction()
        {
        }

        config.OnShowOnScreen = OnShowOnScreen;
        config.OnScrollDown = OnScrollDown;
        config.OnScrollUp = OnScrollUp;
        config.OnScrollLeft = OnScrollLeft;
        config.OnScrollRight = OnScrollRight;
        config.OnScrollToOffset = OnScrollToOffset;
        config.OnLongPress = OnLongPress;
        config.OnDecrease = OnDecrease;
        config.OnIncrease = OnIncrease;
        config.OnMoveCursorForwardByCharacter = OnMoveCursorForwardByCharacter;
        config.OnMoveCursorBackwardByCharacter = OnMoveCursorBackwardByCharacter;
        config.OnTap = OnTap;
        config.CustomSemanticsActions[customAction] = OnCustomAction;

        Assert.True(config.IsSemanticBoundary);
        Assert.True(config.IsButton);
        Assert.True(config.IsLink);
        Assert.True(config.IsMergingSemanticsOfDescendants);
        Assert.True(config.IsEnabled);
        Assert.True(config.IsChecked);
        Assert.True(config.IsSelected);
        Assert.True(config.IsBlockingSemanticsOfPreviouslyPaintedNodes);
        Assert.True(config.IsFocused);
        Assert.True(config.IsTextField);

        Assert.Equal(OnShowOnScreen, config.OnShowOnScreen);
        Assert.Equal(OnScrollDown, config.OnScrollDown);
        Assert.Equal(OnScrollUp, config.OnScrollUp);
        Assert.Equal(OnScrollLeft, config.OnScrollLeft);
        Assert.Equal(OnScrollRight, config.OnScrollRight);
        Assert.Equal(OnScrollToOffset, config.OnScrollToOffset);
        Assert.Equal(OnLongPress, config.OnLongPress);
        Assert.Equal(OnDecrease, config.OnDecrease);
        Assert.Equal(OnIncrease, config.OnIncrease);
        Assert.Equal(OnMoveCursorForwardByCharacter, config.OnMoveCursorForwardByCharacter);
        Assert.Equal(OnMoveCursorBackwardByCharacter, config.OnMoveCursorBackwardByCharacter);
        Assert.Equal(OnTap, config.OnTap);
        Assert.Equal(OnCustomAction, config.CustomSemanticsActions.GetValueOrDefault(customAction));
    }

    [Fact(DisplayName = "SemanticsConfiguration.copy() preserves hitTestBehavior")]
    public void SemanticsConfigurationCopyPreservesHitTestBehavior()
    {
        SetUp();
        var config = new SemanticsConfiguration();
        config.IsSemanticBoundary = true;
        config.Label = "test";
        config.HitTestBehavior = SemanticsHitTestBehavior.Opaque;

        Assert.Equal(SemanticsHitTestBehavior.Opaque, config.HitTestBehavior);

        SemanticsConfiguration copy = config.Copy();

        Assert.Equal(SemanticsHitTestBehavior.Opaque, copy.HitTestBehavior);
        Assert.True(copy.IsSemanticBoundary);
        Assert.Equal("test", copy.Label);
    }

    [Fact(DisplayName = "SemanticsConfiguration.copy() preserves all hitTestBehavior values")]
    public void SemanticsConfigurationCopyPreservesAllHitTestBehaviorValues()
    {
        SetUp();
        var deferConfig = new SemanticsConfiguration();
        Assert.Equal(SemanticsHitTestBehavior.Defer, deferConfig.Copy().HitTestBehavior);

        var opaqueConfig = new SemanticsConfiguration();
        opaqueConfig.HitTestBehavior = SemanticsHitTestBehavior.Opaque;
        Assert.Equal(SemanticsHitTestBehavior.Opaque, opaqueConfig.Copy().HitTestBehavior);

        var transparentConfig = new SemanticsConfiguration();
        transparentConfig.HitTestBehavior = SemanticsHitTestBehavior.Transparent;
        Assert.Equal(SemanticsHitTestBehavior.Transparent, transparentConfig.Copy().HitTestBehavior);
    }

    [DebugOnlyFact(DisplayName = "SemanticsNode.indexInParent appears in string output")]
    public void SemanticsNodeIndexInParentAppearsInStringOutput()
    {
        SetUp();
        var node = new SemanticsNode();
        node.IndexInParent = 10;
        Assert.Contains("indexInParent: 10", node.ToString());
    }

    [Fact(DisplayName = "SemanticsLabelBuilder basic functionality with default separator")]
    public void BasicFunctionalityWithDefaultSeparator()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        Assert.True(builder.IsEmpty);
        Assert.Equal(0, builder.Length);

        builder.AddPart("Hello");
        Assert.False(builder.IsEmpty);
        Assert.Equal(1, builder.Length);

        builder.AddPart("world");
        Assert.Equal(2, builder.Length);

        string label = builder.Build();
        Assert.Equal("Hello world", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder custom separator")]
    public void CustomSeparator()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(separator: ", ");
        builder.AddPart("One");
        builder.AddPart("Two");
        builder.AddPart("Three");

        string label = builder.Build();
        Assert.Equal("One, Two, Three", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder empty separator")]
    public void EmptySeparator()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(separator: "");
        builder.AddPart("Hello");
        builder.AddPart("World");

        string label = builder.Build();
        Assert.Equal("HelloWorld", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder ignores empty parts")]
    public void IgnoresEmptyParts()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        builder.AddPart("Hello");
        builder.AddPart("");
        builder.AddPart("world");

        string label = builder.Build();
        Assert.Equal("Hello world", label);
        Assert.Equal(2, builder.Length);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder single part")]
    public void SinglePart()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        builder.AddPart("Single");

        string label = builder.Build();
        Assert.Equal("Single", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder empty builder")]
    public void EmptyBuilder()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        string label = builder.Build();
        Assert.Equal("", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder clear functionality")]
    public void ClearFunctionality()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        builder.AddPart("Hello");
        builder.AddPart("world");

        Assert.Equal(2, builder.Length);

        builder.Clear();
        Assert.True(builder.IsEmpty);
        Assert.Equal(0, builder.Length);

        string label = builder.Build();
        Assert.Equal("", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder reusable builder")]
    public void ReusableBuilder()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();

        // First use
        builder.AddPart("First");
        builder.AddPart("use");
        Assert.Equal("First use", builder.Build());

        // Clear and reuse
        builder.Clear();
        builder.AddPart("Second");
        builder.AddPart("use");
        Assert.Equal("Second use", builder.Build());
    }

    [Fact(DisplayName = "SemanticsLabelBuilder reuse without clearing")]
    public void ReuseWithoutClearing()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();

        // First use
        builder.AddPart("First");
        builder.AddPart("batch");
        Assert.Equal("First batch", builder.Build());
        Assert.Equal(2, builder.Length);

        // Add more parts without clearing - should accumulate
        builder.AddPart("Second");
        builder.AddPart("batch");
        Assert.Equal("First batch Second batch", builder.Build());
        Assert.Equal(4, builder.Length);

        // Add even more parts - should continue accumulating
        builder.AddPart("Final");
        Assert.Equal("First batch Second batch Final", builder.Build());
        Assert.Equal(5, builder.Length);
    }

    [Fact(DisplayName =
        "SemanticsLabelBuilder text direction no text direction embedding when overall direction is null")]
    public void NoTextDirectionEmbeddingWhenOverallDirectionIsNull()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        builder.AddPart("Hello", textDirection: TextDirection.Ltr);
        builder.AddPart("مرحبا", textDirection: TextDirection.Rtl);

        string label = builder.Build();
        Assert.Equal("Hello مرحبا", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder text direction text direction embedding with LTR overall direction")]
    public void TextDirectionEmbeddingWithLTROverallDirection()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(textDirection: TextDirection.Ltr);
        builder.AddPart("Hello", textDirection: TextDirection.Ltr);
        builder.AddPart("مرحبا", textDirection: TextDirection.Rtl);
        builder.AddPart("world", textDirection: TextDirection.Ltr);

        string label = builder.Build();
        Assert.Equal("Hello \u202bمرحبا\u202c world", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder text direction text direction embedding with RTL overall direction")]
    public void TextDirectionEmbeddingWithRTLOverallDirection()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(textDirection: TextDirection.Rtl);
        builder.AddPart("مرحبا", textDirection: TextDirection.Rtl);
        builder.AddPart("Hello", textDirection: TextDirection.Ltr);

        string label = builder.Build();
        Assert.Equal("مرحبا \u202aHello\u202c", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder text direction no embedding when all parts have same direction")]
    public void NoEmbeddingWhenAllPartsHaveSameDirection()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(textDirection: TextDirection.Ltr);
        builder.AddPart("Hello", textDirection: TextDirection.Ltr);
        builder.AddPart("world", textDirection: TextDirection.Ltr);

        string label = builder.Build();
        Assert.Equal("Hello world", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder text direction part direction falls back to overall direction")]
    public void PartDirectionFallsBackToOverallDirection()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(textDirection: TextDirection.Ltr);
        builder.AddPart("Hello");
        builder.AddPart("world");

        string label = builder.Build();
        Assert.Equal("Hello world", label);
    }

    [Fact(DisplayName = "SemanticsLabelBuilder text direction complex multilingual example")]
    public void ComplexMultilingualExample()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(textDirection: TextDirection.Ltr, separator: ", ");
        builder.AddPart("Welcome", textDirection: TextDirection.Ltr);
        builder.AddPart("مرحبا", textDirection: TextDirection.Rtl);
        builder.AddPart("שלום", textDirection: TextDirection.Rtl);
        builder.AddPart("to our app", textDirection: TextDirection.Ltr);

        Assert.Equal("Welcome, \u202bمرحبا\u202c, \u202bשלום\u202c, to our app", builder.Build());
    }

    [Fact(DisplayName = "Edge cases and error handling very long labels")]
    public void VeryLongLabels()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        string longText = string.Concat(Enumerable.Repeat("A", 1000));

        builder.AddPart(longText);
        builder.AddPart("short");

        string label = builder.Build();
        Assert.Equal(1006, label.Length);
        // 1000 + 1 (space) + 5
        Assert.StartsWith("AAAA", label);
        Assert.EndsWith(" short", label);
    }

    [Fact(DisplayName = "Edge cases and error handling many parts")]
    public void ManyParts()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();

        for (int i = 0; i < 100; i++)
        {
            builder.AddPart($"part{i}");
        }

        string label = builder.Build();
        Assert.StartsWith("part0 part1", label);
        Assert.EndsWith("part98 part99", label);
        Assert.Equal(100, builder.Length);
    }

    [Fact(DisplayName = "Edge cases and error handling special characters in separators")]
    public void SpecialCharactersInSeparators()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder(separator: " | ");
        builder.AddPart("first");
        builder.AddPart("second");
        builder.AddPart("third");

        string label = builder.Build();
        Assert.Equal("first | second | third", label);
    }

    [Fact(DisplayName = "Edge cases and error handling Unicode characters in content")]
    public void UnicodeCharactersInContent()
    {
        SetUp();
        var builder = new SemanticsLabelBuilder();
        builder.AddPart("Emoji: 😀🎉");
        builder.AddPart("Math: ∑∆π");
        builder.AddPart("Currency: €£¥");

        string label = builder.Build();
        Assert.Equal("Emoji: 😀🎉 Math: ∑∆π Currency: €£¥", label);
    }

    private sealed class TestRender : RenderProxyBox
    {
        public bool HasTapAction { get; set; }

        public bool HasLongPressAction { get; set; }

        public bool HasScrollLeftAction { get; set; }

        public bool HasScrollRightAction { get; set; }

        public bool HasScrollUpAction { get; set; }

        public bool HasScrollDownAction { get; set; }

        public bool IsSemanticBoundary { get; set; }

        public TestRender(
            bool hasTapAction = false,
            bool hasLongPressAction = false,
            bool hasScrollLeftAction = false,
            bool hasScrollRightAction = false,
            bool hasScrollUpAction = false,
            bool hasScrollDownAction = false,
            bool isSemanticBoundary = false,
            RenderBox? child = null) : base(child)
        {
            HasTapAction = hasTapAction;
            HasLongPressAction = hasLongPressAction;
            HasScrollLeftAction = hasScrollLeftAction;
            HasScrollRightAction = hasScrollRightAction;
            HasScrollUpAction = hasScrollUpAction;
            HasScrollDownAction = hasScrollDownAction;
            IsSemanticBoundary = isSemanticBoundary;
        }

        protected override void DescribeSemanticsConfiguration(SemanticsConfiguration config)
        {
            base.DescribeSemanticsConfiguration(config);

            config.IsSemanticBoundary = IsSemanticBoundary;
            if (HasTapAction)
            {
                config.OnTap = () => { };
            }
            if (HasLongPressAction)
            {
                config.OnLongPress = () => { };
            }
            if (HasScrollLeftAction)
            {
                config.OnScrollLeft = () => { };
            }
            if (HasScrollRightAction)
            {
                config.OnScrollRight = () => { };
            }
            if (HasScrollUpAction)
            {
                config.OnScrollUp = () => { };
            }
            if (HasScrollDownAction)
            {
                config.OnScrollDown = () => { };
            }
        }
    }

    private sealed record CustomSortKey : OrdinalSortKey
    {
        public CustomSortKey(double order, string? name = null) : base(order: order, name: name)
        {
        }
    }
}
