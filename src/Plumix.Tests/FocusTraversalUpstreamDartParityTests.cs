using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/focus_traversal_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FocusTraversalUpstreamDartParityTests
{
    [Fact(DisplayName = "WidgetOrderTraversalPolicy Find the initial focus if there is none yet.")]
    public void FindTheInitialFocusIfThereIsNoneYet()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new FocusScope(
                key: key1,
                child: new Column(
                    children:
                    [
                        new Focus(key: key2, child: new SizedBox(key: key3, width: 100.0, height: 100.0)),
                        new Focus(key: key4, child: new SizedBox(key: key5, width: 100.0, height: 100.0)),
                    ]))));

        Element firstChild = tester.Element(Find.ByKey(key3));
        Element secondChild = tester.Element(Find.ByKey(key5));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        secondFocusNode.NextFocus();

        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName =
        "WidgetOrderTraversalPolicy Find the initial focus if there is none yet and traversing backwards.")]
    public void FindTheInitialFocusIfThereIsNoneYetAndTraversingBackwards()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new FocusScope(
                key: key1,
                child: new Column(
                    children:
                    [
                        new Focus(key: key2, child: new SizedBox(key: key3, width: 100.0, height: 100.0)),
                        new Focus(key: key4, child: new SizedBox(key: key5, width: 100.0, height: 100.0)),
                    ]))));

        Element firstChild = tester.Element(Find.ByKey(key3));
        Element secondChild = tester.Element(Find.ByKey(key5));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;

        Assert.False(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);

        secondFocusNode.PreviousFocus();

        tester.Pump();

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "WidgetOrderTraversalPolicy focus traversal should work case 1")]
    public void FocusTraversalShouldWorkCase1()
    {
        using var tester = new FrameworkDartTester();
        var outer1 = new FocusNode(debugLabel: "outer1", skipTraversal: true);
        var outer2 = new FocusNode(debugLabel: "outer2", skipTraversal: true);
        var inner1 = new FocusNode(debugLabel: "inner1");
        var inner2 = new FocusNode(debugLabel: "inner2");
        tester.AddTearDown(() =>
        {
            outer1.Dispose();
            outer2.Dispose();
            inner1.Dispose();
            inner2.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(child: new Row(
                children:
                [
                    new FocusScope(child: new Focus(
                        focusNode: outer1,
                        child: new Focus(focusNode: inner1, child: new SizedBox(width: 10.0, height: 10.0)))),
                    new FocusScope(child: new Focus(
                        focusNode: outer2,
                        child: new Padding(
                            insets: EdgeInsets.All(5.0),
                            child: new Focus(focusNode: inner2, child: new SizedBox(width: 10.0, height: 10.0))))),
                ]))));

        Assert.Null(FocusManager.Instance.PrimaryFocus);
        inner1.RequestFocus();
        tester.Pump();
        Assert.Equal(inner1, FocusManager.Instance.PrimaryFocus);
        outer2.NextFocus();
        tester.Pump();
        Assert.Equal(inner2, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName = "WidgetOrderTraversalPolicy focus traversal should work case 2")]
    public void FocusTraversalShouldWorkCase2()
    {
        using var tester = new FrameworkDartTester();
        var outer1 = new FocusNode(debugLabel: "outer1", skipTraversal: true);
        var outer2 = new FocusNode(debugLabel: "outer2", skipTraversal: true);
        var inner1 = new FocusNode(debugLabel: "inner1");
        var inner2 = new FocusNode(debugLabel: "inner2");
        tester.AddTearDown(() =>
        {
            outer1.Dispose();
            outer2.Dispose();
            inner1.Dispose();
            inner2.Dispose();
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(child: new Row(
                children:
                [
                    new FocusScope(child: new Focus(
                        focusNode: outer1,
                        child: new Focus(focusNode: inner1, child: new SizedBox(width: 10.0, height: 10.0)))),
                    new FocusScope(child: new Focus(
                        focusNode: outer2,
                        child: new Focus(focusNode: inner2, child: new SizedBox(width: 10.0, height: 10.0)))),
                ]))));

        Assert.Null(FocusManager.Instance.PrimaryFocus);
        inner1.RequestFocus();
        tester.Pump();
        Assert.Equal(inner1, FocusManager.Instance.PrimaryFocus);
        outer2.NextFocus();
        tester.Pump();
        Assert.Equal(inner2, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName = "WidgetOrderTraversalPolicy Move focus to next node.")]
    public void MoveFocusToNextNode()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        var key6 = new LabeledGlobalKey<State>("6");
        bool? focus1 = null;
        bool? focus2 = null;
        bool? focus3 = null;
        bool? focus5 = null;
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new FocusScope(
                debugLabel: "key1",
                key: key1,
                onFocusChange: focus => focus1 = focus,
                child: new Column(
                    children:
                    [
                        new FocusScope(
                            debugLabel: "key2",
                            key: key2,
                            onFocusChange: focus => focus2 = focus,
                            child: new Column(
                                children:
                                [
                                    new Focus(
                                        debugLabel: "key3",
                                        key: key3,
                                        onFocusChange: focus => focus3 = focus,
                                        child: new Container(key: key4)),
                                    new Focus(
                                        debugLabel: "key5",
                                        key: key5,
                                        onFocusChange: focus => focus5 = focus,
                                        child: new Container(key: key6)),
                                ])),
                    ]))));

        Element firstChild = tester.Element(Find.ByKey(key4));
        Element secondChild = tester.Element(Find.ByKey(key6));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        firstFocusNode.RequestFocus();

        tester.Pump();

        Assert.True(focus1);
        Assert.True(focus2);
        Assert.True(focus3);
        Assert.Null(focus5);
        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        focus1 = null;
        focus2 = null;
        focus3 = null;
        focus5 = null;

        Focus.Of(firstChild).NextFocus();

        tester.Pump();

        Assert.Null(focus1);
        Assert.Null(focus2);
        Assert.False(focus3);
        Assert.True(focus5);
        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        focus1 = null;
        focus2 = null;
        focus3 = null;
        focus5 = null;

        Focus.Of(firstChild).NextFocus();

        tester.Pump();

        Assert.Null(focus1);
        Assert.Null(focus2);
        Assert.True(focus3);
        Assert.False(focus5);
        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        focus1 = null;
        focus2 = null;
        focus3 = null;
        focus5 = null;

        // Tests that can still move back to original node.
        Focus.Of(firstChild).PreviousFocus();

        tester.Pump();

        Assert.Null(focus1);
        Assert.Null(focus2);
        Assert.False(focus3);
        Assert.True(focus5);
        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "WidgetOrderTraversalPolicy Move focus to previous node.")]
    public void MoveFocusToPreviousNode()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        var key6 = new LabeledGlobalKey<State>("6");
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new FocusScope(
                key: key1,
                child: new Column(
                    children:
                    [
                        new FocusScope(
                            key: key2,
                            child: new Column(
                                children:
                                [
                                    new Focus(key: key3, child: new Container(key: key4)),
                                    new Focus(key: key5, child: new Container(key: key6)),
                                ])),
                    ]))));

        Element firstChild = tester.Element(Find.ByKey(key4));
        Element secondChild = tester.Element(Find.ByKey(key6));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        secondFocusNode.RequestFocus();

        tester.Pump();

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        Focus.Of(firstChild).PreviousFocus();

        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        Focus.Of(firstChild).PreviousFocus();

        tester.Pump();

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        // Tests that can still move back to original node.
        Focus.Of(firstChild).NextFocus();

        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "WidgetOrderTraversalPolicy Move focus to next/previous node while skipping nodes in policy")]
    public void MoveFocusToNextPreviousNodeWhileSkippingNodesInPolicy()
    {
        using var tester = new FrameworkDartTester();
        var nodes = Enumerable.Range(0, 7).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new FocusTraversalGroup(
            policy: new SkipAllButFirstAndLastPolicy(),
            child: new Column(
                children: Enumerable.Range(0, nodes.Count).Select((int index) => new Focus(
                    focusNode: nodes[index],
                    child: new SizedBox())).ToList())));

        nodes[2].RequestFocus();
        tester.Pump();

        Assert.True(nodes[2].HasPrimaryFocus);

        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();

        Assert.True(nodes[6].HasPrimaryFocus);

        FocusManager.Instance.PrimaryFocus!.PreviousFocus();
        tester.Pump();

        Assert.True(nodes[0].HasPrimaryFocus);
    }

    [Fact(DisplayName = "WidgetOrderTraversalPolicy Find the initial focus when a route is pushed or popped.")]
    public void FindTheInitialFocusWhenARouteIsPushedOrPopped()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var testNode1 = new FocusNode(debugLabel: "First Focus Node");
        tester.AddTearDown(() => testNode1.Dispose());
        var testNode2 = new FocusNode(debugLabel: "Second Focus Node");
        tester.AddTearDown(() => testNode2.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(),
            child: new Center(child: new Builder(builder: context => new TestButton(
                key: key1,
                focusNode: testNode1,
                autofocus: true,
                onPressed: () => Navigator.Of(context)
                    .Push(new PageRouteBuilder(pageBuilder: (context, animation,
                        secondaryAnimation) => new Center(child: new TestButton(
                    key: key2,
                    focusNode: testNode2,
                    autofocus: true,
                    onPressed: () => Navigator.Of(context).Pop(),
                    child: new Text("Go Back"))))),
                child: new Text("Go Forward")))))));

        Element firstChild = tester.Element(Find.Text("Go Forward"));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        tester.Tap(Find.Text("Go Forward"));
        tester.PumpAndSettle();

        Element secondChild = tester.Element(Find.Text("Go Back"));
        FocusNode secondFocusNode = Focus.Of(secondChild);

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);

        tester.Tap(Find.Text("Go Back"));
        tester.PumpAndSettle();

        Assert.True(firstFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName =
        "WidgetOrderTraversalPolicy Custom requestFocusCallback gets called on the next/previous focus.")]
    public void CustomRequestFocusCallbackGetsCalledOnTheNextPreviousFocus()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var testNode1 = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => testNode1.Dispose());
        bool calledCallback = false;

        tester.PumpWidget(new FocusTraversalGroup(
            policy: new WidgetOrderTraversalPolicy(
                requestFocusCallback: (node, alignment, alignmentPolicy, curve, duration) => calledCallback = true),
            child: new FocusScope(
                debugLabel: "key1",
                child: new Focus(key: key1, focusNode: testNode1, child: new Container()))));

        Element element = tester.Element(Find.ByKey(key1));
        FocusNode scope = FocusScope.Of(element);
        scope.NextFocus();

        tester.Pump();

        Assert.True(calledCallback);

        calledCallback = false;

        scope.PreviousFocus();
        tester.Pump();

        Assert.True(calledCallback);
    }

    [Fact(DisplayName = "Nested navigator does not trap focus")]
    public void NestedNavigatorDoesNotTrapFocus()
    {
        using var tester = new FrameworkDartTester();
        var node1 = new FocusNode();
        tester.AddTearDown(() => node1.Dispose());
        var node2 = new FocusNode();
        tester.AddTearDown(() => node2.Dispose());
        var node3 = new FocusNode();
        tester.AddTearDown(() => node3.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: new FocusScope(child: new Column(
                    children:
                    [
                        new Focus(focusNode: node1, child: SizedBox.Square(dimension: 100.0)),
                        SizedBox.Square(
                            dimension: 100.0,
                            child: new Navigator(
                                pages:
                                [
                                    new TestPage(child: new Focus(
                                        focusNode: node2,
                                        child: SizedBox.Square(dimension: 100.0))),
                                ],
                                onPopPage: (_, _) => false)),
                        new Focus(focusNode: node3, child: new SizedBox(width: 100.0, height: 100.0)),
                    ])))));

        node1.RequestFocus();
        tester.Pump();

        Assert.True(node1.HasFocus);
        Assert.False(node2.HasFocus);
        Assert.False(node3.HasFocus);

        node1.NextFocus();
        tester.Pump();
        Assert.False(node1.HasFocus);
        Assert.True(node2.HasFocus);
        Assert.False(node3.HasFocus);

        node2.NextFocus();
        tester.Pump();
        Assert.False(node1.HasFocus);
        Assert.False(node2.HasFocus);
        Assert.True(node3.HasFocus);

        node3.NextFocus();
        tester.Pump();
        Assert.True(node1.HasFocus);
        Assert.False(node2.HasFocus);
        Assert.False(node3.HasFocus);

        node1.PreviousFocus();
        tester.Pump();
        Assert.False(node1.HasFocus);
        Assert.False(node2.HasFocus);
        Assert.True(node3.HasFocus);

        node3.PreviousFocus();
        tester.Pump();
        Assert.False(node1.HasFocus);
        Assert.True(node2.HasFocus);
        Assert.False(node3.HasFocus);

        node2.PreviousFocus();
        tester.Pump();
        Assert.True(node1.HasFocus);
        Assert.False(node2.HasFocus);
        Assert.False(node3.HasFocus);
    }

    [Fact(DisplayName = "ReadingOrderTraversalPolicy Find the initial focus if there is none yet.")]
    public void ReadingOrderTraversalPolicyFindTheInitialFocusIfThereIsNoneYet()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new ReadingOrderTraversalPolicy(),
            child: new FocusScope(
                key: key1,
                child: new Column(
                    children:
                    [
                        new Focus(key: key2, child: new SizedBox(key: key3, width: 100.0, height: 100.0)),
                        new Focus(key: key4, child: new SizedBox(key: key5, width: 100.0, height: 100.0)),
                    ]))));

        Element firstChild = tester.Element(Find.ByKey(key3));
        Element secondChild = tester.Element(Find.ByKey(key5));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        secondFocusNode.NextFocus();

        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "ReadingOrderTraversalPolicy Move reading focus to next node.")]
    public void MoveReadingFocusToNextNode()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        var key6 = new LabeledGlobalKey<State>("6");
        bool? focus1 = null;
        bool? focus2 = null;
        bool? focus3 = null;
        bool? focus5 = null;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "key1",
                    key: key1,
                    onFocusChange: focus => focus1 = focus,
                    child: new Column(
                        children:
                        [
                            new FocusScope(
                                debugLabel: "key2",
                                key: key2,
                                onFocusChange: focus => focus2 = focus,
                                child: new Row(
                                    children:
                                    [
                                        new Focus(
                                            debugLabel: "key3",
                                            key: key3,
                                            onFocusChange: focus => focus3 = focus,
                                            child: new Container(key: key4)),
                                        new Focus(
                                            debugLabel: "key5",
                                            key: key5,
                                            onFocusChange: focus => focus5 = focus,
                                            child: new Container(key: key6)),
                                    ])),
                        ])))));

        void Clear()
        {
            focus1 = null;
            focus2 = null;
            focus3 = null;
            focus5 = null;
        }

        Element firstChild = tester.Element(Find.ByKey(key4));
        Element secondChild = tester.Element(Find.ByKey(key6));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        firstFocusNode.RequestFocus();

        tester.Pump();

        Assert.True(focus1);
        Assert.True(focus2);
        Assert.True(focus3);
        Assert.Null(focus5);
        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        Focus.Of(firstChild).NextFocus();

        tester.Pump();

        Assert.Null(focus1);
        Assert.Null(focus2);
        Assert.False(focus3);
        Assert.True(focus5);
        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        Focus.Of(firstChild).NextFocus();

        tester.Pump();

        Assert.Null(focus1);
        Assert.Null(focus2);
        Assert.True(focus3);
        Assert.False(focus5);
        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        // Tests that can still move back to original node.
        Focus.Of(firstChild).PreviousFocus();

        tester.Pump();

        Assert.Null(focus1);
        Assert.Null(focus2);
        Assert.False(focus3);
        Assert.True(focus5);
        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "ReadingOrderTraversalPolicy Requesting nextFocus on node focuses its descendant")]
    public void RequestingNextFocusOnNodeFocusesItsDescendant()
    {
        using var tester = new FrameworkDartTester();
        foreach (bool canRequestFocus in (bool[])[true, false])
        {
            var node1 = new FocusNode();
            var node2 = new FocusNode();
            tester.AddTearDown(() =>
            {
                node1.Dispose();
                node2.Dispose();
            });
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new FocusTraversalGroup(
                    policy: new ReadingOrderTraversalPolicy(),
                    child: new FocusScope(child: new Focus(
                        focusNode: node1,
                        canRequestFocus: canRequestFocus,
                        child: new Focus(focusNode: node2, child: new Container()))))));

            bool didFindNode = node1.NextFocus();
            tester.Pump();
            Assert.True(didFindNode);
            if (canRequestFocus)
            {
                Assert.True(node1.HasPrimaryFocus);
                Assert.False(node2.HasPrimaryFocus);
            }
            else
            {
                Assert.False(node1.HasPrimaryFocus);
                Assert.True(node2.HasPrimaryFocus);
            }
        }
    }

    [Fact(DisplayName = "ReadingOrderTraversalPolicy Move reading focus to previous node.")]
    public void MoveReadingFocusToPreviousNode()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        var key6 = new LabeledGlobalKey<State>("6");
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new ReadingOrderTraversalPolicy(),
            child: new FocusScope(
                key: key1,
                child: new Column(
                    children:
                    [
                        new FocusScope(
                            key: key2,
                            child: new Column(
                                children:
                                [
                                    new Focus(key: key3, child: new Container(key: key4)),
                                    new Focus(key: key5, child: new Container(key: key6)),
                                ])),
                    ]))));

        Element firstChild = tester.Element(Find.ByKey(key4));
        Element secondChild = tester.Element(Find.ByKey(key6));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        secondFocusNode.RequestFocus();

        tester.Pump();

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        Focus.Of(firstChild).PreviousFocus();

        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        Focus.Of(firstChild).PreviousFocus();

        tester.Pump();

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        // Tests that can still move back to original node.
        Focus.Of(firstChild).NextFocus();

        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.False(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName =
        "ReadingOrderTraversalPolicy Focus order is correct in the presence of different directionalities.")]
    public void FocusOrderIsCorrectInThePresenceOfDifferentDirectionalities()
    {
        using var tester = new FrameworkDartTester();
        const int nodeCount = 10;
        var scopeNode = new FocusScopeNode();
        tester.AddTearDown(() => scopeNode.Dispose());
        var nodes =
            Enumerable.Range(0, nodeCount).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        Widget BuildTest(TextDirection topDirection)
        {
            return new Directionality(
                textDirection: topDirection,
                child: new FocusTraversalGroup(
                    policy: new ReadingOrderTraversalPolicy(),
                    child: new FocusScope(
                        focusScopeNode: scopeNode,
                        child: new Column(
                            children:
                            [
                                new Directionality(
                                    textDirection: TextDirection.Ltr,
                                    child: new Row(
                                        children:
                                        [
                                            new Focus(
                                                focusNode: nodes[0],
                                                child: new SizedBox(width: 10.0, height: 10.0)),
                                            new Focus(
                                                focusNode: nodes[1],
                                                child: new SizedBox(width: 10.0, height: 10.0)),
                                            new Focus(
                                                focusNode: nodes[2],
                                                child: new SizedBox(width: 10.0, height: 10.0)),
                                        ])),
                                new Directionality(
                                    textDirection: TextDirection.Ltr,
                                    child: new Row(
                                        children:
                                        [
                                            new Directionality(
                                                textDirection: TextDirection.Rtl,
                                                child: new Focus(
                                                    focusNode: nodes[3],
                                                    child: new SizedBox(width: 10.0, height: 10.0))),
                                            new Directionality(
                                                textDirection: TextDirection.Rtl,
                                                child: new Focus(
                                                    focusNode: nodes[4],
                                                    child: new SizedBox(width: 10.0, height: 10.0))),
                                            new Directionality(
                                                textDirection: TextDirection.Ltr,
                                                child: new Focus(
                                                    focusNode: nodes[5],
                                                    child: new SizedBox(width: 10.0, height: 10.0))),
                                        ])),
                                new Row(
                                    children:
                                    [
                                        new Directionality(
                                            textDirection: TextDirection.Ltr,
                                            child: new Focus(
                                                focusNode: nodes[6],
                                                child: new SizedBox(width: 10.0, height: 10.0))),
                                        new Directionality(
                                            textDirection: TextDirection.Rtl,
                                            child: new Focus(
                                                focusNode: nodes[7],
                                                child: new SizedBox(width: 10.0, height: 10.0))),
                                        new Directionality(
                                            textDirection: TextDirection.Rtl,
                                            child: new Focus(
                                                focusNode: nodes[8],
                                                child: new SizedBox(width: 10.0, height: 10.0))),
                                        new Directionality(
                                            textDirection: TextDirection.Ltr,
                                            child: new Focus(
                                                focusNode: nodes[9],
                                                child: new SizedBox(width: 10.0, height: 10.0))),
                                    ]),
                            ]))));
        }

        tester.PumpWidget(BuildTest(TextDirection.Rtl));

        // The last four *are* correct: the Row is sensitive to the directionality
        // too, so it swaps the positions of 7 and 8.
        List<int> order = [];
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            order.Add(nodes.IndexOf(FocusManager.Instance.PrimaryFocus!));
        }
        Assert.Equal((int[])[0, 1, 2, 4, 3, 5, 6, 7, 8, 9], order);

        tester.PumpWidget(BuildTest(TextDirection.Ltr));

        order.Clear();
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            order.Add(nodes.IndexOf(FocusManager.Instance.PrimaryFocus!));
        }
        Assert.Equal((int[])[0, 1, 2, 4, 3, 5, 6, 8, 7, 9], order);
    }

    [Fact(DisplayName =
        "ReadingOrderTraversalPolicy Focus order is reading order regardless of widget order, even when overlapping.")]
    public void FocusOrderIsReadingOrderRegardlessOfWidgetOrderEvenWhenOverlapping()
    {
        using var tester = new FrameworkDartTester();
        const int nodeCount = 10;
        var nodes =
            Enumerable.Range(0, nodeCount).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: new Stack(
                    alignment: Alignment.TopLeft,
                    children: Enumerable.Range(0, nodeCount).Select((int index) =>
                    {
                        // Boxes that all have the same upper left origin corner.
                        return new Focus(
                            focusNode: nodes[index],
                            child: new SizedBox(width: 10.0 * (index + 1), height: 10.0 * (index + 1)));
                    }).ToList()))));

        List<int> order = [];
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            order.Add(nodes.IndexOf(FocusManager.Instance.PrimaryFocus!));
        }
        Assert.Equal((int[])[9, 8, 7, 6, 5, 4, 3, 2, 1, 0], order);

        // Concentric boxes.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: new Stack(
                    alignment: Alignment.Center,
                    children: Enumerable.Range(0, nodeCount).Select((int index) => new Focus(
                        focusNode: nodes[index],
                        child: new SizedBox(width: 10.0 * (index + 1), height: 10.0 * (index + 1)))).ToList()))));

        order.Clear();
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            order.Add(nodes.IndexOf(FocusManager.Instance.PrimaryFocus!));
        }
        Assert.Equal((int[])[9, 8, 7, 6, 5, 4, 3, 2, 1, 0], order);

        // Stacked (vertically) and centered (horizontally, on each other)
        // widgets, not overlapping.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: new Stack(
                    alignment: Alignment.Center,
                    children: Enumerable.Range(0, nodeCount).Select((int index) => new Positioned(
                        top: 5.0 * index * (index + 1),
                        left: 5.0 * (9 - index),
                        child: new Focus(
                            focusNode: nodes[index],
                            child: new Container(
                                decoration: new BoxDecoration(Border: Border.All()),
                                width: 10.0 * (index + 1),
                                height: 10.0 * (index + 1))))).ToList()))));

        order.Clear();
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            order.Add(nodes.IndexOf(FocusManager.Instance.PrimaryFocus!));
        }
        Assert.Equal((int[])[1, 2, 3, 4, 5, 6, 7, 8, 9, 0], order);
    }

    [Fact(DisplayName =
        "ReadingOrderTraversalPolicy Custom requestFocusCallback gets called on the next/previous focus.")]
    public void ReadingOrderTraversalPolicyCustomRequestFocusCallbackGetsCalledOnTheNextPrevious()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var testNode1 = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => testNode1.Dispose());
        bool calledCallback = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(
                    requestFocusCallback: (node, alignment, alignmentPolicy, curve, duration) => calledCallback = true),
                child: new FocusScope(
                    debugLabel: "key1",
                    child: new Focus(key: key1, focusNode: testNode1, child: new Container())))));

        Element element = tester.Element(Find.ByKey(key1));
        FocusNode scope = FocusScope.Of(element);
        scope.NextFocus();

        tester.Pump();

        Assert.True(calledCallback);

        calledCallback = false;

        scope.PreviousFocus();
        tester.Pump();

        Assert.True(calledCallback);
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Find the initial focus if there is none yet.")]
    public void OrderedTraversalPolicyFindTheInitialFocusIfThereIsNoneYet()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        tester.PumpWidget(new FocusTraversalGroup(
            policy: new OrderedTraversalPolicy(secondary: new ReadingOrderTraversalPolicy()),
            child: new FocusScope(child: new Column(
                children:
                [
                    new FocusTraversalOrder(
                        order: new NumericFocusOrder(2.0),
                        child: new Focus(child: new SizedBox(key: key1, width: 100.0, height: 100.0))),
                    new FocusTraversalOrder(
                        order: new NumericFocusOrder(1.0),
                        child: new Focus(child: new SizedBox(key: key2, width: 100.0, height: 100.0))),
                ]))));

        Element firstChild = tester.Element(Find.ByKey(key1));
        Element secondChild = tester.Element(Find.ByKey(key2));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode secondFocusNode = Focus.Of(secondChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        secondFocusNode.NextFocus();

        tester.Pump();

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Fall back to the secondary sort if no FocusTraversalOrder exists.")]
    public void FallBackToTheSecondarySortIfNoFocusTraversalOrderExists()
    {
        using var tester = new FrameworkDartTester();
        const int nodeCount = 10;
        var nodes =
            Enumerable.Range(0, nodeCount).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new FocusTraversalGroup(
                policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
                child: new FocusScope(child: new Row(
                    children: Enumerable.Range(0, nodeCount).Select((int index) => new Focus(
                        focusNode: nodes[index],
                        child: new SizedBox(width: 10.0, height: 10.0))).ToList())))));

        // Because it should be using widget order, this shouldn't be affected by
        // the directionality.
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            Assert.True(nodes[i].HasPrimaryFocus, $"node {i} doesn't have focus, but should");
        }

        // Now check backwards.
        for (int i = nodeCount - 1; i > 0; --i)
        {
            nodes[0].PreviousFocus();
            tester.Pump();
            Assert.True(nodes[i - 1].HasPrimaryFocus, $"node {i - 1} doesn't have focus, but should");
        }
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Move focus to next/previous node using numerical order.")]
    public void MoveFocusToNextPreviousNodeUsingNumericalOrder()
    {
        using var tester = new FrameworkDartTester();
        const int nodeCount = 10;
        var nodes =
            Enumerable.Range(0, nodeCount).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
                child: new FocusScope(child: new Row(
                    children: Enumerable.Range(0, nodeCount).Select((int index) => new FocusTraversalOrder(
                        order: new NumericFocusOrder(nodeCount - (double)index),
                        child: new Focus(focusNode: nodes[index],
                            child: new SizedBox(width: 10.0, height: 10.0)))).ToList())))));

        // The orders are assigned to be backwards from normal, so should go backwards.
        for (int i = nodeCount - 1; i >= 0; --i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            Assert.True(nodes[i].HasPrimaryFocus, $"node {i} doesn't have focus, but should");
        }

        // Now check backwards.
        for (int i = 1; i < nodeCount; ++i)
        {
            nodes[0].PreviousFocus();
            tester.Pump();
            Assert.True(nodes[i].HasPrimaryFocus, $"node {i} doesn't have focus, but should");
        }
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Move focus to next/previous node using lexical order.")]
    public void MoveFocusToNextPreviousNodeUsingLexicalOrder()
    {
        using var tester = new FrameworkDartTester();
        const int nodeCount = 10;

        /// Generate ['J' ... 'A'];
        var keys = Enumerable.Range(0, nodeCount).Select((int index) =>
            ((char)('A' + nodeCount - index - 1)).ToString()).ToList();
        var nodes = Enumerable.Range(0, nodeCount).Select((int index) => new FocusNode(
            debugLabel: $"Node {keys[index]}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
                child: new FocusScope(child: new Row(
                    children: Enumerable.Range(0, nodeCount).Select((int index) => new FocusTraversalOrder(
                        order: new LexicalFocusOrder(keys[index]),
                        child: new Focus(focusNode: nodes[index],
                            child: new SizedBox(width: 10.0, height: 10.0)))).ToList())))));

        // The orders are assigned to be backwards from normal, so should go backwards.
        for (int i = nodeCount - 1; i >= 0; --i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            Assert.True(nodes[i].HasPrimaryFocus, $"node {i} doesn't have focus, but should");
        }

        // Now check backwards.
        for (int i = 1; i < nodeCount; ++i)
        {
            nodes[0].PreviousFocus();
            tester.Pump();
            Assert.True(nodes[i].HasPrimaryFocus, $"node {i} doesn't have focus, but should");
        }
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Focus order is correct in the presence of FocusTraversalPolicyGroups.")]
    public void FocusOrderIsCorrectInThePresenceOfFocusTraversalPolicyGroups()
    {
        using var tester = new FrameworkDartTester();
        const int nodeCount = 10;
        var scopeNode = new FocusScopeNode();
        tester.AddTearDown(() => scopeNode.Dispose());
        var nodes =
            Enumerable.Range(0, nodeCount).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    focusScopeNode: scopeNode,
                    child: new FocusTraversalGroup(
                        policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
                        child: new Row(
                            children:
                            [
                                new FocusTraversalOrder(
                                    order: new NumericFocusOrder(0.0),
                                    child: new FocusTraversalGroup(
                                        policy: new WidgetOrderTraversalPolicy(),
                                        child: new Row(
                                            children:
                                            [
                                                new FocusTraversalOrder(
                                                    order: new NumericFocusOrder(9.0),
                                                    child: new Focus(
                                                        focusNode: nodes[9],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new NumericFocusOrder(8.0),
                                                    child: new Focus(
                                                        focusNode: nodes[8],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new NumericFocusOrder(7.0),
                                                    child: new Focus(
                                                        focusNode: nodes[7],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                            ]))),
                                new FocusTraversalOrder(
                                    order: new NumericFocusOrder(1.0),
                                    child: new FocusTraversalGroup(
                                        policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
                                        child: new Row(
                                            children:
                                            [
                                                new FocusTraversalOrder(
                                                    order: new NumericFocusOrder(4.0),
                                                    child: new Focus(
                                                        focusNode: nodes[4],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new NumericFocusOrder(5.0),
                                                    child: new Focus(
                                                        focusNode: nodes[5],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new NumericFocusOrder(6.0),
                                                    child: new Focus(
                                                        focusNode: nodes[6],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                            ]))),
                                new FocusTraversalOrder(
                                    order: new NumericFocusOrder(2.0),
                                    child: new FocusTraversalGroup(
                                        policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
                                        child: new Row(
                                            children:
                                            [
                                                new FocusTraversalOrder(
                                                    order: new LexicalFocusOrder("D"),
                                                    child: new Focus(
                                                        focusNode: nodes[3],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new LexicalFocusOrder("C"),
                                                    child: new Focus(
                                                        focusNode: nodes[2],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new LexicalFocusOrder("B"),
                                                    child: new Focus(
                                                        focusNode: nodes[1],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                                new FocusTraversalOrder(
                                                    order: new LexicalFocusOrder("A"),
                                                    child: new Focus(
                                                        focusNode: nodes[0],
                                                        child: new SizedBox(width: 10.0, height: 10.0))),
                                            ]))),
                            ]))))));

        List<int> expectedOrder = [9, 8, 7, 4, 5, 6, 0, 1, 2, 3];
        List<int> order = [];
        for (int i = 0; i < nodeCount; ++i)
        {
            nodes[0].NextFocus();
            tester.Pump();
            order.Add(nodes.IndexOf(FocusManager.Instance.PrimaryFocus!));
        }
        Assert.Equal(expectedOrder, order);
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Find the initial focus when a route is pushed or popped.")]
    public void OrderedTraversalPolicyFindTheInitialFocusWhenARouteIsPushedOrPopped()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var testNode1 = new FocusNode(debugLabel: "First Focus Node");
        tester.AddTearDown(() => testNode1.Dispose());
        var testNode2 = new FocusNode(debugLabel: "Second Focus Node");
        tester.AddTearDown(() => testNode2.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new FocusTraversalGroup(
            policy: new OrderedTraversalPolicy(secondary: new WidgetOrderTraversalPolicy()),
            child: new Center(child: new Builder(builder: context => new FocusTraversalOrder(
                order: new NumericFocusOrder(0.0),
                child: new TestButton(
                    key: key1,
                    focusNode: testNode1,
                    autofocus: true,
                    onPressed: () => Navigator.Of(context)
                        .Push(new PageRouteBuilder(pageBuilder: (context, animation,
                            secondaryAnimation) => new Center(child: new FocusTraversalOrder(
                        order: new NumericFocusOrder(0.0),
                        child: new TestButton(
                            key: key2,
                            focusNode: testNode2,
                            autofocus: true,
                            onPressed: () => Navigator.Of(context).Pop(),
                            child: new Text("Go Back")))))),
                    child: new Text("Go Forward"))))))));

        Element firstChild = tester.Element(Find.Text("Go Forward"));
        FocusNode firstFocusNode = Focus.Of(firstChild);
        FocusNode scope = Focus.Of(firstChild).EnclosingScope!;
        tester.Pump();

        Assert.True(firstFocusNode.HasFocus);
        Assert.True(scope.HasFocus);

        tester.Tap(Find.Text("Go Forward"));
        tester.PumpAndSettle();

        Element secondChild = tester.Element(Find.Text("Go Back"));
        FocusNode secondFocusNode = Focus.Of(secondChild);

        Assert.False(firstFocusNode.HasFocus);
        Assert.True(secondFocusNode.HasFocus);

        tester.Tap(Find.Text("Go Back"));
        tester.PumpAndSettle();

        Assert.True(firstFocusNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "OrderedTraversalPolicy Custom requestFocusCallback gets called on the next/previous focus.")]
    public void OrderedTraversalPolicyCustomRequestFocusCallbackGetsCalledOnTheNextPreviousFocus()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var testNode1 = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => testNode1.Dispose());
        bool calledCallback = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new OrderedTraversalPolicy(
                    requestFocusCallback: (node, alignment, alignmentPolicy, curve, duration) => calledCallback = true),
                child: new FocusScope(
                    debugLabel: "key1",
                    child: new Focus(key: key1, focusNode: testNode1, child: new Container())))));

        Element element = tester.Element(Find.ByKey(key1));
        FocusNode scope = FocusScope.Of(element);
        scope.NextFocus();

        tester.Pump();

        Assert.True(calledCallback);

        calledCallback = false;

        scope.PreviousFocus();
        tester.Pump();

        Assert.True(calledCallback);
    }

    [Fact(DisplayName = "DirectionalFocusTraversalPolicyMixin Move focus in all directions.")]
    public void MoveFocusInAllDirections()
    {
        using var tester = new FrameworkDartTester();
        var upperLeftKey = new LabeledGlobalKey<State>("upperLeftKey");
        var upperRightKey = new LabeledGlobalKey<State>("upperRightKey");
        var lowerLeftKey = new LabeledGlobalKey<State>("lowerLeftKey");
        var lowerRightKey = new LabeledGlobalKey<State>("lowerRightKey");
        bool? focusUpperLeft = null;
        bool? focusUpperRight = null;
        bool? focusLowerLeft = null;
        bool? focusLowerRight = null;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "Scope",
                    child: new Column(
                        children:
                        [
                            new Row(
                                children:
                                [
                                    new Focus(
                                        debugLabel: "upperLeft",
                                        onFocusChange: focus => focusUpperLeft = focus,
                                        child: new SizedBox(width: 100.0, height: 100.0, key: upperLeftKey)),
                                    new Focus(
                                        debugLabel: "upperRight",
                                        onFocusChange: focus => focusUpperRight = focus,
                                        child: new SizedBox(width: 100.0, height: 100.0, key: upperRightKey)),
                                ]),
                            new Row(
                                children:
                                [
                                    new Focus(
                                        debugLabel: "lowerLeft",
                                        onFocusChange: focus => focusLowerLeft = focus,
                                        child: new SizedBox(width: 100.0, height: 100.0, key: lowerLeftKey)),
                                    new Focus(
                                        debugLabel: "lowerRight",
                                        onFocusChange: focus => focusLowerRight = focus,
                                        child: new SizedBox(width: 100.0, height: 100.0, key: lowerRightKey)),
                                ]),
                        ])))));

        void Clear()
        {
            focusUpperLeft = null;
            focusUpperRight = null;
            focusLowerLeft = null;
            focusLowerRight = null;
        }

        FocusNode upperLeftNode = Focus.Of(tester.Element(Find.ByKey(upperLeftKey)));
        FocusNode upperRightNode = Focus.Of(tester.Element(Find.ByKey(upperRightKey)));
        FocusNode lowerLeftNode = Focus.Of(tester.Element(Find.ByKey(lowerLeftKey)));
        FocusNode lowerRightNode = Focus.Of(tester.Element(Find.ByKey(lowerRightKey)));
        FocusNode scope = upperLeftNode.EnclosingScope!;
        upperLeftNode.RequestFocus();

        tester.Pump();

        Assert.True(focusUpperLeft);
        Assert.Null(focusUpperRight);
        Assert.Null(focusLowerLeft);
        Assert.Null(focusLowerRight);
        Assert.True(upperLeftNode.HasFocus);
        Assert.False(upperRightNode.HasFocus);
        Assert.False(lowerLeftNode.HasFocus);
        Assert.False(lowerRightNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Right));

        tester.Pump();

        Assert.False(focusUpperLeft);
        Assert.True(focusUpperRight);
        Assert.Null(focusLowerLeft);
        Assert.Null(focusLowerRight);
        Assert.False(upperLeftNode.HasFocus);
        Assert.True(upperRightNode.HasFocus);
        Assert.False(lowerLeftNode.HasFocus);
        Assert.False(lowerRightNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));

        tester.Pump();

        Assert.Null(focusUpperLeft);
        Assert.False(focusUpperRight);
        Assert.Null(focusLowerLeft);
        Assert.True(focusLowerRight);
        Assert.False(upperLeftNode.HasFocus);
        Assert.False(upperRightNode.HasFocus);
        Assert.False(lowerLeftNode.HasFocus);
        Assert.True(lowerRightNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Left));

        tester.Pump();

        Assert.Null(focusUpperLeft);
        Assert.Null(focusUpperRight);
        Assert.True(focusLowerLeft);
        Assert.False(focusLowerRight);
        Assert.False(upperLeftNode.HasFocus);
        Assert.False(upperRightNode.HasFocus);
        Assert.True(lowerLeftNode.HasFocus);
        Assert.False(lowerRightNode.HasFocus);
        Assert.True(scope.HasFocus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));

        tester.Pump();

        Assert.True(focusUpperLeft);
        Assert.Null(focusUpperRight);
        Assert.False(focusLowerLeft);
        Assert.Null(focusLowerRight);
        Assert.True(upperLeftNode.HasFocus);
        Assert.False(upperRightNode.HasFocus);
        Assert.False(lowerLeftNode.HasFocus);
        Assert.False(lowerRightNode.HasFocus);
        Assert.True(scope.HasFocus);
    }

    [Fact(DisplayName = "DirectionalFocusTraversalPolicyMixin Directional focus avoids hysteresis.")]
    public void DirectionalFocusAvoidsHysteresis()
    {
        using var tester = new FrameworkDartTester();
        var focus = Enumerable.Range(0, 6).Select<int, bool?>((int _) => null).ToList();
        var nodes = Enumerable.Range(0, 6).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        Focus MakeFocus(int index)
        {
            return new Focus(
                debugLabel: $"[{index}]",
                focusNode: nodes[index],
                onFocusChange: isFocused => focus[index] = isFocused,
                child: new SizedBox(width: 100.0, height: 100.0));
        }

        /// Layout is:
        ///          [0]
        ///       [1]   [2]
        ///    [3]   [4]   [5]
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "Scope",
                    child: new Column(
                        children:
                        [
                            new Row(mainAxisAlignment: MainAxisAlignment.Center, children: [MakeFocus(0)]),
                            new Row(
                                mainAxisAlignment: MainAxisAlignment.Center,
                                children: [MakeFocus(1), MakeFocus(2)]),
                            new Row(
                                mainAxisAlignment: MainAxisAlignment.Center,
                                children: [MakeFocus(3), MakeFocus(4), MakeFocus(5)]),
                        ])))));

        void Clear()
        {
            focus = Enumerable.Range(0, focus.Count).Select<int, bool?>((int _) => null).ToList();
        }

        FocusNode scope = nodes[0].EnclosingScope!;
        nodes[4].RequestFocus();

        // Test to make sure that the same path is followed backwards and forwards.
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, true, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();

        Assert.Equal((bool?[])[null, null, true, null, false, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();

        Assert.Equal((bool?[])[true, null, false, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();

        Assert.Equal((bool?[])[false, null, true, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, false, null, true, null], focus);
        Clear();

        // Make sure that moving in a different axis clears the history.
        Assert.True(scope.FocusInDirection(TraversalDirection.Left));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, true, false, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();

        Assert.Equal((bool?[])[null, true, null, false, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();

        Assert.Equal((bool?[])[true, false, null, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();

        Assert.Equal((bool?[])[false, true, null, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, false, null, true, null, null], focus);
        Clear();
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Directional prefers the closest node even on irregular grids")]
    public void DirectionalPrefersTheClosestNodeEvenOnIrregularGrids()
    {
        using var tester = new FrameworkDartTester();
        const int cols = 3;
        const int rows = 3;
        var focus = Enumerable.Range(0, rows * cols).Select<int, bool?>((int _) => null).ToList();
        var nodes =
            Enumerable.Range(0, rows * cols).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        Widget MakeFocus(int row, int col)
        {
            int index = row * rows + col;
            return new Focus(
                focusNode: nodes[index],
                onFocusChange: isFocused => focus[index] = isFocused,
                child: new Container(
                    width: index == 3 ? 150.0 : 100.0,
                    height: index == 1 ? 150.0 : 100.0,
                    color: DartTestUtils.GetTestColor(index),
                    child: new Text($"[{row}, {col}]")));
        }

        /// Layout is:
        ///           [0, 1]
        ///    [0, 0] [    ] [0, 2]
        ///    [  1,  0 ] [1, 1] [1, 2]
        ///    [2, 0] [2, 1] [2, 2]
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "Scope",
                    child: new Column(
                        children:
                        [
                            new Row(
                                mainAxisAlignment: MainAxisAlignment.Center,
                                crossAxisAlignment: CrossAxisAlignment.End,
                                children: [MakeFocus(0, 0), MakeFocus(0, 1), MakeFocus(0, 2)]),
                            new Row(
                                mainAxisAlignment: MainAxisAlignment.Center,
                                children: [MakeFocus(1, 0), MakeFocus(1, 1), MakeFocus(1, 2)]),
                            new Row(
                                mainAxisAlignment: MainAxisAlignment.Center,
                                children: [MakeFocus(2, 0), MakeFocus(2, 1), MakeFocus(2, 2)]),
                        ])))));

        void Clear()
        {
            focus = Enumerable.Range(0, focus.Count).Select<int, bool?>((int _) => null).ToList();
        }

        FocusNode scope = nodes[0].EnclosingScope!;

        // Go down the center column and make sure that the focus stays in that
        // column, even though the second row is irregular.
        nodes[1].RequestFocus();
        tester.Pump();
        Assert.Equal((bool?[])[null, true, null, null, null, null, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, false, null, null, true, null, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, false, null, null, true, null], focus);
        Clear();

        Assert.False(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, null, null, null, null], focus);
        Clear();

        // Go back up the right column and make sure that the focus stays in that
        // column, even though the second row is irregular.
        Assert.True(scope.FocusInDirection(TraversalDirection.Right));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, null, null, false, true], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, true, null, null, false], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, true, null, null, false, null, null, null], focus);
        Clear();

        Assert.False(scope.FocusInDirection(TraversalDirection.Up));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, null, null, null, null], focus);
        Clear();

        // Go left on the top row and make sure that the focus stays in that
        // row, even though the second column is irregular.
        Assert.True(scope.FocusInDirection(TraversalDirection.Left));
        tester.Pump();
        Assert.Equal((bool?[])[null, true, false, null, null, null, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Left));
        tester.Pump();
        Assert.Equal((bool?[])[true, false, null, null, null, null, null, null, null], focus);
        Clear();

        Assert.False(scope.FocusInDirection(TraversalDirection.Left));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, null, null, null, null], focus);
        Clear();
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Closest vertical is picked when only out of band items are considered")]
    public void ClosestVerticalIsPickedWhenOnlyOutOfBandItemsAreConsidered()
    {
        using var tester = new FrameworkDartTester();
        const int rows = 4;
        var focus = Enumerable.Range(0, rows).Select<int, bool?>((int _) => null).ToList();
        var nodes =
            Enumerable.Range(0, rows).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        Widget MakeFocus(int row)
        {
            return new Padding(
                insets: EdgeInsetsDirectional.Only(end: row != 0 ? 110.0 : 0.0),
                child: new Focus(
                    focusNode: nodes[row],
                    onFocusChange: isFocused => focus[row] = isFocused,
                    child: new Container(
                        width: row == 1 ? 150.0 : 100.0,
                        height: 100.0,
                        color: DartTestUtils.GetTestColor(row),
                        child: new Text($"[{row}]"))));
        }

        /// Layout is:
        ///           [0]
        ///    [  1]
        ///     [ 2]
        ///     [ 3]
        ///
        /// The important feature is that nothing is in the vertical band defined
        /// by widget [0]. We want it to traverse to 1, 2, 3 in order, even though
        /// the center of [2] is horizontally closer to the vertical axis of [0]'s
        /// center than [1]'s.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "Scope",
                    child: new Column(
                        crossAxisAlignment: CrossAxisAlignment.End,
                        children: [MakeFocus(0), MakeFocus(1), MakeFocus(2), MakeFocus(3)])))));

        void Clear()
        {
            focus = Enumerable.Range(0, focus.Count).Select<int, bool?>((int _) => null).ToList();
        }

        FocusNode scope = nodes[0].EnclosingScope!;

        // Go down the column and make sure that the focus goes to the next
        // closest one.
        nodes[0].RequestFocus();
        tester.Pump();
        Assert.Equal((bool?[])[true, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[false, true, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, false, true, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, false, true], focus);
        Clear();

        Assert.False(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null], focus);
        Clear();
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Closest horizontal is picked when only out of band items are considered")]
    public void ClosestHorizontalIsPickedWhenOnlyOutOfBandItemsAreConsidered()
    {
        using var tester = new FrameworkDartTester();
        const int cols = 4;
        var focus = Enumerable.Range(0, cols).Select<int, bool?>((int _) => null).ToList();
        var nodes =
            Enumerable.Range(0, cols).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });

        Widget MakeFocus(int col)
        {
            return new Padding(
                insets: EdgeInsetsDirectional.Only(top: col != 0 ? 110.0 : 0.0),
                child: new Focus(
                    focusNode: nodes[col],
                    onFocusChange: isFocused => focus[col] = isFocused,
                    child: new Container(
                        width: 100.0,
                        height: col == 1 ? 150.0 : 100.0,
                        color: DartTestUtils.GetTestColor(col),
                        child: new Text($"[{col}]"))));
        }

        /// Layout is:
        ///    [0]
        ///        [ ][2][3]
        ///        [1]
        /// ([ ] is part of [1], [1] is just taller than [2] and [3]).
        ///
        /// The important feature is that nothing is in the horizontal band
        /// defined by widget [0]. We want it to traverse to 1, 2, 3 in order,
        /// even though the center of [2] is vertically closer to the horizontal
        /// axis of [0]'s center than [1]'s.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "Scope",
                    child: new Row(
                        crossAxisAlignment: CrossAxisAlignment.Start,
                        children: [MakeFocus(0), MakeFocus(1), MakeFocus(2), MakeFocus(3)])))));

        void Clear()
        {
            focus = Enumerable.Range(0, focus.Count).Select<int, bool?>((int _) => null).ToList();
        }

        FocusNode scope = nodes[0].EnclosingScope!;

        // Go down the row and make sure that the focus goes to the next
        // closest one.
        nodes[0].RequestFocus();
        tester.Pump();
        Assert.Equal((bool?[])[true, null, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Right));
        tester.Pump();
        Assert.Equal((bool?[])[false, true, null, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Right));
        tester.Pump();
        Assert.Equal((bool?[])[null, false, true, null], focus);
        Clear();

        Assert.True(scope.FocusInDirection(TraversalDirection.Right));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, false, true], focus);
        Clear();

        Assert.False(scope.FocusInDirection(TraversalDirection.Right));
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null], focus);
        Clear();
    }

    [Fact(DisplayName = "DirectionalFocusTraversalPolicyMixin Can find first focus in all directions.")]
    public void CanFindFirstFocusInAllDirections()
    {
        using var tester = new FrameworkDartTester();
        var upperLeftKey = new LabeledGlobalKey<State>("upperLeftKey");
        var upperRightKey = new LabeledGlobalKey<State>("upperRightKey");
        var lowerLeftKey = new LabeledGlobalKey<State>("lowerLeftKey");

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusTraversalGroup(
                policy: new WidgetOrderTraversalPolicy(),
                child: new FocusScope(
                    debugLabel: "scope",
                    child: new Column(
                        children:
                        [
                            new Row(
                                children:
                                [
                                    new Focus(
                                        debugLabel: "upperLeft",
                                        child: new SizedBox(width: 100.0, height: 100.0, key: upperLeftKey)),
                                    new Focus(
                                        debugLabel: "upperRight",
                                        child: new SizedBox(width: 100.0, height: 100.0, key: upperRightKey)),
                                ]),
                            new Row(
                                children:
                                [
                                    new Focus(
                                        debugLabel: "lowerLeft",
                                        child: new SizedBox(width: 100.0, height: 100.0, key: lowerLeftKey)),
                                    new Focus(
                                        debugLabel: "lowerRight",
                                        child: new SizedBox(width: 100.0, height: 100.0)),
                                ]),
                        ])))));

        FocusNode upperLeftNode = Focus.Of(tester.Element(Find.ByKey(upperLeftKey)));
        FocusNode upperRightNode = Focus.Of(tester.Element(Find.ByKey(upperRightKey)));
        FocusNode lowerLeftNode = Focus.Of(tester.Element(Find.ByKey(lowerLeftKey)));
        FocusNode scope = upperLeftNode.EnclosingScope!;

        tester.Pump();

        FocusTraversalPolicy policy = FocusTraversalGroup.Of(upperLeftKey.CurrentContext!);

        Assert.Equal(lowerLeftNode, policy.FindFirstFocusInDirection(scope, TraversalDirection.Up));
        Assert.Equal(upperLeftNode, policy.FindFirstFocusInDirection(scope, TraversalDirection.Down));
        Assert.Equal(upperRightNode, policy.FindFirstFocusInDirection(scope, TraversalDirection.Left));
        Assert.Equal(upperLeftNode, policy.FindFirstFocusInDirection(scope, TraversalDirection.Right));
    }

    [Fact(DisplayName = "DirectionalFocusTraversalPolicyMixin Can find focus when policy data dirty")]
    public void CanFindFocusWhenPolicyDataDirty()
    {
        using var tester = new FrameworkDartTester();
        var focusTop = new FocusNode(debugLabel: "top");
        tester.AddTearDown(() => focusTop.Dispose());
        var focusCenter = new FocusNode(debugLabel: "center");
        tester.AddTearDown(() => focusCenter.Dispose());
        var focusBottom = new FocusNode(debugLabel: "bottom");
        tester.AddTearDown(() => focusBottom.Dispose());

        FocusTraversalPolicy policy = new ReadingOrderTraversalPolicy();
        tester.PumpWidget(new FocusTraversalGroup(
            policy: policy,
            child: new FocusScope(
                debugLabel: "Scope",
                child: new Column(
                    children:
                    [
                        new Focus(focusNode: focusTop, child: new SizedBox(width: 100.0, height: 100.0)),
                        new Focus(focusNode: focusCenter, child: new SizedBox(width: 100.0, height: 100.0)),
                        new Focus(focusNode: focusBottom, child: new SizedBox(width: 100.0, height: 100.0)),
                    ]))));

        focusTop.RequestFocus();
        FocusNode scope = focusTop.EnclosingScope!;

        scope.FocusInDirection(TraversalDirection.Down);
        scope.FocusInDirection(TraversalDirection.Down);

        tester.Pump();
        Assert.True(focusBottom.HasFocus);

        // Remove center focus node.
        tester.PumpWidget(new FocusTraversalGroup(
            policy: policy,
            child: new FocusScope(
                debugLabel: "Scope",
                child: new Column(
                    children:
                    [
                        new Focus(focusNode: focusTop, child: new SizedBox(width: 100.0, height: 100.0)),
                        new Focus(focusNode: focusBottom, child: new SizedBox(width: 100.0, height: 100.0)),
                    ]))));

        Assert.True(focusBottom.HasFocus);
        scope.FocusInDirection(TraversalDirection.Up);
        tester.Pump();

        Assert.False(focusCenter.HasFocus);
        Assert.True(focusTop.HasFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal actions are invoked when shortcuts are used.")]
    public void FocusTraversalActionsAreInvokedWhenShortcutsAreUsed()
    {
        using var tester = new FrameworkDartTester();
        var upperLeftKey = new LabeledGlobalKey<State>("upperLeftKey");
        var upperRightKey = new LabeledGlobalKey<State>("upperRightKey");
        var lowerLeftKey = new LabeledGlobalKey<State>("lowerLeftKey");
        var lowerRightKey = new LabeledGlobalKey<State>("lowerRightKey");

        tester.PumpWidget(new TestWidgetsApp(home: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusScope(
                debugLabel: "scope",
                child: new Column(
                    children:
                    [
                        new Row(
                            children:
                            [
                                new Focus(
                                    autofocus: true,
                                    debugLabel: "upperLeft",
                                    child: new SizedBox(width: 100.0, height: 100.0, key: upperLeftKey)),
                                new Focus(
                                    debugLabel: "upperRight",
                                    child: new SizedBox(width: 100.0, height: 100.0, key: upperRightKey)),
                            ]),
                        new Row(
                            children:
                            [
                                new Focus(
                                    debugLabel: "lowerLeft",
                                    child: new SizedBox(width: 100.0, height: 100.0, key: lowerLeftKey)),
                                new Focus(
                                    debugLabel: "lowerRight",
                                    child: new SizedBox(width: 100.0, height: 100.0, key: lowerRightKey)),
                            ]),
                    ])))));

        Assert.True(Focus.Of(upperLeftKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(upperRightKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(lowerLeftKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(lowerRightKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(upperLeftKey.CurrentContext!).HasPrimaryFocus);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.True(Focus.Of(lowerRightKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.True(Focus.Of(lowerLeftKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.True(Focus.Of(upperRightKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.True(Focus.Of(upperLeftKey.CurrentContext!).HasPrimaryFocus);

        // Traverse in a direction
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.True(Focus.Of(upperRightKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.True(Focus.Of(lowerRightKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.True(Focus.Of(lowerLeftKey.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.True(Focus.Of(upperLeftKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal actions works when current focus skip traversal")]
    public void FocusTraversalActionsWorksWhenCurrentFocusSkipTraversal()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("key1");
        var key2 = new LabeledGlobalKey<State>("key2");
        var key3 = new LabeledGlobalKey<State>("key3");

        tester.PumpWidget(new TestWidgetsApp(home: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusScope(
                debugLabel: "scope",
                child: new Column(
                    children:
                    [
                        new Row(
                            children:
                            [
                                new Focus(
                                    autofocus: true,
                                    skipTraversal: true,
                                    debugLabel: "1",
                                    child: new SizedBox(width: 100.0, height: 100.0, key: key1)),
                                new Focus(debugLabel: "2", child: new SizedBox(width: 100.0, height: 100.0, key: key2)),
                                new Focus(debugLabel: "3", child: new SizedBox(width: 100.0, height: 100.0, key: key3)),
                            ]),
                    ])))));

        Assert.True(Focus.Of(key1.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(key2.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(key3.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        // Skips key 1 because it skips traversal.
        Assert.True(Focus.Of(key2.CurrentContext!).HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(key3.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal inside a vertical scrollable scrolls to stay visible.")]
    public void FocusTraversalInsideAVerticalScrollableScrollsToStayVisible()
    {
        using var tester = new FrameworkDartTester();
        List<int> items = Enumerable.Range(0, 11).Select((int index) => index).ToList().ToList();
        List<FocusNode> nodes = Enumerable.Range(0, 11).Select((int index) => new FocusNode(
            debugLabel: $"Item {index + 1}")).ToList().ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });
        var topNode = new FocusNode(debugLabel: "Header");
        tester.AddTearDown(() => topNode.Dispose());
        var bottomNode = new FocusNode(debugLabel: "Footer");
        tester.AddTearDown(() => bottomNode.Dispose());
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Focus(focusNode: topNode, child: new Container(height: 100.0)),
                new Expanded(child: new ListView(
                    controller: controller,
                    children: items.Select(item => new Focus(
                        focusNode: nodes[item],
                        child: new Container(height: 100.0))).ToList())),
                new Focus(focusNode: bottomNode, child: new Container(height: 100.0)),
            ])));

        // Start at the top
        Assert.Equal(0.0, controller.Offset);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(topNode.HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);

        // Enter the list.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(nodes[0].HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);

        // Go down until we hit the bottom of the visible area.
        for (int i = 1; i <= 3; ++i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
            tester.Pump();
            Assert.Equal(0.0, controller.Offset);
        }

        // Now keep going down, and the scrollable should scroll automatically.
        for (int i = 4; i <= 10; ++i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
            tester.Pump();
            double expectedOffset = 100.0 * (i - 5) + 200.0;
            Assert.Equal(expectedOffset, controller.Offset);
        }

        // Now go one more, and see that the footer gets focused.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(bottomNode.HasPrimaryFocus);
        Assert.Equal(100.0 * (10 - 5) + 200.0, controller.Offset);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(nodes[10].HasPrimaryFocus);
        Assert.Equal(100.0 * (10 - 5) + 200.0, controller.Offset);

        // Now reverse directions and go back to the top.
        // These should not cause a scroll.
        double lowestOffset = controller.Offset;
        for (int i = 10; i >= 8; --i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
            tester.Pump();
            Assert.Equal(lowestOffset, controller.Offset);
        }

        // These should all cause a scroll.
        for (int i = 7; i >= 1; --i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
            tester.Pump();
            double expectedOffset = 100.0 * (i - 1);
            Assert.Equal(expectedOffset, controller.Offset);
        }

        // Back at the top.
        Assert.True(nodes[0].HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);

        // Now we jump to the header.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(topNode.HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal inside a horizontal scrollable scrolls to stay visible.")]
    public void FocusTraversalInsideAHorizontalScrollableScrollsToStayVisible()
    {
        using var tester = new FrameworkDartTester();
        List<int> items = Enumerable.Range(0, 11).Select((int index) => index).ToList().ToList();
        List<FocusNode> nodes = Enumerable.Range(0, 11).Select((int index) => new FocusNode(
            debugLabel: $"Item {index + 1}")).ToList().ToList();
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
        });
        var leftNode = new FocusNode(debugLabel: "Left Side");
        tester.AddTearDown(() => leftNode.Dispose());
        var rightNode = new FocusNode(debugLabel: "Right Side");
        tester.AddTearDown(() => rightNode.Dispose());
        var controller = new ScrollController();
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Row(
            children:
            [
                new Focus(focusNode: leftNode, child: new Container(width: 100.0)),
                new Expanded(child: new ListView(
                    scrollDirection: Axis.Horizontal,
                    controller: controller,
                    children: items.Select(item => new Focus(
                        focusNode: nodes[item],
                        child: new Container(width: 100.0))).ToList())),
                new Focus(focusNode: rightNode, child: new Container(width: 100.0)),
            ])));

        // Start at the right
        Assert.Equal(0.0, controller.Offset);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.True(leftNode.HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);

        // Enter the list.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.True(nodes[0].HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);

        // Go right until we hit the right of the visible area.
        for (int i = 1; i <= 5; ++i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.Pump();
            Assert.Equal(0.0, controller.Offset);
        }

        // Now keep going right, and the scrollable should scroll automatically.
        for (int i = 6; i <= 10; ++i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.Pump();
            double expectedOffset = 100.0 * (i - 5);
            Assert.Equal(expectedOffset, controller.Offset);
        }

        // Now go one more, and see that the right edge gets focused.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.True(rightNode.HasPrimaryFocus);
        Assert.Equal(100.0 * 5.0, controller.Offset);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.True(nodes[10].HasPrimaryFocus);
        Assert.Equal(100.0 * 5.0, controller.Offset);

        // Now reverse directions and go back to the left.
        // These should not cause a scroll.
        double lowestOffset = controller.Offset;
        for (int i = 10; i >= 7; --i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.Pump();
            Assert.Equal(lowestOffset, controller.Offset);
        }

        // These should all cause a scroll.
        for (int i = 6; i >= 1; --i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.Pump();
            double expectedOffset = 100.0 * (i - 1);
            Assert.Equal(expectedOffset, controller.Offset);
        }

        // Back at the left side of the scrollable.
        Assert.True(nodes[0].HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);

        // Now we jump to the left edge of the app.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.True(leftNode.HasPrimaryFocus);
        Assert.Equal(0.0, controller.Offset);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal with horizontal scrollables inside a vertical "
        + "scrollable handles vertical navigation correctly")]
    public void FocusTraversalWithHorizontalScrollablesInsideAVerticalScrollableHandlesVerticalN()
    {
        using var tester = new FrameworkDartTester();
        // Tester view size is 800x600.
        const double cellHeight = 100.0;

        const int rowCount = 10;
        const int buttonsPerRow = 5;

        // Create focus nodes for all elements.
        var stickyButtonNode = new FocusNode(debugLabel: "Sticky Button");
        tester.AddTearDown(() => stickyButtonNode.Dispose());

        var gridNodes = Enumerable.Range(0, rowCount).Select(
            (int row) => Enumerable.Range(0, buttonsPerRow).Select((int col) => new FocusNode(
                debugLabel: $"Button {row}-{col}")).ToList()).ToList();
        tester.AddTearDown(() =>
        {
            foreach (FocusNode node in gridNodes.SelectMany(x => x))
            {
                node.Dispose();
            }
        });

        var verticalController = new ScrollController();
        tester.AddTearDown(() => verticalController.Dispose());

        var horizontalControllers = Enumerable.Range(0, rowCount).Select((int index) => new ScrollController(
            debugLabel: $"Horizontal Controller {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var controller in horizontalControllers)
            {
                controller.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new Focus(
                    focusNode: stickyButtonNode,
                    child: new Container(height: cellHeight, color: new Color(0xFF0000FF))),
                new Expanded(child: ListView.Separated(
                    controller: verticalController,
                    itemCount: rowCount,
                    separatorBuilder: (_, _) => new SizedBox(height: 32.0),
                    itemBuilder: (context, rowIndex) => new SizedBox(
                        height: cellHeight,
                        child: ListView.Builder(
                            controller: horizontalControllers[rowIndex],
                            scrollDirection: Axis.Horizontal,
                            itemCount: buttonsPerRow,
                            itemBuilder: (context, colIndex) => new Focus(
                                focusNode: gridNodes[rowIndex][colIndex],
                                child: new Container(
                                    width: cellHeight,
                                    height: cellHeight,
                                    color: DartTestUtils.GetTestColor(rowIndex))))))),
            ])));

        // Start by focusing the sticky button.
        stickyButtonNode.RequestFocus();
        tester.Pump();
        Assert.True(stickyButtonNode.HasPrimaryFocus);

        // Navigate down to the first row - should focus one of the widgets in the first row.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();

        // Find which column in the first row got focused.
        int focusedColumn = -1;
        for (int col = 0; col < buttonsPerRow; col++)
        {
            if (gridNodes[0][col].HasPrimaryFocus)
            {
                focusedColumn = col;
                break;
            }
        }
        Assert.True(focusedColumn >= 0);
        // Ensure something in first row is focused.
        // Navigate down through the rows.
        for (int row = 1; row < rowCount; row++)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
            tester.Pump();
            Assert.True(gridNodes[row][focusedColumn].HasPrimaryFocus);
            // Verify vertical scroll happened from the 5th row onwards (500px).
            if (row >= 5)
            {
                Assert.True(verticalController.Offset > 0);
            }
        }

        // Navigate back up - should go to previous rows, not sticky button.
        for (int row = rowCount - 2; row >= 0; row--)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
            tester.Pump();
            Assert.True(gridNodes[row][focusedColumn].HasPrimaryFocus);
        }

        // Only now should we reach the sticky button.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(stickyButtonNode.HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal with vertical scrollables inside a horizontal "
        + "scrollable handles horizontal navigation correctly")]
    public void FocusTraversalWithVerticalScrollablesInsideAHorizontalScrollableHandlesHorizonta()
    {
        using var tester = new FrameworkDartTester();
        // Tester view size is 800x600.
        const double cellWidth = 100.0;

        const int columnCount = 10;
        const int buttonsPerColumn = 10;

        // Create focus nodes for all elements.
        var stickyButtonNode = new FocusNode(debugLabel: "Sticky Button");
        tester.AddTearDown(() => stickyButtonNode.Dispose());

        var gridNodes = Enumerable.Range(0, columnCount).Select(
            (int column) => Enumerable.Range(0, buttonsPerColumn).Select((int row) => new FocusNode(
                debugLabel: $"Button {column}-{row}")).ToList()).ToList();
        tester.AddTearDown(() =>
        {
            foreach (FocusNode node in gridNodes.SelectMany(x => x))
            {
                node.Dispose();
            }
        });

        var horizontalController = new ScrollController();
        tester.AddTearDown(() => horizontalController.Dispose());

        var verticalControllers = Enumerable.Range(0, columnCount).Select((int index) => new ScrollController(
            debugLabel: $"Vertical Controller {index}")).ToList();
        tester.AddTearDown(() =>
        {
            foreach (var controller in verticalControllers)
            {
                controller.Dispose();
            }
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Row(
            children:
            [
                new Focus(
                    focusNode: stickyButtonNode,
                    child: new Container(width: cellWidth, color: new Color(0xFF0000FF))),
                new Expanded(child: ListView.Separated(
                    scrollDirection: Axis.Horizontal,
                    controller: horizontalController,
                    itemCount: columnCount,
                    separatorBuilder: (_, _) => new SizedBox(width: 32.0),
                    itemBuilder: (context, columnIndex) => new SizedBox(
                        width: cellWidth,
                        child: ListView.Builder(
                            controller: verticalControllers[columnIndex],
                            itemCount: buttonsPerColumn,
                            itemBuilder: (context, rowIndex) => new Focus(
                                focusNode: gridNodes[columnIndex][rowIndex],
                                child: new Container(
                                    width: cellWidth,
                                    height: cellWidth,
                                    color: new Color(0xFFFF0000))))))),
            ])));

        // Start by focusing the sticky button.
        stickyButtonNode.RequestFocus();
        tester.Pump();
        Assert.True(stickyButtonNode.HasPrimaryFocus);

        // Navigate right to the first column - should focus one of the widgets in the first column.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();

        // Find which row in the first column got focused.
        int focusedRow = -1;
        for (int row = 0; row < buttonsPerColumn; row++)
        {
            if (gridNodes[0][row].HasPrimaryFocus)
            {
                focusedRow = row;
                break;
            }
        }
        Assert.True(focusedRow >= 0);
        // Ensure something in first column is focused.
        // Navigate right through the columns.
        for (int column = 1; column < columnCount; column++)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.Pump();
            Assert.True(gridNodes[column][focusedRow].HasPrimaryFocus);
            // Verify horizontal scroll happened from the 7th column onwards (700px).
            if (column >= 6)
            {
                Assert.True(horizontalController.Offset > 0);
            }
        }

        // Navigate back left - should go to previous columns, not sticky button.
        for (int column = columnCount - 2; column >= 0; column--)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.Pump();
            Assert.True(gridNodes[column][focusedRow].HasPrimaryFocus);
        }

        // Only now should we reach the sticky button.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.True(stickyButtonNode.HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Arrow focus traversal actions can be re-enabled for text fields.")]
    public void ArrowFocusTraversalActionsCanBeReEnabledForTextFields()
    {
        using var tester = new FrameworkDartTester();
        var upperLeftKey = new LabeledGlobalKey<State>("upperLeftKey");
        var upperRightKey = new LabeledGlobalKey<State>("upperRightKey");
        var lowerLeftKey = new LabeledGlobalKey<State>("lowerLeftKey");
        var lowerRightKey = new LabeledGlobalKey<State>("lowerRightKey");

        var controller1 = new TextEditingController();
        tester.AddTearDown(() => controller1.Dispose());
        var controller2 = new TextEditingController();
        tester.AddTearDown(() => controller2.Dispose());
        var controller3 = new TextEditingController();
        tester.AddTearDown(() => controller3.Dispose());
        var controller4 = new TextEditingController();
        tester.AddTearDown(() => controller4.Dispose());

        var focusNodeUpperLeft = new FocusNode(debugLabel: "upperLeft");
        tester.AddTearDown(() => focusNodeUpperLeft.Dispose());
        var focusNodeUpperRight = new FocusNode(debugLabel: "upperRight");
        tester.AddTearDown(() => focusNodeUpperRight.Dispose());
        var focusNodeLowerLeft = new FocusNode(debugLabel: "lowerLeft");
        tester.AddTearDown(() => focusNodeLowerLeft.Dispose());
        var focusNodeLowerRight = new FocusNode(debugLabel: "lowerRight");
        tester.AddTearDown(() => focusNodeLowerRight.Dispose());

        Widget GenerateTestWidgets(bool ignoreTextFields)
        {
            Dictionary<ShortcutActivator, Intent> shortcuts = new Dictionary<ShortcutActivator, Intent>
            {
                [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new DirectionalFocusIntent(
                    TraversalDirection.Left,
                    ignoreTextFields: ignoreTextFields),
                [new SingleActivator(LogicalKeyboardKey.ArrowRight)] = new DirectionalFocusIntent(
                    TraversalDirection.Right,
                    ignoreTextFields: ignoreTextFields),
                [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new DirectionalFocusIntent(
                    TraversalDirection.Down,
                    ignoreTextFields: ignoreTextFields),
                [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new DirectionalFocusIntent(
                    TraversalDirection.Up,
                    ignoreTextFields: ignoreTextFields),
            };

            return new TestWidgetsApp(home: new Shortcuts(
                shortcuts: shortcuts,
                child: new FocusScope(
                    debugLabel: "scope",
                    child: new Column(
                        children:
                        [
                            new Row(
                                children:
                                [
                                    SizedBox.Square(
                                        dimension: 100.0,
                                        child: new EditableText(
                                            autofocus: true,
                                            key: upperLeftKey,
                                            controller: controller1,
                                            focusNode: focusNodeUpperLeft,
                                            cursorColor: new Color(0xffffffff),
                                            backgroundCursorColor: new Color(0xff808080),
                                            style: new TextStyle())),
                                    SizedBox.Square(
                                        dimension: 100.0,
                                        child: new EditableText(
                                            key: upperRightKey,
                                            controller: controller2,
                                            focusNode: focusNodeUpperRight,
                                            cursorColor: new Color(0xffffffff),
                                            backgroundCursorColor: new Color(0xff808080),
                                            style: new TextStyle())),
                                ]),
                            new Row(
                                children:
                                [
                                    SizedBox.Square(
                                        dimension: 100.0,
                                        child: new EditableText(
                                            key: lowerLeftKey,
                                            controller: controller3,
                                            focusNode: focusNodeLowerLeft,
                                            cursorColor: new Color(0xffffffff),
                                            backgroundCursorColor: new Color(0xff808080),
                                            style: new TextStyle())),
                                    SizedBox.Square(
                                        dimension: 100.0,
                                        child: new EditableText(
                                            key: lowerRightKey,
                                            controller: controller4,
                                            focusNode: focusNodeLowerRight,
                                            cursorColor: new Color(0xffffffff),
                                            backgroundCursorColor: new Color(0xff808080),
                                            style: new TextStyle())),
                                ]),
                        ]))));
        }

        tester.PumpWidget(GenerateTestWidgets(false));

        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.True(focusNodeUpperRight.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.True(focusNodeLowerRight.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.True(focusNodeLowerLeft.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);

        tester.PumpWidget(GenerateTestWidgets(true));

        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        Assert.False(focusNodeUpperRight.HasPrimaryFocus);
        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.False(focusNodeLowerRight.HasPrimaryFocus);
        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.False(focusNodeLowerLeft.HasPrimaryFocus);
        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        Assert.True(focusNodeUpperLeft.HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal does not break when no focusable is available "
        + "on a WidgetsApp")]
    public void FocusTraversalDoesNotBreakWhenNoFocusableIsAvailableOnAWidgetsApp()
    {
        using var tester = new FrameworkDartTester();
        List<object> events = [];

        tester.PumpWidget(new TestWidgetsApp(home: new Container()));

        HardwareKeyboard.Instance.AddHandler(@event =>
        {
            events.Add(@event);
            return true;
        });

        tester.Idle();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Idle();

        Assert.Equal(2, events.Count);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal does not throw when no focusable is available "
        + "in a group")]
    public void FocusTraversalDoesNotThrowWhenNoFocusableIsAvailableInAGroup()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new Center(child: new Text("title")))));
        FocusNode? initialFocus = FocusManager.Instance.PrimaryFocus;
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();
        Assert.Equal(initialFocus, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Focus traversal does not break when no focusable is available "
        + "on a WidgetsApp")]
    public void DirectionalFocusTraversalPolicyMixinFocusTraversalDoesNotBreakWhenNoFocusableIsA()
    {
        using var tester = new FrameworkDartTester();
        List<KeyEvent> events = [];

        tester.PumpWidget(new TestWidgetsApp(home: new Placeholder()));

        HardwareKeyboard.Instance.AddHandler(@event =>
        {
            events.Add(@event);
            return true;
        });

        tester.Idle();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Idle();

        Assert.Equal(2, events.Count);
    }

    [Fact(DisplayName =
        "DirectionalFocusTraversalPolicyMixin Custom requestFocusCallback gets called on focusInDirection "
        + "up/down/left/right.")]
    public void CustomRequestFocusCallbackGetsCalledOnFocusInDirectionUpDownLeftRight()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var testNode1 = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => testNode1.Dispose());
        bool calledCallback = false;

        tester.PumpWidget(new FocusTraversalGroup(
            policy: new ReadingOrderTraversalPolicy(
                requestFocusCallback: (node, alignment, alignmentPolicy, curve, duration) => calledCallback = true),
            child: new FocusScope(
                debugLabel: "key1",
                child: new Focus(key: key1, focusNode: testNode1, child: new Container()))));

        Element element = tester.Element(Find.ByKey(key1));
        FocusNode scope = FocusScope.Of(element);
        scope.FocusInDirection(TraversalDirection.Up);

        tester.Pump();

        Assert.True(calledCallback);

        calledCallback = false;

        scope.FocusInDirection(TraversalDirection.Down);
        tester.Pump();

        Assert.True(calledCallback);

        calledCallback = false;

        scope.FocusInDirection(TraversalDirection.Left);
        tester.Pump();

        Assert.True(calledCallback);

        scope.FocusInDirection(TraversalDirection.Right);
        tester.Pump();

        Assert.True(calledCallback);
    }

    [Fact(DisplayName = "FocusTraversalGroup Focus traversal group doesn't introduce a Semantics node")]
    public void FocusTraversalGroupDoesntIntroduceASemanticsNode()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new FocusTraversalGroup(child: new Container()));
        var expectedSemantics = TestSemantics.Root();
        semantics.ExpectHasSemantics(expectedSemantics);
        semantics.Dispose();
    }

    [Fact(DisplayName =
        "FocusTraversalGroup Descendants of FocusTraversalGroup aren't focusable if descendantsAreFocusable is false.")]
    public void DescendantsOfFocusTraversalGroupArentFocusableIfDescendantsAreFocusableIsFalse()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        bool? gotFocus = null;

        tester.PumpWidget(new FocusTraversalGroup(
            descendantsAreFocusable: false,
            child: new Focus(
                onFocusChange: focused => gotFocus = focused,
                child: new Focus(key: key1, focusNode: focusNode, child: new Container(key: key2)))));

        Element childWidget = tester.Element(Find.ByKey(key1));
        FocusNode unfocusableNode = Focus.Of(childWidget);
        Element containerWidget = tester.Element(Find.ByKey(key2));
        FocusNode containerNode = Focus.Of(containerWidget);

        unfocusableNode.RequestFocus();
        tester.Pump();

        Assert.Null(gotFocus);
        Assert.False(containerNode.HasFocus);
        Assert.False(unfocusableNode.HasFocus);

        containerNode.RequestFocus();
        tester.Pump();

        Assert.Null(gotFocus);
        Assert.False(containerNode.HasFocus);
        Assert.False(unfocusableNode.HasFocus);
    }

    [Fact(DisplayName =
        "FocusTraversalGroup Group applies correct policy if focus tree is different from widget tree.")]
    public void GroupAppliesCorrectPolicyIfFocusTreeIsDifferentFromWidgetTree()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var focusNode = new FocusNode(debugLabel: "child");
        tester.AddTearDown(() => focusNode.Dispose());
        var parentFocusNode = new FocusNode(debugLabel: "parent");
        tester.AddTearDown(() => parentFocusNode.Dispose());

        tester.PumpWidget(new Column(
            children:
            [
                new FocusTraversalGroup(
                    policy: new WidgetOrderTraversalPolicy(),
                    child: new Focus(child: Focus.WithExternalFocusNode(
                        key: key1,
                        parentNode: parentFocusNode,
                        focusNode: focusNode,
                        child: new Container(key: key2)))),
                new FocusTraversalGroup(
                    policy: new SkipAllButFirstAndLastPolicy(),
                    child: new FocusScope(child: Focus.WithExternalFocusNode(
                        key: key3,
                        focusNode: parentFocusNode,
                        child: new Container(key: key4)))),
            ]));

        Assert.Equal(parentFocusNode, focusNode.Parent);
        Assert.IsType<SkipAllButFirstAndLastPolicy>(
            FocusTraversalGroup.MaybeOf(key2.CurrentContext!));
        Assert.IsType<SkipAllButFirstAndLastPolicy>(FocusTraversalGroup.Of(key2.CurrentContext!));
    }

    [Fact(DisplayName =
        "FocusTraversalGroup Group parentNode attaches the group to the given node instead of the enclosing scope.")]
    public void GroupParentNodeAttachesTheGroupToTheGivenNodeInsteadOfTheEnclosingScope()
    {
        using var tester = new FrameworkDartTester();
        var parentNode = new FocusScopeNode(debugLabel: "parent");
        tester.AddTearDown(() => parentNode.Dispose());
        var childNode = new FocusNode(debugLabel: "child");
        tester.AddTearDown(() => childNode.Dispose());
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(FocusScope.WithExternalFocusNode(
            focusScopeNode: parentNode,
            child: new FocusScope(child: new FocusTraversalGroup(
                parentNode: FocusManager.Instance.RootScope,
                child: new Focus(focusNode: childNode, child: new SizedBox(key: key))))));

        // The group's node (the parent of childNode) is attached to the root
        // scope, not to the enclosing parentNode.
        FocusNode groupNode = childNode.Parent!;
        Assert.Equal(FocusManager.Instance.RootScope, groupNode.Parent);
        Assert.DoesNotContain(childNode, parentNode.Descendants);
    }

    [Fact(DisplayName =
        "FocusTraversalGroup Descendants of FocusTraversalGroup aren't traversable if "
        + "descendantsAreTraversable is false.")]
    public void DescendantsOfFocusTraversalGroupArentTraversableIfDescendantsAreTraversableIsFal()
    {
        using var tester = new FrameworkDartTester();
        var node1 = new FocusNode();
        tester.AddTearDown(() => node1.Dispose());
        var node2 = new FocusNode();
        tester.AddTearDown(() => node2.Dispose());

        tester.PumpWidget(new FocusTraversalGroup(
            descendantsAreTraversable: false,
            child: new Column(
                children:
                [
                    new Focus(focusNode: node1, child: new Container()),
                    new Focus(focusNode: node2, child: new Container()),
                ])));

        node1.RequestFocus();
        tester.Pump();

        Assert.True(node1.HasPrimaryFocus);
        Assert.False(node2.HasPrimaryFocus);

        Assert.False(FocusManager.Instance.PrimaryFocus!.NextFocus());
        tester.Pump();

        Assert.True(node1.HasPrimaryFocus);
        Assert.False(node2.HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "FocusTraversalGroup FocusTraversalGroup with skipTraversal for all descendants set to true doesn't "
        + "cause an exception.")]
    public void FocusTraversalGroupWithSkipTraversalForAllDescendantsSetToTrueDoesntCauseAnExcep()
    {
        using var tester = new FrameworkDartTester();
        var node1 = new FocusNode();
        tester.AddTearDown(() => node1.Dispose());
        var node2 = new FocusNode();
        tester.AddTearDown(() => node2.Dispose());

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new Focus(skipTraversal: true, focusNode: node1, child: new Container()),
                new Focus(skipTraversal: true, focusNode: node2, child: new Container()),
            ])));

        node1.RequestFocus();
        tester.Pump();

        Assert.True(node1.HasPrimaryFocus);
        Assert.False(node2.HasPrimaryFocus);

        Assert.False(FocusManager.Instance.PrimaryFocus!.NextFocus());
        tester.Pump();

        Assert.True(node1.HasPrimaryFocus);
        Assert.False(node2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusTraversalGroup Nested FocusTraversalGroup with unfocusable children doesn't assert.")]
    public void NestedFocusTraversalGroupWithUnfocusableChildrenDoesntAssert()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        bool? gotFocus = null;

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new Focus(autofocus: true, child: new Container()),
                new FocusTraversalGroup(
                    descendantsAreFocusable: false,
                    child: new Focus(
                        onFocusChange: focused => gotFocus = focused,
                        child: new Focus(key: key1, focusNode: focusNode, child: new Container(key: key2)))),
            ])));

        Element childWidget = tester.Element(Find.ByKey(key1));
        FocusNode unfocusableNode = Focus.Of(childWidget);
        Element containerWidget = tester.Element(Find.ByKey(key2));
        FocusNode containerNode = Focus.Of(containerWidget);

        tester.Pump();
        FocusManager.Instance.PrimaryFocus!.NextFocus();

        Assert.Null(gotFocus);
        Assert.False(containerNode.HasFocus);
        Assert.False(unfocusableNode.HasFocus);

        containerNode.RequestFocus();
        tester.Pump();

        Assert.Null(gotFocus);
        Assert.False(containerNode.HasFocus);
        Assert.False(unfocusableNode.HasFocus);
    }

    [Fact(DisplayName = "FocusTraversalGroup Empty FocusTraversalGroup doesn't cause an exception.")]
    public void EmptyFocusTraversalGroupDoesntCauseAnException()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>("Test Key");
        var focusNode = new FocusNode(debugLabel: "Test Node");
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new FocusTraversalGroup(child: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Column(
                children:
                [
                    new FocusTraversalGroup(child: new Container(key: key)),
                    new Focus(focusNode: focusNode, autofocus: true, child: new Container()),
                ]))));

        tester.Pump();
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.Equal(focusNode, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName = "ExcludeFocusTraversal Descendants aren't traversable")]
    public void DescendantsArentTraversable()
    {
        using var tester = new FrameworkDartTester();
        var node1 = new FocusNode(debugLabel: "node 1");
        tester.AddTearDown(() => node1.Dispose());
        var node2 = new FocusNode(debugLabel: "node 2");
        tester.AddTearDown(() => node2.Dispose());
        var node3 = new FocusNode(debugLabel: "node 3");
        tester.AddTearDown(() => node3.Dispose());
        var node4 = new FocusNode(debugLabel: "node 4");
        tester.AddTearDown(() => node4.Dispose());

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new Focus(autofocus: true, focusNode: node1, child: new Container()),
                new ExcludeFocusTraversal(child: new Focus(
                    focusNode: node2,
                    child: new Focus(focusNode: node3, child: new Container()))),
                new Focus(focusNode: node4, child: new Container()),
            ])));
        tester.Pump();

        Assert.True(node1.HasPrimaryFocus);
        Assert.False(node2.HasPrimaryFocus);
        Assert.False(node3.HasPrimaryFocus);
        Assert.False(node4.HasPrimaryFocus);

        node1.NextFocus();
        tester.Pump();

        Assert.False(node1.HasPrimaryFocus);
        Assert.False(node2.HasPrimaryFocus);
        Assert.False(node3.HasPrimaryFocus);
        Assert.True(node4.HasPrimaryFocus);
    }

    [Fact(DisplayName = "ExcludeFocusTraversal Doesn't introduce a Semantics node")]
    public void DoesntIntroduceASemanticsNode()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new ExcludeFocusTraversal(child: new Container()));
        var expectedSemantics = TestSemantics.Root();
        semantics.ExpectHasSemantics(expectedSemantics);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Default route edge traversal behavior")]
    public void DefaultRouteEdgeTraversalBehavior()
    {
        using var tester = new FrameworkDartTester();
        var nodeA = new FocusNode();
        tester.AddTearDown(() => nodeA.Dispose());
        var nodeB = new FocusNode();
        tester.AddTearDown(() => nodeB.Dispose());

        bool NextFocus()
        {
            bool result = (bool)Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, new NextFocusIntent())!;
            tester.Pump();
            return result;
        }

        bool PreviousFocus()
        {
            bool result = (bool)Actions.Invoke(
                FocusManager.Instance.PrimaryFocus!.Context!,
                new PreviousFocusIntent())!;
            tester.Pump();
            return result;
        }

        tester.PumpWidget(new TestWidgetsApp(home: new Column(
            children:
            [
                new TestButton(focusNode: nodeA, child: new Text("A"), onPressed: () => { }),
                new TestButton(focusNode: nodeB, child: new Text("B"), onPressed: () => { }),
            ])));

        nodeA.RequestFocus();
        tester.Pump();

        Assert.True(nodeA.HasFocus);
        Assert.False(nodeB.HasFocus);

        // A -> B
        Assert.True(NextFocus());
        Assert.False(nodeA.HasFocus);
        Assert.True(nodeB.HasFocus);

        // A <- B
        Assert.True(PreviousFocus());
        Assert.True(nodeA.HasFocus);
        Assert.False(nodeB.HasFocus);

        // A -> B
        Assert.True(NextFocus());
        Assert.False(nodeA.HasFocus);
        Assert.True(nodeB.HasFocus);

        // B ->
        //   * on mobile: cycle back to A
        //   * on web: let the focus escape the app
        Assert.Equal(!false, NextFocus());
        Assert.Equal(!false, nodeA.HasFocus);
        Assert.False(nodeB.HasFocus);

        // Start with A again, but wrap around in the opposite direction
        nodeA.RequestFocus();
        tester.Pump();
        Assert.Equal(!false, PreviousFocus());
        Assert.False(nodeA.HasFocus);
        Assert.Equal(!false, nodeB.HasFocus);
    }

    [Fact(DisplayName = "FocusScopeNode.traversalEdgeBehavior takes effect after update")]
    public void FocusScopeNodeTraversalEdgeBehaviorTakesEffectAfterUpdate()
    {
        using var tester = new FrameworkDartTester();
        var scope = new FocusScopeNode();
        tester.AddTearDown(() => scope.Dispose());
        Assert.Equal(TraversalEdgeBehavior.ClosedLoop, scope.TraversalEdgeBehavior);

        var nodeA = new FocusNode();
        tester.AddTearDown(() => nodeA.Dispose());
        var nodeB = new FocusNode();
        tester.AddTearDown(() => nodeB.Dispose());

        bool NextFocus()
        {
            bool result = (bool)Actions.Invoke(FocusManager.Instance.PrimaryFocus!.Context!, new NextFocusIntent())!;
            tester.Pump();
            return result;
        }

        bool PreviousFocus()
        {
            bool result = (bool)Actions.Invoke(
                FocusManager.Instance.PrimaryFocus!.Context!,
                new PreviousFocusIntent())!;
            tester.Pump();
            return result;
        }

        tester.PumpWidget(new TestWidgetsApp(home: new Focus(
            focusNode: scope,
            child: new Column(
                children:
                [
                    new TestButton(focusNode: nodeA, child: new Text("A"), onPressed: () => { }),
                    new TestButton(focusNode: nodeB, child: new Text("B"), onPressed: () => { }),
                ]))));

        nodeA.RequestFocus();
        tester.Pump();

        Assert.True(nodeA.HasFocus);
        Assert.False(nodeB.HasFocus);

        // A -> B
        Assert.True(NextFocus());
        Assert.False(nodeA.HasFocus);
        Assert.True(nodeB.HasFocus);

        // A <- B (wrap around)
        Assert.True(NextFocus());
        Assert.True(nodeA.HasFocus);
        Assert.False(nodeB.HasFocus);

        // Change the behavior and verify that the new behavior is in effect.
        scope.TraversalEdgeBehavior = TraversalEdgeBehavior.LeaveFlutterView;
        Assert.Equal(TraversalEdgeBehavior.LeaveFlutterView, scope.TraversalEdgeBehavior);

        // A -> B
        Assert.True(NextFocus());
        Assert.False(nodeA.HasFocus);
        Assert.True(nodeB.HasFocus);

        // B -> escape the view
        Assert.False(NextFocus());
        Assert.False(nodeA.HasFocus);
        Assert.False(nodeB.HasFocus);

        // Change the behavior and verify that the new behavior is in effect.
        scope.TraversalEdgeBehavior = TraversalEdgeBehavior.Stop;
        Assert.Equal(TraversalEdgeBehavior.Stop, scope.TraversalEdgeBehavior);

        // B -> A, but stop at the edge
        nodeB.RequestFocus();
        tester.Pump();
        Assert.True(nodeB.HasFocus);
        Assert.False(NextFocus());
        Assert.False(nodeA.HasFocus);
        Assert.True(nodeB.HasFocus);

        // Change the behavior back to closedLoop and verify it's in effect. Also,
        // this time traverse in the opposite direction.
        nodeA.RequestFocus();
        tester.Pump();
        Assert.True(nodeA.HasFocus);
        scope.TraversalEdgeBehavior = TraversalEdgeBehavior.ClosedLoop;
        Assert.Equal(TraversalEdgeBehavior.ClosedLoop, scope.TraversalEdgeBehavior);
        Assert.True(PreviousFocus());
        Assert.False(nodeA.HasFocus);
        Assert.True(nodeB.HasFocus);
    }

    [Fact(DisplayName = "NextFocusAction converts invoke result to KeyEventResult")]
    public void NextFocusActionConvertsInvokeResultToKeyEventResult()
    {
        using var tester = new FrameworkDartTester();
        Assert.Equal(KeyEventResult.Handled, new NextFocusAction().ToKeyEventResult(new NextFocusIntent(), true));
        Assert.Equal(
            KeyEventResult.SkipRemainingHandlers,
            new NextFocusAction().ToKeyEventResult(new NextFocusIntent(), false));
    }

    [Fact(DisplayName = "PreviousFocusAction converts invoke result to KeyEventResult")]
    public void PreviousFocusActionConvertsInvokeResultToKeyEventResult()
    {
        using var tester = new FrameworkDartTester();
        Assert.Equal(
            KeyEventResult.Handled,
            new PreviousFocusAction().ToKeyEventResult(new PreviousFocusIntent(), true));
        Assert.Equal(
            KeyEventResult.SkipRemainingHandlers,
            new PreviousFocusAction().ToKeyEventResult(new PreviousFocusIntent(), false));
    }

    [Fact(DisplayName = "Edge cases for inDirection")]
    public void EdgeCasesForInDirection()
    {
        using var tester = new FrameworkDartTester();
        var focus = Enumerable.Range(0, 6).Select<int, bool?>((int _) => null).ToList();
        var nodes = Enumerable.Range(0, 6).Select((int index) => new FocusNode(debugLabel: $"Node {index}")).ToList();
        var childScope = new FocusScopeNode(debugLabel: "Child Scope");
        tester.AddTearDown(() =>
        {
            foreach (var node in nodes)
            {
                node.Dispose();
            }
            childScope.Dispose();
        });

        Focus MakeFocus(int index)
        {
            return new Focus(
                debugLabel: $"[{index}]",
                focusNode: nodes[index],
                onFocusChange: isFocused => focus[index] = isFocused,
                child: new SizedBox(width: 100.0, height: 100.0));
        }

        void PumpApp()
        {
            /// Layout is:
            ///          [0]
            /// ---------Child FocusScope---------
            ///          [1]
            ///          [2]
            ///              [3]
            /// ---------Child FocusScope End---------
            ///          [4] [5]
            Widget home = new Column(
                crossAxisAlignment: CrossAxisAlignment.Start,
                children:
                [
                    new Row(mainAxisAlignment: MainAxisAlignment.Center, children: [MakeFocus(0)]),
                    new FocusScope(
                        focusScopeNode: childScope,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Start,
                            children:
                            [
                                MakeFocus(1),
                                new Row(
                                    crossAxisAlignment: CrossAxisAlignment.Start,
                                    children:
                                    [
                                        MakeFocus(2),
                                        new Padding(insets: EdgeInsets.Only(top: 100.0), child: MakeFocus(3)),
                                    ]),
                            ])),
                    new Row(children: [MakeFocus(4), MakeFocus(5)]),
                ]);
            // Prevent the arrow keys from scrolling on the web.
            if (false)
            {
                home = new Shortcuts(
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new DirectionalFocusIntent(
                            TraversalDirection.Up),
                        [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new DirectionalFocusIntent(
                            TraversalDirection.Down),
                    },
                    child: home);
            }
            tester.PumpWidget(new TestWidgetsApp(home: home));
        }

        PumpApp();

        void Clear()
        {
            focus = Enumerable.Range(0, focus.Count).Select<int, bool?>((int _) => null).ToList();
        }

        void ResetTo(int index)
        {
            nodes[index].RequestFocus();
            tester.Pump();
            Clear();
        }

        // childScope's directionalTraversalEdgeBehavior is TraversalEdgeBehavior.stop
        // focus is should not change
        childScope.DirectionalTraversalEdgeBehavior = TraversalEdgeBehavior.Stop;
        ResetTo(3);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, null], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, null, null, null], focus);
        Clear();

        // childScope's directionalTraversalEdgeBehavior is TraversalEdgeBehavior.closedLoop
        // focus is should change in a loop
        childScope.DirectionalTraversalEdgeBehavior = TraversalEdgeBehavior.ClosedLoop;
        ResetTo(3);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, true, null, false, null, null], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[null, false, true, null, null, null], focus);
        Clear();

        // childScope's directionalTraversalEdgeBehavior is TraversalEdgeBehavior.parentScope
        // focus can change to the parent scope
        childScope.DirectionalTraversalEdgeBehavior = TraversalEdgeBehavior.ParentScope;
        ResetTo(3);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, false, null, true], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[true, false, null, null, null, null], focus);
        Clear();

        // childScope's directionalTraversalEdgeBehavior is TraversalEdgeBehavior.leaveFlutterView
        // focus will be lost
        childScope.DirectionalTraversalEdgeBehavior = TraversalEdgeBehavior.LeaveFlutterView;
        ResetTo(3);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.Equal((bool?[])[null, null, null, false, null, null], focus);
        Clear();
        ResetTo(1);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.Equal((bool?[])[null, false, null, null, null, null], focus);
        Clear();
    }

    [Fact(DisplayName = "When there is no focused node, the focus can be set to the FocusScopeNode.")]
    public void WhenThereIsNoFocusedNodeTheFocusCanBeSetToTheFocusScopeNode()
    {
        using var tester = new FrameworkDartTester();
        var scope = new FocusScopeNode();
        var childScope = new FocusScopeNode();
        var nodeA = new FocusNode();
        tester.AddTearDown(() =>
        {
            scope.Dispose();
            childScope.Dispose();
            nodeA.Dispose();
        });
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FocusScope(
                focusScopeNode: scope,
                child: new FocusScope(
                    focusScopeNode: childScope,
                    child: new Padding(
                        insets: EdgeInsets.Only(top: 10.0),
                        child: new Focus(focusNode: nodeA, child: new Text("A")))))));
        Assert.True(scope.FocusInDirection(TraversalDirection.Down));
        tester.Pump();
        Assert.True(childScope.HasFocus);
        Assert.False(nodeA.HasFocus);
    }

    [Fact(DisplayName = "GIVEN onFocusNodeCreated is not null THEN it is called when the FocusTraversalGroup is built")]
    public void GIVENOnFocusNodeCreatedIsNotNullTHENItIsCalledWhenTheFocusTraversalGroupIsBuilt()
    {
        using var tester = new FrameworkDartTester();
        FocusNode? node = null;
        tester.PumpWidget(new FocusTraversalGroup(
            onFocusNodeCreated: createdNode => node = createdNode,
            child: SizedBox.Shrink()));
        tester.PumpAndSettle();
        Assert.NotNull(node);
    }

    [Fact(DisplayName =
        "GIVEN a FocusScope with no focusable descendants WHEN the user presses TAB to navigate focus THEN "
        + "focus should skip the scope and land on the next focusable widget without requiring multiple TAB presses")]
    public void GIVENAFocusScopeWithNoFocusableDescendantsWHENTheUserPressesTABToNavigateFocusTH()
    {
        using var tester = new FrameworkDartTester();
        var enabledButton1Node = new FocusNode();
        tester.AddTearDown(() => enabledButton1Node.Dispose());

        var enabledButton2Node = new FocusNode();
        tester.AddTearDown(() => enabledButton2Node.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new Column(
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new TestButton(
                    focusNode: enabledButton1Node,
                    onPressed: () => { },
                    child: new Text("Enabled Button 1")),
                new FocusTraversalGroup(child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new TestButton(child: new Text("Disabled Button 1")),
                        new SizedBox(height: 16.0),
                        new TestButton(child: new Text("Disabled Button 2")),
                    ])),
                new TestButton(
                    focusNode: enabledButton2Node,
                    onPressed: () => { },
                    child: new Text("Enabled Button 2")),
            ]))));

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(enabledButton1Node.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        Assert.True(enabledButton2Node.HasPrimaryFocus);
    }

    private sealed record TestPage<T> : Page
    {
        public Widget Child { get; }

        public TestPage(Widget child, LocalKey? key = null, string? name = null) : base(key: key, name: name)
        {
            Child = child;
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new PageRouteBuilder(
                settings: this,
                pageBuilder: (context, animation, secondaryAnimation) => Child);
        }
    }

    private sealed class SkipAllButFirstAndLastPolicy : DirectionalFocusTraversalPolicy
    {
        public override IEnumerable<FocusNode> SortDescendants(
            IEnumerable<FocusNode> descendants,
            FocusNode currentNode)
        {
            return
            [
                descendants.First(),
                .. currentNode != descendants.First()
                    && currentNode != descendants.Last() ? (FocusNode[])[currentNode] : [],
                descendants.Last(),
            ];
        }
    }
}
