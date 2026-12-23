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

// Dart parity source: flutter/packages/flutter/test/semantics/semantics_owner_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsOwnerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Performing SemanticsAction.showOnScreen does not crash if node no longer exist")]
    public void PerformingSemanticsActionShowOnScreenDoesNotCrashIfNodeNoLongerExist()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/100358.
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(explicitChildNodes: true, child: new Text("Hello World"))));

        int nodeId = tester.Semantics.Find(Find.BySemanticsLabel("Hello World")).Id;

        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new Container()));

        // Node with $nodeId is no longer in the tree.
        Assert.Empty(semantics.NodesWith(label: "Hello World"));

        // Executing SemanticsAction.showOnScreen on that node does not crash.
        // (A platform may not have processed the semantics update yet and send
        // actions for no longer existing nodes.)
        RendererBinding.Instance.PerformSemanticsAction(new SemanticsActionEvent(
            Type: SemanticsActions.ShowOnScreen,
            NodeId: nodeId,
            ViewId: tester.View.ViewId));
        semantics.Dispose();
    }

    [Fact(DisplayName =
        "MergeSemantics dispatches custom actions to the owning descendant routes to inner or outer based "
        + "on action id (chunhtai counter-example)")]
    public void RoutesToInnerOrOuterBasedOnActionIdChunhtaiCounterExample()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        var outerAction = new CustomSemanticsAction(label: "Activate outer node");
        var innerAction = new CustomSemanticsAction(label: "Activate inner node");

        int outerCalled = 0;
        int innerCalled = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                {
                    [outerAction] = () => outerCalled++,
                },
                child: new Semantics(
                    customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                    {
                        [innerAction] = () => innerCalled++,
                    },
                    child: new Text("Test"))))));

        int mergedNodeId = tester.GetSemantics(Find.Text("Test")).Id;
        int innerActionId = CustomSemanticsAction.GetIdentifier(innerAction);
        int outerActionId = CustomSemanticsAction.GetIdentifier(outerAction);

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(
            mergedNodeId,
            SemanticsActions.CustomAction,
            innerActionId);
        Assert.Equal(1, innerCalled);
        Assert.Equal(0, outerCalled);

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(
            mergedNodeId,
            SemanticsActions.CustomAction,
            outerActionId);
        Assert.Equal(1, innerCalled);
        Assert.Equal(1, outerCalled);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "MergeSemantics dispatches custom actions to the owning descendant routes to the correct node in a "
        + "three-deep merged nest")]
    public void RoutesToTheCorrectNodeInAThreeDeepMergedNest()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        var actionA = new CustomSemanticsAction(label: "A");
        var actionB = new CustomSemanticsAction(label: "B");
        var actionC = new CustomSemanticsAction(label: "C");

        int aCalled = 0;
        int bCalled = 0;
        int cCalled = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                {
                    [actionA] = () => aCalled++,
                },
                child: new Semantics(
                    customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                    {
                        [actionB] = () => bCalled++,
                    },
                    child: new Semantics(
                        customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                        {
                            [actionC] = () => cCalled++,
                        },
                        child: new Text("Test")))))));

        int mergedNodeId = tester.GetSemantics(Find.Text("Test")).Id;
        SemanticsOwner owner = tester.Binding.PipelineOwner.SemanticsOwner!;

        owner.PerformAction(mergedNodeId, SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(actionC));
        Assert.Equal(0, aCalled);
        Assert.Equal(0, bCalled);
        Assert.Equal(1, cCalled);

        owner.PerformAction(mergedNodeId, SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(actionA));
        Assert.Equal(1, aCalled);
        Assert.Equal(0, bCalled);
        Assert.Equal(1, cCalled);

        owner.PerformAction(mergedNodeId, SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(actionB));
        Assert.Equal(1, aCalled);
        Assert.Equal(1, bCalled);
        Assert.Equal(1, cCalled);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "MergeSemantics dispatches custom actions to the owning descendant routes to the correct sibling "
        + "descendant inside the merge group")]
    public void RoutesToTheCorrectSiblingDescendantInsideTheMergeGroup()
    {
        using FrameworkDartTester tester = CreateTester();
        // Two sibling Semantics inside a merge group, *and* a root-level
        // custom action that gets absorbed into the merge boundary. The root
        // action ensures the merge root itself has `customAction` in its
        // `_actions` map, which triggers chunhtai's bug — without it, the
        // outer guard `!result._canPerformAction(customAction)` would simply
        // pass and the inner walk would handle the dispatch.
        var semantics = new SemanticsTester(tester);

        var rootAction = new CustomSemanticsAction(label: "root");
        var firstAction = new CustomSemanticsAction(label: "first");
        var secondAction = new CustomSemanticsAction(label: "second");

        int rootCalled = 0;
        int firstCalled = 0;
        int secondCalled = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                {
                    [rootAction] = () => rootCalled++,
                },
                child: new Column(
                    children:
                    [
                        new Semantics(
                            customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                            {
                                [firstAction] = () => firstCalled++,
                            },
                            child: new Text("first child")),
                        new Semantics(
                            customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                            {
                                [secondAction] = () => secondCalled++,
                            },
                            child: new Text("second child")),
                    ])))));

        int mergedNodeId = tester.GetSemantics(Find.Text("first child")).Id;
        SemanticsOwner owner = tester.Binding.PipelineOwner.SemanticsOwner!;

        // The second sibling's action — would route to the merge root with
        // the broken outer-guard logic and fall through to a no-op.
        owner.PerformAction(
            mergedNodeId,
            SemanticsActions.CustomAction,
            CustomSemanticsAction.GetIdentifier(secondAction));
        Assert.Equal(0, rootCalled);
        Assert.Equal(0, firstCalled);
        Assert.Equal(1, secondCalled);

        owner.PerformAction(
            mergedNodeId,
            SemanticsActions.CustomAction,
            CustomSemanticsAction.GetIdentifier(firstAction));
        Assert.Equal(0, rootCalled);
        Assert.Equal(1, firstCalled);
        Assert.Equal(1, secondCalled);

        // The root action itself should still resolve to the merge root.
        owner.PerformAction(
            mergedNodeId,
            SemanticsActions.CustomAction,
            CustomSemanticsAction.GetIdentifier(rootAction));
        Assert.Equal(1, rootCalled);
        Assert.Equal(1, firstCalled);
        Assert.Equal(1, secondCalled);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "MergeSemantics dispatches custom actions to the owning descendant performActionAt routes custom "
        + "actions through merged descendants")]
    public void PerformActionAtRoutesCustomActionsThroughMergedDescendants()
    {
        using FrameworkDartTester tester = CreateTester();
        // Covers _getSemanticsActionHandlerForPosition, which TalkBack uses for
        // double-tap dispatch and which the original PR also touched.
        var semantics = new SemanticsTester(tester);

        var outerAction = new CustomSemanticsAction(label: "outer");
        var innerAction = new CustomSemanticsAction(label: "inner");

        int outerCalled = 0;
        int innerCalled = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: 100.0,
                height: 100.0,
                child: new MergeSemantics(child: new Semantics(
                    customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                    {
                        [outerAction] = () => outerCalled++,
                    },
                    child: new Semantics(
                        customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                        {
                            [innerAction] = () => innerCalled++,
                        },
                        child: new Text("hit"))))))));

        // performActionAt expects positions in the root semantics node's
        // coordinate space, which is physical pixels — see SemanticsDebugger.
        Offset center = tester.GetCenter(Find.Text("hit")) * tester.View.DevicePixelRatio;
        SemanticsOwner owner = tester.Binding.PipelineOwner.SemanticsOwner!;

        owner.PerformActionAt(center, SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(innerAction));
        Assert.Equal(1, innerCalled);
        Assert.Equal(0, outerCalled);

        owner.PerformActionAt(center, SemanticsActions.CustomAction, CustomSemanticsAction.GetIdentifier(outerAction));
        Assert.Equal(1, innerCalled);
        Assert.Equal(1, outerCalled);

        semantics.Dispose();
    }
}
