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

// Dart parity source: flutter/packages/flutter/test/semantics/semantics_update_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsUpdateUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics update does not send update for merged nodes.")]
    public void SemanticsUpdateDoesNotSendUpdateForMergedNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        // Pumps a placeholder to trigger the warm up frame.
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        // The warm up frame will send update for an empty semantics tree. We
        // ignore this one time update.
        SemanticsUpdateBuilderSpy.Observations.Clear();

        // Builds the real widget tree.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                label: "outer",
                child: new Semantics(label: "inner", container: true, child: new Text("text"))))));

        Assert.Equal(2, SemanticsUpdateBuilderSpy.Observations.Count);

        Assert.True(SemanticsUpdateBuilderSpy.Observations.ContainsKey(0));
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[0].ChildrenInTraversalOrder.Count);
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[0].ChildrenInTraversalOrder[0]);

        Assert.True(SemanticsUpdateBuilderSpy.Observations.ContainsKey(1));
        Assert.Equal(0, SemanticsUpdateBuilderSpy.Observations[1].ChildrenInTraversalOrder.Count);
        Assert.Equal(
            "outer\n" + "inner\n" + "text",
            SemanticsUpdateBuilderSpy.Observations[1].Data.Label);

        SemanticsUpdateBuilderSpy.Observations.Clear();

        // Updates the inner semantics label and verifies it only sends update for
        // the merged parent.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MergeSemantics(child: new Semantics(
                label: "outer",
                child: new Semantics(label: "inner-updated", container: true, child: new Text("text"))))));
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations.Count);

        Assert.True(SemanticsUpdateBuilderSpy.Observations.ContainsKey(1));
        Assert.Equal(0, SemanticsUpdateBuilderSpy.Observations[1].ChildrenInTraversalOrder.Count);
        Assert.Equal(
            "outer\n" + "inner-updated\n" + "text",
            SemanticsUpdateBuilderSpy.Observations[1].Data.Label);

        SemanticsUpdateBuilderSpy.Observations.Clear();
        handle.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Semantics update receives attributed text")]
    public void SemanticsUpdateReceivesAttributedText()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        // Pumps a placeholder to trigger the warm up frame.
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        // The warm up frame will send update for an empty semantics tree. We
        // ignore this one time update.
        SemanticsUpdateBuilderSpy.Observations.Clear();

        // Builds the real widget tree.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                attributedLabel: new AttributedString(
                    "label",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 5))]),
                attributedValue: new AttributedString(
                    "value",
                    attributes:
                    [
                        new LocaleStringAttribute(
                            Range: new TextRange(Start: 0, End: 5),
                            Locale: "en-MX"),
                    ]),
                attributedHint: new AttributedString(
                    "hint",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 1, End: 2))]),
                child: new Placeholder())));

        Assert.Equal(2, SemanticsUpdateBuilderSpy.Observations.Count);

        Assert.True(SemanticsUpdateBuilderSpy.Observations.ContainsKey(0));
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[0].ChildrenInTraversalOrder.Count);
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[0].ChildrenInTraversalOrder[0]);

        Assert.True(SemanticsUpdateBuilderSpy.Observations.ContainsKey(1));
        Assert.Equal(0, SemanticsUpdateBuilderSpy.Observations[1].ChildrenInTraversalOrder.Count);
        Assert.Equal("label", SemanticsUpdateBuilderSpy.Observations[1].Data.Label);
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedLabel.Attributes.Count);
        Assert.True(
            SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedLabel.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(
            new TextRange(Start: 0, End: 5),
            SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedLabel.Attributes[0].Range);

        Assert.Equal("value", SemanticsUpdateBuilderSpy.Observations[1].Data.Value);
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedValue.Attributes.Count);
        Assert.True(
            SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedValue.Attributes[0] is LocaleStringAttribute);
        var localeAttribute =
            (LocaleStringAttribute)SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedValue.Attributes[0];
        Assert.Equal(new TextRange(Start: 0, End: 5), localeAttribute.Range);
        Assert.Equal("en-MX", localeAttribute.Locale);

        Assert.Equal("hint", SemanticsUpdateBuilderSpy.Observations[1].Data.Hint);
        Assert.Equal(1, SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedHint.Attributes.Count);
        Assert.True(
            SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedHint.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(
            new TextRange(Start: 1, End: 2),
            SemanticsUpdateBuilderSpy.Observations[1].Data.AttributedHint.Attributes[0].Range);

        Assert.Equal(
            "Semantics("
                + "container: false, "
                + "properties: SemanticsProperties, "
                + "attributedLabel: \"label\" [SpellOutStringAttribute(TextRange(start: 0, end: 5))], "
                + "attributedValue: \"value\" [LocaleStringAttribute(TextRange(start: 0, end: 5), en-MX)], "
                + "attributedHint: \"hint\" [SpellOutStringAttribute(TextRange(start: 1, end: 2))]"
                + ")",
            tester.Widget<Widget>(Find.ByType<Semantics>()).ToString());

        SemanticsUpdateBuilderSpy.Observations.Clear();
        handle.Dispose();
    }

    [Fact(DisplayName = "Semantics update receives correct traversal transform with nested OverlayPortals")]
    public void SemanticsUpdateReceivesCorrectTraversalTransformWithNestedOverlayPortals()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        // Pumps a placeholder to trigger the warm up frame.
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        // The warm up frame will send update for an empty semantics tree. We
        // ignore this one time update.
        SemanticsUpdateBuilderSpy.Observations.Clear();
        var controller1 = new OverlayPortalController();
        controller1.Show();
        var controller2 = new OverlayPortalController();
        controller2.Show();

        var entry = new OverlayEntry(builder: context => new OverlayPortal(
            controller: controller1,
            child: new TestButton(onPressed: () => { }, child: new Text("a")),
            overlayChildBuilder: context => new Positioned(
                left: 10.0,
                top: 11.0,
                child: new OverlayPortal(
                    controller: controller2,
                    child: new TestButton(onPressed: () => { }, child: new Text("b")),
                    overlayChildBuilder: context =>
                    {
                        // (100, 200) in 'b's coordinates.
                        return new Positioned(
                            left: 110.0,
                            top: 211.0,
                            child: new TestButton(onPressed: () => { }, child: new Text("c")));
                    }))));
        AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        // Builds the real widget tree.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(initialEntries: [entry])));

        // traversal parent of 'b',
        Assert.Equal(
            Matrix4.TranslationValues(10.0, 11.0, 0.0).Storage,
            (SemanticsUpdateBuilderSpy.Observations[4].Transform ?? Matrix4.Identity()).Storage);
        // 'b'
        Assert.Equal(
            Matrix4.Identity().Storage,
            (SemanticsUpdateBuilderSpy.Observations[5].Transform ?? Matrix4.Identity()).Storage);
        // parent of 'c', inverse of node#4's transform.
        Assert.Equal(
            Matrix4.TranslationValues(-10.0, -11.0, 0.0).Storage,
            (SemanticsUpdateBuilderSpy.Observations[6].Transform ?? Matrix4.Identity()).Storage);
        // 'c'
        Assert.Equal(
            Matrix4.TranslationValues(110.0, 211.0, 0.0).Storage,
            (SemanticsUpdateBuilderSpy.Observations[7].Transform ?? Matrix4.Identity()).Storage);
        SemanticsUpdateBuilderSpy.Observations.Clear();
        handle.Dispose();
    }

    [Fact(DisplayName = "Semantics update does not leak nodes to hit-test order when traversal parent is missing")]
    public void SemanticsUpdateDoesNotLeakNodesToHitTestOrderWhenTraversalParentIsMissing()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        // Pumps a placeholder to trigger the warm up frame.
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        SemanticsUpdateBuilderSpy.Observations.Clear();

        const string identifier = "111";
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(traversalChildIdentifier: identifier, child: SizedBox.Square(dimension: 10.0)),
                    SizedBox.Square(dimension: 10.0),
                ])));

        // SemanticsNode#0 (root) should have 0 children in both traversal order and hit-test order,
        // and the orphan traversal child should not be sent in the update.
        Assert.Equal([0], SemanticsUpdateBuilderSpy.Observations.Keys);
        SemanticsNodeUpdate? rootObservation = SemanticsUpdateBuilderSpy.Observations.GetValueOrDefault(0);
        Assert.NotNull(rootObservation);
        Assert.Empty(rootObservation!.ChildrenInTraversalOrder);
        Assert.Empty(rootObservation.ChildrenInHitTestOrder);

        SemanticsUpdateBuilderSpy.Observations.Clear();
        handle.Dispose();
    }

    [Fact(DisplayName = "Semantics update skips OverlayPortal traversal child while anchor is hidden by Opacity "
        + "and sends it when anchor becomes visible")]
    public void SemanticsUpdateSkipsOverlayPortalTraversalChildWhileAnchorIsHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        Dictionary<int, SemanticsNodeUpdate> observations = SemanticsUpdateBuilderSpy.Observations;
        observations.Clear();

        var controller = new OverlayPortalController();
        controller.Show();
        var opacity = new ValueNotifier<double>(0.0);
        AddTearDown(opacity.Dispose);
        var entry = new OverlayEntry(builder: _ => new ValueListenableBuilder<double>(
            valueListenable: opacity,
            builder: (_, value, _) => new Opacity(
                opacity: value,
                child: new OverlayPortal(
                    controller: controller,
                    overlayChildBuilder: _ => new TestButton(onPressed: () => { }, child: new Text("portal child")),
                    child: new TestButton(onPressed: () => { }, child: new Text("anchor"))))));
        AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        // The anchor (traversal parent) is excluded from semantics while the deferred layout box (traversal
        // child) is mounted on the overlay: no orphan node may be sent.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(initialEntries: [entry])));
        AssertOnlyAnEmptyRoot();

        // The anchor enters the tree: everything is updated and connected.
        observations.Clear();
        opacity.Value = 1.0;
        tester.Pump();
        HashSet<int> traversal = [.. observations.Values.SelectMany(node => node.ChildrenInTraversalOrder)];
        HashSet<int> hitTest = [.. observations.Values.SelectMany(node => node.ChildrenInHitTestOrder)];
        Assert.All(observations.Keys.Where(id => id != 0), id =>
        {
            Assert.Contains(id, traversal);
            Assert.Contains(id, hitTest);
        });
        Assert.Contains(observations.Values, node => node.Data.Label == "anchor");
        Assert.Contains(observations.Values, node => node.Data.Label == "portal child");

        // The traversal parent detaches while the deferred layout box stays attached to the overlay.
        observations.Clear();
        opacity.Value = 0.0;
        tester.Pump();
        AssertOnlyAnEmptyRoot();

        observations.Clear();
        handle.Dispose();

        void AssertOnlyAnEmptyRoot()
        {
            Assert.Equal([0], observations.Keys);
            Assert.Empty(observations[0].ChildrenInTraversalOrder);
            Assert.Empty(observations[0].ChildrenInHitTestOrder);
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/190357.
    [Fact(DisplayName = "Semantics update does not serialize orphan nodes when pushing and popping a route with "
        + "OverlayPortal")]
    public void SemanticsUpdateDoesNotSerializeOrphanNodesWhenPushingAndPoppingARoute()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        Dictionary<int, SemanticsNodeUpdate> observations = SemanticsUpdateBuilderSpy.Observations;
        observations.Clear();
        var activeTree = new Dictionary<int, SemanticsNodeUpdate>();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        var portalController = new OverlayPortalController();
        portalController.Show();

        tester.PumpWidget(new WidgetsApp(
            navigatorKey: navigatorKey,
            color: new Color(0xFF000000),
            onGenerateRoute: _ => new PageRouteBuilder(
                pageBuilder: (_, _, _) => new TestButton(onPressed: () => { }, child: new Text("home")))));
        VerifyAndCommitUpdate();

        // The transition starts at opacity 0.0 and the route holds an active OverlayPortal, like a slider.
        _ = navigatorKey.CurrentState!.Push(new PageRouteBuilder(
            pageBuilder: (_, animation, _) => new FadeTransition(
                opacity: animation,
                child: new OverlayPortal(
                    controller: portalController,
                    overlayChildBuilder: _ => SizedBox.Shrink(),
                    child: new TestButton(onPressed: () => { }, child: new Text("pushed slider"))))));
        PumpTransition();
        Assert.Contains(activeTree.Values, node => node.Data.Label == "pushed slider");

        navigatorKey.CurrentState!.Pop();
        PumpTransition();
        handle.Dispose();

        void PumpTransition()
        {
            for (int i = 0; i < 10; i++)
            {
                tester.Pump(TimeSpan.FromMilliseconds(50));
                VerifyAndCommitUpdate();
            }
        }

        void VerifyAndCommitUpdate()
        {
            if (observations.Count == 0)
            {
                return;
            }

            foreach ((int id, SemanticsNodeUpdate node) in observations)
            {
                activeTree[id] = node;
            }

            HashSet<int> traversal = [];
            HashSet<int> hitTest = [];
            Walk(0, traversal, node => node.ChildrenInTraversalOrder);
            Walk(0, hitTest, node => node.ChildrenInHitTestOrder);
            Assert.True(traversal.IsSupersetOf(observations.Keys));
            Assert.True(hitTest.IsSupersetOf(observations.Keys));
            Assert.True(traversal.SetEquals(hitTest));
            foreach (int id in activeTree.Keys.Where(id => !traversal.Contains(id)).ToArray())
            {
                activeTree.Remove(id);
            }

            observations.Clear();
        }

        void Walk(int id, HashSet<int> reachable, Func<SemanticsNodeUpdate, IReadOnlyList<int>> children)
        {
            Assert.True(activeTree.ContainsKey(id), $"Node {id} was never sent in an update");
            if (!reachable.Add(id))
            {
                return;
            }

            foreach (int child in children(activeTree[id]))
            {
                Walk(child, reachable, children);
            }
        }
    }

    [Fact(DisplayName = "Semantics update removes detached OverlayPortal traversal child")]
    public void SemanticsUpdateRemovesDetachedOverlayPortalTraversalChild()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsUpdateBuilderSpy.Watch(tester);
        tester.PumpWidget(new Placeholder(), phase: EnginePhase.Build);
        SemanticsUpdateBuilderSpy.Observations.Clear();

        var controller = new OverlayPortalController();
        controller.Show();
        var entry = new OverlayEntry(builder: context => new OverlayPortal(
            controller: controller,
            child: new TestButton(onPressed: () => { }, child: new Text("anchor")),
            overlayChildBuilder: context => new TestButton(onPressed: () => { }, child: new Text("menu item"))));
        AddTearDown(() =>
        {
            entry.Remove();
            entry.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(initialEntries: [entry])));

        int anchorId = SemanticsUpdateBuilderSpy.Observations.Single(entry => entry.Value.Data.Label == "anchor").Key;
        int menuItemId =
            SemanticsUpdateBuilderSpy.Observations.Single(entry => entry.Value.Data.Label == "menu item").Key;
        Assert.True(SemanticsUpdateBuilderSpy.Observations.Values.Any(
            observation => observation.ChildrenInTraversalOrder.Contains(
            menuItemId)));

        SemanticsUpdateBuilderSpy.Observations.Clear();
        controller.Hide();
        tester.Pump();

        Assert.False(SemanticsUpdateBuilderSpy.Observations.ContainsKey(menuItemId));
        Assert.True(SemanticsUpdateBuilderSpy.Observations.Values.Any(observation =>
            observation.ChildrenInTraversalOrder.SequenceEqual([anchorId])));
        Assert.False(SemanticsUpdateBuilderSpy.Observations.Values.Any(
            observation => observation.ChildrenInTraversalOrder.Contains(
            menuItemId)));
        SemanticsUpdateBuilderSpy.Observations.Clear();
        handle.Dispose();
    }

    // Dart's binding hands out a spying SemanticsUpdateBuilder; Plumix's update reaches the view with its nodes.
    private static class SemanticsUpdateBuilderSpy
    {
        public static Dictionary<int, SemanticsNodeUpdate> Observations { get; } = [];

        public static void Watch(FrameworkDartTester tester) => tester.View.FlutterView.SemanticsUpdated += update =>
        {
            foreach (SemanticsNodeUpdate node in update.Nodes)
            {
                Observations.Add(node.Id, node);
            }
        };
    }
}
