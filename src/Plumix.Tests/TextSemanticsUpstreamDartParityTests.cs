using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/text_semantics_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextSemanticsUpstreamDartParityTests
{
    [Fact(DisplayName = "SemanticsNode ids are stable")]
    public void SemanticsNodeIdsAreStable()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for b/151732341.
        var semantics = new SemanticsTester(tester);
        var recognizer1 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer1.Dispose());
        var recognizer2 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer2.Dispose());
        var recognizer3 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer3.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Text.Rich(new TextSpan(
                text: "Hallo ",
                recognizer: DartMatchers.Also(
                    recognizer1,
                    it =>
                    {
                        it.OnTap = () => { };
                    }),
                children:
                [
                    new TextSpan(
                        text: "Welt ",
                        recognizer: DartMatchers.Also(
                            recognizer2,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(
                        text: "!!!",
                        recognizer: DartMatchers.Also(
                            recognizer3,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ]))));
        Finds.OneWidget(Find.Text("Hallo Welt !!!"));
        SemanticsNode node = tester.GetSemantics(Find.Text("Hallo Welt !!!"));
        Dictionary<string, int> labelToNodeId = new Dictionary<string, int>();
        node.VisitChildren(node =>
        {
            labelToNodeId[node.Label] = node.Id;
            return true;
        });
        Assert.Equal(1, node.Id);
        Assert.Equal(2, labelToNodeId.GetValueOrDefault("Hallo "));
        Assert.Equal(3, labelToNodeId.GetValueOrDefault("Welt "));
        Assert.Equal(4, labelToNodeId.GetValueOrDefault("!!!"));
        Assert.Equal(3, labelToNodeId.Count);

        // Rebuild semantics.
        tester.RenderObject<RenderObject>(Find.Text("Hallo Welt !!!")).MarkNeedsSemanticsUpdate();
        tester.Pump();

        SemanticsNode nodeAfterRebuild = tester.GetSemantics(Find.Text("Hallo Welt !!!"));
        Dictionary<string, int> labelToNodeIdAfterRebuild = new Dictionary<string, int>();
        nodeAfterRebuild.VisitChildren(node =>
        {
            labelToNodeIdAfterRebuild[node.Label] = node.Id;
            return true;
        });

        // Node IDs are stable.
        Assert.Equal(node.Id, nodeAfterRebuild.Id);
        Assert.Equal(labelToNodeId.GetValueOrDefault("Hallo "), labelToNodeIdAfterRebuild.GetValueOrDefault("Hallo "));
        Assert.Equal(labelToNodeId.GetValueOrDefault("Welt "), labelToNodeIdAfterRebuild.GetValueOrDefault("Welt "));
        Assert.Equal(labelToNodeId.GetValueOrDefault("!!!"), labelToNodeIdAfterRebuild.GetValueOrDefault("!!!"));
        Assert.Equal(3, labelToNodeIdAfterRebuild.Count);

        var recognizer4 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer4.Dispose());
        var recognizer5 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer5.Dispose());

        // Remove one node.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Text.Rich(new TextSpan(
                text: "Hallo ",
                recognizer: DartMatchers.Also(
                    recognizer4,
                    it =>
                    {
                        it.OnTap = () => { };
                    }),
                children:
                [
                    new TextSpan(
                        text: "Welt ",
                        recognizer: DartMatchers.Also(
                            recognizer5,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ]))));

        SemanticsNode nodeAfterRemoval = tester.GetSemantics(Find.Text("Hallo Welt "));
        Dictionary<string, int> labelToNodeIdAfterRemoval = new Dictionary<string, int>();
        nodeAfterRemoval.VisitChildren(node =>
        {
            labelToNodeIdAfterRemoval[node.Label] = node.Id;
            return true;
        });

        // Node IDs are stable.
        Assert.Equal(node.Id, nodeAfterRemoval.Id);
        Assert.Equal(labelToNodeId.GetValueOrDefault("Hallo "), labelToNodeIdAfterRemoval.GetValueOrDefault("Hallo "));
        Assert.Equal(labelToNodeId.GetValueOrDefault("Welt "), labelToNodeIdAfterRemoval.GetValueOrDefault("Welt "));
        Assert.Equal(2, labelToNodeIdAfterRemoval.Count);

        var recognizer6 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer6.Dispose());
        var recognizer7 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer7.Dispose());
        var recognizer8 = new TapGestureRecognizer();
        tester.AddTearDown(() => recognizer8.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Text.Rich(new TextSpan(
                text: "Hallo ",
                recognizer: DartMatchers.Also(
                    recognizer6,
                    it =>
                    {
                        it.OnTap = () => { };
                    }),
                children:
                [
                    new TextSpan(
                        text: "Welt ",
                        recognizer: DartMatchers.Also(
                            recognizer7,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                    new TextSpan(
                        text: "!!!",
                        recognizer: DartMatchers.Also(
                            recognizer8,
                            it =>
                            {
                                it.OnTap = () => { };
                            })),
                ]))));
        Finds.OneWidget(Find.Text("Hallo Welt !!!"));
        SemanticsNode nodeAfterAddition = tester.GetSemantics(Find.Text("Hallo Welt !!!"));
        Dictionary<string, int> labelToNodeIdAfterAddition = new Dictionary<string, int>();
        nodeAfterAddition.VisitChildren(node =>
        {
            labelToNodeIdAfterAddition[node.Label] = node.Id;
            return true;
        });

        // New node gets a new ID.
        Assert.Equal(node.Id, nodeAfterAddition.Id);
        Assert.Equal(
            labelToNodeId.GetValueOrDefault("Hallo "),
            labelToNodeIdAfterAddition.GetValueOrDefault("Hallo "));
        Assert.Equal(labelToNodeId.GetValueOrDefault("Welt "), labelToNodeIdAfterAddition.GetValueOrDefault("Welt "));
        Assert.NotEqual(labelToNodeId.GetValueOrDefault("!!!"), labelToNodeIdAfterAddition.GetValueOrDefault("!!!"));
        Assert.NotNull(labelToNodeIdAfterAddition.GetValueOrDefault("!!!"));
        Assert.Equal(3, labelToNodeIdAfterAddition.Count);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SemanticsIdentifier creates a functional SemanticsNode")]
    public void SemanticsIdentifierCreatesAFunctionalSemanticsNode()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: Text.Rich(new TextSpan(
                text: "Hello, ",
                children:
                [
                    new TextSpan(text: "1 new "),
                    new TextSpan(text: "semantics node ", semanticsIdentifier: "new_semantics_node"),
                    new TextSpan(text: "has been "),
                    new TextSpan(text: "created."),
                ]))));
        Finds.OneWidget(Find.Text("Hello, 1 new semantics node has been created."));
        SemanticsNode node = tester.GetSemantics(Find.Text("Hello, 1 new semantics node has been created."));
        Dictionary<string, string> labelToNodeId = new Dictionary<string, string>();
        node.VisitChildren(node =>
        {
            labelToNodeId[node.Label] = node.Identifier;
            return true;
        });
        Assert.Equal(1, node.Id);
        Assert.Equal("", labelToNodeId.GetValueOrDefault("Hello, 1 new "));
        Assert.Equal("new_semantics_node", labelToNodeId.GetValueOrDefault("semantics node "));
        Assert.Equal("", labelToNodeId.GetValueOrDefault("has been created."));
        Assert.Equal(3, labelToNodeId.Count);
    }

    [Fact(DisplayName =
        "GIVEN a Text widget with a locale WHEN semantics are built THEN the SemanticsNode contains the "
        + "correct language tag")]
    public void GIVENATextWidgetWithALocaleWHENSemanticsAreBuiltTHENTheSemanticsNodeContainsTheC()
    {
        using var tester = new FrameworkDartTester();
        var locale = new Locale("de", "DE");

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Text("Flutter 2050", locale: locale)));

        SemanticsNode node = tester.GetSemantics(Find.ByType<Directionality>());
        var localeStringAttribute = (LocaleStringAttribute)node.AttributedLabel.Attributes[0];

        Assert.Equal("Flutter 2050", node.Label);
        Assert.Equal("de-DE", localeStringAttribute.Locale);
    }

    [Fact(DisplayName =
        "GIVEN a Text with a locale is within a SelectionContainer WHEN semantics are built THEN the "
        + "SemanticsNode contains the correct language tag")]
    public void GIVENATextWithALocaleIsWithinASelectionContainerWHENSemanticsAreBuiltTHENTheSema()
    {
        using var tester = new FrameworkDartTester();
        var locale = new Locale("de", "DE");
        const string text = "Flutter 2050";

        tester.PumpWidget(new TestWidgetsApp(home: new SelectableRegion(
            selectionControls: EmptyTextSelectionControls.Instance,
            child: new Text(text, locale: locale))));
        tester.PumpAndSettle();

        SemanticsNode root = tester.Binding.PipelineOwner.SemanticsOwner!.RootNode!;
        List<SemanticsNode> queue = [root];
        SemanticsNode? targetNode = null;
        while (queue.Count > 0)
        {
            SemanticsNode node = queue.TakeAt(0);
            if (node.Label == text)
            {
                targetNode = node;
                break;
            }
            queue.AddRange(node.DebugListChildrenInOrder(DebugSemanticsDumpOrder.TraversalOrder));
        }
        var localeStringAttribute = (LocaleStringAttribute)targetNode!.AttributedLabel.Attributes[0];

        Assert.Equal(text, targetNode.Label);
        Assert.Equal("de-DE", localeStringAttribute.Locale);
    }

    [Fact(DisplayName = "Text with semanticsIdentifier is not absorbed by route-scoping ancestor")]
    public void TextWithSemanticsIdentifierIsNotAbsorbedByRouteScopingAncestor()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                scopesRoute: true,
                explicitChildNodes: true,
                child: new Text("Dialog Text", semanticsIdentifier: "dialog-text-identifier"))));

        SemanticsNode root = tester.Binding.PipelineOwner.SemanticsOwner!.RootNode!;
        List<SemanticsNode> allNodes = [];
        void CollectNodes(SemanticsNode node)
        {
            allNodes.Add(node);
            node.VisitChildren(child =>
            {
                CollectNodes(child);
                return true;
            });
        }

        CollectNodes(root);

        SemanticsNode? routeNode = allNodes.Where(n => n.Flags.HasFlag(SemanticsFlags.ScopesRoute)).FirstOrDefault();
        SemanticsNode? textNode = allNodes.Where(n => n.Identifier == "dialog-text-identifier").FirstOrDefault();

        Assert.NotNull(routeNode);
        Assert.NotNull(textNode);
        Assert.Equal("Dialog Text", textNode!.Label);

        Assert.NotEqual("dialog-text-identifier", routeNode!.Identifier);
        Assert.NotEqual(routeNode.Id, textNode.Id);

        semantics.Dispose();
    }
}
