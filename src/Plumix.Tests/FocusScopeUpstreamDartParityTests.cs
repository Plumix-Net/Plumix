using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/focus_scope_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FocusScopeUpstreamDartParityTests
{
    [Fact(DisplayName = "FocusScope Can focus")]
    public void CanFocus()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<TestFocusState>(null);

        tester.PumpWidget(new TestFocus(key: key));

        Assert.False(key.CurrentState!.FocusNode.HasFocus);

        FocusScope.Of(key.CurrentContext!).RequestFocus(key.CurrentState!.FocusNode);
        tester.PumpAndSettle();

        Assert.True(key.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
    }

    [Fact(DisplayName = "FocusScope Can unfocus")]
    public void CanUnfocus()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);
        tester.PumpWidget(new Column(children: [new TestFocus(key: keyA), new TestFocus(key: keyB, name: "b")]));

        Assert.False(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        // Set focus to the "B" node to unfocus the "A" node.
        FocusScope.Of(keyB.CurrentContext!).RequestFocus(keyB.CurrentState!.FocusNode);
        tester.PumpAndSettle();

        Assert.False(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));
        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
    }

    [Fact(DisplayName = "FocusScope Autofocus works")]
    public void AutofocusWorks()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);
        tester.PumpWidget(new Column(
            children: [new TestFocus(key: keyA), new TestFocus(key: keyB, name: "b", autofocus: true)]));

        tester.Pump();

        Assert.False(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));
        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
    }

    [Fact(DisplayName = "FocusScope Can have multiple focused children and they update accordingly")]
    public void CanHaveMultipleFocusedChildrenAndTheyUpdateAccordingly()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);

        tester.PumpWidget(new Column(
            children: [new TestFocus(key: keyA, autofocus: true), new TestFocus(key: keyB, name: "b")]));

        // Autofocus is delayed one frame.
        tester.Pump();
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
        tester.Tap(Find.Text("A FOCUSED"));
        tester.Pump();
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
        tester.Tap(Find.Text("b"));
        tester.Pump();
        Assert.False(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));
        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
        tester.Tap(Find.Text("a"));
        tester.Pump();
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
    }

    [DebugOnlyFact(DisplayName = "FocusScope Can move focus in and out of FocusScope")]
    public void CanMoveFocusInAndOutOfFocusScope()
    {
        using var tester = new FrameworkDartTester();
        var parentFocusScope = new FocusScopeNode(debugLabel: "Parent Scope Node");
        tester.AddTearDown(() => parentFocusScope.Dispose());
        var childFocusScope = new FocusScopeNode(debugLabel: "Child Scope Node");
        tester.AddTearDown(() => childFocusScope.Dispose());
        var key = new LabeledGlobalKey<TestFocusState>(null);

        // Initially create the focus inside of the parent FocusScope.
        tester.PumpWidget(new FocusScope(
            debugLabel: "Parent Scope",
            focusScopeNode: parentFocusScope,
            autofocus: true,
            child: new Column(children: [new TestFocus(key: key, debugLabel: "Child")])));

        Assert.False(key.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));
        FocusScope.Of(key.CurrentContext!).RequestFocus(key.CurrentState!.FocusNode);
        tester.PumpAndSettle();

        Assert.True(key.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.Equal(
            "FocusScopeNode#00000(Parent Scope Node [IN FOCUS PATH])\n"
                + " │ context: FocusScope\n"
                + " │ IN FOCUS PATH\n"
                + " │ focusedChildren: FocusNode#00000(Child [PRIMARY FOCUS])\n"
                + " │\n"
                + " └─Child 1: FocusNode#00000(Child [PRIMARY FOCUS])\n"
                + "     context: Focus\n"
                + "     PRIMARY FOCUS\n",
            FrameworkDartTester.IgnoringHashCodes(parentFocusScope.ToStringDeep()));
        Assert.Equal(
            "FocusScopeNode#00000(Root Focus Scope [IN FOCUS PATH])\n"
                + " │ IN FOCUS PATH\n"
                + " │ focusedChildren: FocusScopeNode#00000(View Scope [IN FOCUS PATH])\n"
                + " │\n"
                + " └─Child 1: FocusTraversalGroupNode#00000(FocusTraversalGroup [IN FOCUS PATH])\n"
                + "   │ context: Focus\n"
                + "   │ NOT FOCUSABLE\n"
                + "   │ IN FOCUS PATH\n"
                + "   │\n"
                + "   └─Child 1: FocusScopeNode#00000(View Scope [IN FOCUS PATH])\n"
                + "     │ context: FocusScopeWithExternalFocusNode\n"
                + "     │ IN FOCUS PATH\n"
                + "     │ focusedChildren: FocusScopeNode#00000(Parent Scope Node [IN FOCUS\n"
                + "     │   PATH])\n"
                + "     │\n"
                + "     └─Child 1: FocusScopeNode#00000(Parent Scope Node [IN FOCUS PATH])\n"
                + "       │ context: FocusScope\n"
                + "       │ IN FOCUS PATH\n"
                + "       │ focusedChildren: FocusNode#00000(Child [PRIMARY FOCUS])\n"
                + "       │\n"
                + "       └─Child 1: FocusNode#00000(Child [PRIMARY FOCUS])\n"
                + "           context: Focus\n"
                + "           PRIMARY FOCUS\n",
            FrameworkDartTester.IgnoringHashCodes(FocusManager.Instance.RootScope.ToStringDeep(
                minLevel: DiagnosticLevel.Info)));

        // Add the child focus scope to the focus tree.
        FocusAttachment childAttachment = childFocusScope.Attach(key.CurrentContext);
        parentFocusScope.SetFirstFocus(childFocusScope);
        tester.PumpAndSettle();
        Assert.True(childFocusScope.IsFirstFocus);

        // Now add the child focus scope with no child focusable in it to the tree.
        tester.PumpWidget(new FocusScope(
            debugLabel: "Parent Scope",
            focusScopeNode: parentFocusScope,
            child: new Column(
                children:
                [
                    new TestFocus(key: key, debugLabel: "Child"),
                    new FocusScope(debugLabel: "Child Scope", focusScopeNode: childFocusScope, child: new Container()),
                ])));

        Assert.False(key.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));

        // Now move the existing focus node into the child focus scope.
        tester.PumpWidget(new FocusScope(
            debugLabel: "Parent Scope",
            focusScopeNode: parentFocusScope,
            child: new Column(
                children:
                [
                    new FocusScope(
                        debugLabel: "Child Scope",
                        focusScopeNode: childFocusScope,
                        child: new TestFocus(key: key, debugLabel: "Child")),
                ])));

        tester.PumpAndSettle();

        Assert.False(key.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));

        // Now remove the child focus scope.
        tester.PumpWidget(new FocusScope(
            debugLabel: "Parent Scope",
            focusScopeNode: parentFocusScope,
            child: new Column(children: [new TestFocus(key: key, debugLabel: "Child")])));

        tester.PumpAndSettle();
        Assert.False(key.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));

        // Must detach the child because we had to attach it in order to call
        // setFirstFocus before adding to the widget.
        childAttachment.Detach();
    }

    [Fact(DisplayName = "FocusScope Setting first focus requests focus for the scope properly.")]
    public void SettingFirstFocusRequestsFocusForTheScopeProperly()
    {
        using var tester = new FrameworkDartTester();
        var parentFocusScope = new FocusScopeNode(debugLabel: "Parent Scope Node");
        tester.AddTearDown(() => parentFocusScope.Dispose());
        var childFocusScope1 = new FocusScopeNode(debugLabel: "Child Scope Node 1");
        tester.AddTearDown(() => childFocusScope1.Dispose());
        var childFocusScope2 = new FocusScopeNode(debugLabel: "Child Scope Node 2");
        tester.AddTearDown(() => childFocusScope2.Dispose());
        var keyA = new LabeledGlobalKey<TestFocusState>("Key A");
        var keyB = new LabeledGlobalKey<TestFocusState>("Key B");
        var keyC = new LabeledGlobalKey<TestFocusState>("Key C");

        tester.PumpWidget(new FocusScope(
            debugLabel: "Parent Scope",
            focusScopeNode: parentFocusScope,
            child: new Column(
                children:
                [
                    new FocusScope(
                        debugLabel: "Child Scope 1",
                        focusScopeNode: childFocusScope1,
                        child: new Column(
                            children:
                            [
                                new TestFocus(key: keyA, autofocus: true, debugLabel: "Child A"),
                                new TestFocus(key: keyB, name: "b", debugLabel: "Child B"),
                            ])),
                    new FocusScope(
                        debugLabel: "Child Scope 2",
                        focusScopeNode: childFocusScope2,
                        child: new TestFocus(key: keyC, name: "c", debugLabel: "Child C")),
                ])));

        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));

        parentFocusScope.SetFirstFocus(childFocusScope2);
        tester.PumpAndSettle();

        Assert.False(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("a"));

        parentFocusScope.SetFirstFocus(childFocusScope1);
        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));

        keyB.CurrentState!.FocusNode.RequestFocus();
        tester.PumpAndSettle();

        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
        Assert.True(parentFocusScope.IsFirstFocus);
        Assert.True(childFocusScope1.IsFirstFocus);

        parentFocusScope.SetFirstFocus(childFocusScope2);
        tester.PumpAndSettle();

        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
        Assert.True(parentFocusScope.IsFirstFocus);
        Assert.False(childFocusScope1.IsFirstFocus);
        Assert.True(childFocusScope2.IsFirstFocus);

        keyC.CurrentState!.FocusNode.RequestFocus();
        tester.PumpAndSettle();

        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
        Assert.True(keyC.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("C FOCUSED"));
        Assert.True(parentFocusScope.IsFirstFocus);
        Assert.False(childFocusScope1.IsFirstFocus);
        Assert.True(childFocusScope2.IsFirstFocus);

        childFocusScope1.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
        Assert.False(keyC.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("c"));
        Assert.True(parentFocusScope.IsFirstFocus);
        Assert.True(childFocusScope1.IsFirstFocus);
        Assert.False(childFocusScope2.IsFirstFocus);
    }

    [Fact(DisplayName = "FocusScope Removing focused widget moves focus to next widget")]
    public void RemovingFocusedWidgetMovesFocusToNextWidget()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);

        tester.PumpWidget(new Column(children: [new TestFocus(key: keyA), new TestFocus(key: keyB, name: "b")]));

        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);

        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        tester.PumpWidget(new Column(children: [new TestFocus(key: keyB, name: "b")]));

        tester.Pump();

        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
    }

    [Fact(DisplayName = "FocusScope Adding a new FocusScope attaches the child to its parent.")]
    public void AddingANewFocusScopeAttachesTheChildToItsParent()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var parentFocusScope = new FocusScopeNode(debugLabel: "Parent Scope Node");
        tester.AddTearDown(() => parentFocusScope.Dispose());
        var childFocusScope = new FocusScopeNode(debugLabel: "Child Scope Node");
        tester.AddTearDown(() => childFocusScope.Dispose());

        tester.PumpWidget(new FocusScope(
            focusScopeNode: childFocusScope,
            child: new TestFocus(debugLabel: "Child", key: keyA)));

        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        Assert.Equal(childFocusScope, FocusScope.Of(keyA.CurrentContext!));
        Assert.Equal(childFocusScope, Focus.Of(keyA.CurrentContext!, scopeOk: true));
        FocusManager.Instance.RootScope.SetFirstFocus(FocusScope.Of(keyA.CurrentContext!));

        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.True(childFocusScope.IsFirstFocus);

        tester.PumpWidget(new FocusScope(
            focusScopeNode: parentFocusScope,
            child: new FocusScope(
                focusScopeNode: childFocusScope,
                child: new TestFocus(debugLabel: "Child", key: keyA))));

        tester.Pump();
        Assert.True(childFocusScope.IsFirstFocus);
        // Node keeps it's focus when moved to the new scope.
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
    }

    [Fact(DisplayName = "FocusScope Setting parentNode determines focus tree hierarchy.")]
    public void SettingParentNodeDeterminesFocusTreeHierarchy()
    {
        using var tester = new FrameworkDartTester();
        var topNode = new FocusNode(debugLabel: "Top");
        tester.AddTearDown(() => topNode.Dispose());
        var parentNode = new FocusNode(debugLabel: "Parent");
        tester.AddTearDown(() => parentNode.Dispose());
        var childNode = new FocusNode(debugLabel: "Child");
        tester.AddTearDown(() => childNode.Dispose());
        var insertedNode = new FocusNode(debugLabel: "Inserted");
        tester.AddTearDown(() => insertedNode.Dispose());

        tester.PumpWidget(new FocusScope(child: Focus.WithExternalFocusNode(
            focusNode: topNode,
            child: new Column(
                children:
                [
                    Focus.WithExternalFocusNode(focusNode: parentNode, child: new SizedBox()),
                    Focus.WithExternalFocusNode(
                        focusNode: childNode,
                        parentNode: parentNode,
                        autofocus: true,
                        child: new SizedBox()),
                ]))));
        tester.Pump();

        Assert.True(childNode.HasPrimaryFocus);
        Assert.True(parentNode.HasFocus);
        Assert.True(topNode.HasFocus);

        // Check that inserting a Focus in between doesn't reparent the child.
        tester.PumpWidget(new FocusScope(child: Focus.WithExternalFocusNode(
            focusNode: topNode,
            child: new Column(
                children:
                [
                    Focus.WithExternalFocusNode(focusNode: parentNode, child: new SizedBox()),
                    Focus.WithExternalFocusNode(
                        focusNode: insertedNode,
                        child: Focus.WithExternalFocusNode(
                            focusNode: childNode,
                            parentNode: parentNode,
                            autofocus: true,
                            child: new SizedBox())),
                ]))));
        tester.Pump();

        Assert.True(childNode.HasPrimaryFocus);
        Assert.True(parentNode.HasFocus);
        Assert.True(topNode.HasFocus);
        Assert.False(insertedNode.HasFocus);
    }

    [Fact(DisplayName = "FocusScope Setting parentNode determines focus scope tree hierarchy.")]
    public void SettingParentNodeDeterminesFocusScopeTreeHierarchy()
    {
        using var tester = new FrameworkDartTester();
        var topNode = new FocusScopeNode(debugLabel: "Top");
        tester.AddTearDown(() => topNode.Dispose());
        var parentNode = new FocusScopeNode(debugLabel: "Parent");
        tester.AddTearDown(() => parentNode.Dispose());
        var childNode = new FocusScopeNode(debugLabel: "Child");
        tester.AddTearDown(() => childNode.Dispose());
        var insertedNode = new FocusScopeNode(debugLabel: "Inserted");
        tester.AddTearDown(() => insertedNode.Dispose());

        tester.PumpWidget(FocusScope.WithExternalFocusNode(
            focusScopeNode: topNode,
            child: new Column(
                children:
                [
                    FocusScope.WithExternalFocusNode(focusScopeNode: parentNode, child: new SizedBox()),
                    FocusScope.WithExternalFocusNode(
                        focusScopeNode: childNode,
                        parentNode: parentNode,
                        child: new Focus(autofocus: true, child: new SizedBox())),
                ])));
        tester.Pump();

        Assert.True(childNode.HasFocus);
        Assert.True(parentNode.HasFocus);
        Assert.True(topNode.HasFocus);

        // Check that inserting a Focus in between doesn't reparent the child.
        tester.PumpWidget(FocusScope.WithExternalFocusNode(
            focusScopeNode: topNode,
            child: new Column(
                children:
                [
                    FocusScope.WithExternalFocusNode(focusScopeNode: parentNode, child: new SizedBox()),
                    FocusScope.WithExternalFocusNode(
                        focusScopeNode: insertedNode,
                        child: FocusScope.WithExternalFocusNode(
                            focusScopeNode: childNode,
                            parentNode: parentNode,
                            child: new Focus(autofocus: true, child: new SizedBox()))),
                ])));
        tester.Pump();

        Assert.True(childNode.HasFocus);
        Assert.True(parentNode.HasFocus);
        Assert.True(topNode.HasFocus);
        Assert.False(insertedNode.HasFocus);
    }

    [Fact(DisplayName = "FocusScope Removing focused widget doesn't move focus to next widget within FocusScope")]
    public void RemovingFocusedWidgetDoesntMoveFocusToNextWidgetWithinFocusScope()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);
        var parentFocusScope = new FocusScopeNode(debugLabel: "Parent Scope");
        tester.AddTearDown(() => parentFocusScope.Dispose());

        tester.PumpWidget(new FocusScope(
            debugLabel: "Parent Scope",
            focusScopeNode: parentFocusScope,
            autofocus: true,
            child: new Column(
                children:
                [
                    new TestFocus(debugLabel: "Widget A", key: keyA),
                    new TestFocus(debugLabel: "Widget B", key: keyB, name: "b"),
                ])));

        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        FocusScopeNode scope = FocusScope.Of(keyA.CurrentContext!);
        FocusManager.Instance.RootScope.SetFirstFocus(scope);

        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        tester.PumpWidget(new FocusScope(
            focusScopeNode: parentFocusScope,
            child: new Column(children: [new TestFocus(key: keyB, name: "b")])));

        tester.Pump();

        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
    }

    [Fact(DisplayName = "FocusScope Removing a FocusScope removes its node from the tree")]
    public void RemovingAFocusScopeRemovesItsNodeFromTheTree()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);
        var scopeKeyA = new LabeledGlobalKey<TestFocusState>(null);
        var scopeKeyB = new LabeledGlobalKey<TestFocusState>(null);
        var parentFocusScope = new FocusScopeNode(debugLabel: "Parent Scope");
        tester.AddTearDown(() => parentFocusScope.Dispose());

        // This checks both FocusScopes that have their own nodes, as well as those
        // that use external nodes.
        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new FocusScope(
                    key: scopeKeyA,
                    focusScopeNode: parentFocusScope,
                    child: new Column(children: [new TestFocus(debugLabel: "Child A", key: keyA)])),
                new FocusScope(
                    key: scopeKeyB,
                    child: new Column(children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b")])),
            ])));

        FocusScope.Of(keyB.CurrentContext!).RequestFocus(keyB.CurrentState!.FocusNode);
        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        FocusScopeNode aScope = FocusScope.Of(keyA.CurrentContext!);
        FocusScopeNode bScope = FocusScope.Of(keyB.CurrentContext!);
        FocusManager.Instance.RootScope.SetFirstFocus(bScope);
        FocusManager.Instance.RootScope.SetFirstFocus(aScope);

        tester.PumpAndSettle();

        Assert.True(FocusScope.Of(keyA.CurrentContext!).IsFirstFocus);
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        Assert.Equal(7, FocusManager.Instance.RootScope.Descendants.Count());
        tester.PumpWidget(new Container());
        Assert.Equal(2, FocusManager.Instance.RootScope.Descendants.Count());
        Assert.DoesNotContain(aScope, FocusManager.Instance.RootScope.Descendants);
        Assert.DoesNotContain(bScope, FocusManager.Instance.RootScope.Descendants);
    }

    [Fact(DisplayName =
        "FocusScope Removing pinned focused scope doesn't move focus to focused widget within next FocusScope")]
    public void RemovingPinnedFocusedScopeDoesntMoveFocusToFocusedWidgetWithinNextFocusScope()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);
        var scopeKeyA = new LabeledGlobalKey<TestFocusState>(null);
        var scopeKeyB = new LabeledGlobalKey<TestFocusState>(null);
        var parentFocusScope1 = new FocusScopeNode(debugLabel: "Parent Scope 1");
        tester.AddTearDown(() => parentFocusScope1.Dispose());
        var parentFocusScope2 = new FocusScopeNode(debugLabel: "Parent Scope 2");
        tester.AddTearDown(() => parentFocusScope2.Dispose());

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new FocusScope(
                    key: scopeKeyA,
                    focusScopeNode: parentFocusScope1,
                    child: new Column(children: [new TestFocus(debugLabel: "Child A", key: keyA)])),
                new FocusScope(
                    key: scopeKeyB,
                    focusScopeNode: parentFocusScope2,
                    child: new Column(children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b")])),
            ])));

        FocusScope.Of(keyB.CurrentContext!).RequestFocus(keyB.CurrentState!.FocusNode);
        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        FocusScopeNode bScope = FocusScope.Of(keyB.CurrentContext!);
        FocusScopeNode aScope = FocusScope.Of(keyA.CurrentContext!);
        FocusManager.Instance.RootScope.SetFirstFocus(bScope);
        FocusManager.Instance.RootScope.SetFirstFocus(aScope);

        tester.PumpAndSettle();

        Assert.True(FocusScope.Of(keyA.CurrentContext!).IsFirstFocus);
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new FocusScope(
                    key: scopeKeyB,
                    focusScopeNode: parentFocusScope2,
                    child: new Column(
                        children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b", autofocus: true)])),
            ])));

        tester.Pump();

        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
    }

    [Fact(DisplayName =
        "FocusScope Removing unpinned focused scope doesn't move focus to focused widget within next FocusScope")]
    public void RemovingUnpinnedFocusedScopeDoesntMoveFocusToFocusedWidgetWithinNextFocusScope()
    {
        using var tester = new FrameworkDartTester();
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);
        var parentFocusScope1 = new FocusScopeNode(debugLabel: "Parent Scope 1");
        tester.AddTearDown(() => parentFocusScope1.Dispose());
        var parentFocusScope2 = new FocusScopeNode(debugLabel: "Parent Scope 2");
        tester.AddTearDown(() => parentFocusScope2.Dispose());

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new FocusScope(
                    focusScopeNode: parentFocusScope1,
                    child: new Column(children: [new TestFocus(debugLabel: "Child A", key: keyA)])),
                new FocusScope(
                    focusScopeNode: parentFocusScope2,
                    child: new Column(children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b")])),
            ])));

        FocusScope.Of(keyB.CurrentContext!).RequestFocus(keyB.CurrentState!.FocusNode);
        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        FocusScopeNode bScope = FocusScope.Of(keyB.CurrentContext!);
        FocusScopeNode aScope = FocusScope.Of(keyA.CurrentContext!);
        FocusManager.Instance.RootScope.SetFirstFocus(bScope);
        FocusManager.Instance.RootScope.SetFirstFocus(aScope);

        tester.PumpAndSettle();

        Assert.True(FocusScope.Of(keyA.CurrentContext!).IsFirstFocus);
        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        tester.PumpWidget(new FocusTraversalGroup(child: new Column(
            children:
            [
                new FocusScope(
                    focusScopeNode: parentFocusScope2,
                    child: new Column(
                        children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b", autofocus: true)])),
            ])));
        tester.Pump();

        Assert.True(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("B FOCUSED"));
    }

    [Fact(DisplayName = "FocusScope Moving widget from one scope to another retains focus")]
    public void MovingWidgetFromOneScopeToAnotherRetainsFocus()
    {
        using var tester = new FrameworkDartTester();
        var parentFocusScope1 = new FocusScopeNode();
        tester.AddTearDown(() => parentFocusScope1.Dispose());
        var parentFocusScope2 = new FocusScopeNode();
        tester.AddTearDown(() => parentFocusScope2.Dispose());
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);

        tester.PumpWidget(new Column(
            children:
            [
                new FocusScope(
                    focusScopeNode: parentFocusScope1,
                    child: new Column(children: [new TestFocus(key: keyA)])),
                new FocusScope(
                    focusScopeNode: parentFocusScope2,
                    child: new Column(children: [new TestFocus(key: keyB, name: "b")])),
            ]));

        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        FocusScopeNode aScope = FocusScope.Of(keyA.CurrentContext!);
        FocusManager.Instance.RootScope.SetFirstFocus(aScope);

        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        tester.PumpWidget(new Column(
            children:
            [
                new FocusScope(
                    focusScopeNode: parentFocusScope1,
                    child: new Column(children: [new TestFocus(key: keyB, name: "b")])),
                new FocusScope(
                    focusScopeNode: parentFocusScope2,
                    child: new Column(children: [new TestFocus(key: keyA)])),
            ]));

        tester.Pump();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
    }

    [Fact(DisplayName = "FocusScope Moving FocusScopeNodes retains focus")]
    public void MovingFocusScopeNodesRetainsFocus()
    {
        using var tester = new FrameworkDartTester();
        var parentFocusScope1 = new FocusScopeNode(debugLabel: "Scope 1");
        tester.AddTearDown(() => parentFocusScope1.Dispose());
        var parentFocusScope2 = new FocusScopeNode(debugLabel: "Scope 2");
        tester.AddTearDown(() => parentFocusScope2.Dispose());
        var keyA = new LabeledGlobalKey<TestFocusState>(null);
        var keyB = new LabeledGlobalKey<TestFocusState>(null);

        tester.PumpWidget(new Column(
            children:
            [
                new FocusScope(
                    focusScopeNode: parentFocusScope1,
                    child: new Column(children: [new TestFocus(debugLabel: "Child A", key: keyA)])),
                new FocusScope(
                    focusScopeNode: parentFocusScope2,
                    child: new Column(children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b")])),
            ]));

        FocusScope.Of(keyA.CurrentContext!).RequestFocus(keyA.CurrentState!.FocusNode);
        FocusScopeNode aScope = FocusScope.Of(keyA.CurrentContext!);
        FocusManager.Instance.RootScope.SetFirstFocus(aScope);

        tester.PumpAndSettle();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));

        // This just swaps the FocusScopeNodes that the FocusScopes have in them.
        tester.PumpWidget(new Column(
            children:
            [
                new FocusScope(
                    focusScopeNode: parentFocusScope2,
                    child: new Column(children: [new TestFocus(debugLabel: "Child A", key: keyA)])),
                new FocusScope(
                    focusScopeNode: parentFocusScope1,
                    child: new Column(children: [new TestFocus(debugLabel: "Child B", key: keyB, name: "b")])),
            ]));

        tester.Pump();

        Assert.True(keyA.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("A FOCUSED"));
        Assert.False(keyB.CurrentState!.FocusNode.HasFocus);
        Finds.OneWidget(Find.Text("b"));
    }

    [Fact(DisplayName = "FocusScope Can focus root node.")]
    public void CanFocusRootNode()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        tester.PumpWidget(new Focus(key: key1, child: new Container()));

        Element firstElement = tester.Element(Find.ByKey(key1));
        FocusScopeNode rootNode = FocusScope.Of(firstElement);
        rootNode.RequestFocus();

        tester.Pump();

        Assert.True(rootNode.HasFocus);
        Assert.Equal(FocusManager.Instance.RootScope.Descendants.ToList()[1], rootNode);
    }

    [Fact(DisplayName = "FocusScope Can autofocus a node.")]
    public void CanAutofocusANode()
    {
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode(debugLabel: "Test Node");
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new Focus(focusNode: focusNode, child: new Container()));

        tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);

        tester.PumpWidget(new Focus(autofocus: true, focusNode: focusNode, child: new Container()));

        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScope Won't autofocus a node if one is already focused.")]
    public void WontAutofocusANodeIfOneIsAlreadyFocused()
    {
        using var tester = new FrameworkDartTester();
        var focusNodeA = new FocusNode(debugLabel: "Test Node A");
        tester.AddTearDown(() => focusNodeA.Dispose());
        var focusNodeB = new FocusNode(debugLabel: "Test Node B");
        tester.AddTearDown(() => focusNodeB.Dispose());
        tester.PumpWidget(new Column(
            children: [new Focus(focusNode: focusNodeA, autofocus: true, child: new Container())]));

        tester.Pump();
        Assert.True(focusNodeA.HasPrimaryFocus);

        tester.PumpWidget(new Column(
            children:
            [
                new Focus(focusNode: focusNodeA, child: new Container()),
                new Focus(focusNode: focusNodeB, autofocus: true, child: new Container()),
            ]));

        tester.Pump();
        Assert.False(focusNodeB.HasPrimaryFocus);
        Assert.True(focusNodeA.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScope FocusScope does not crash at zero area")]
    public void FocusScopeDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var focusScopeNode = new FocusScopeNode();
        tester.AddTearDown(() => tester.View.Reset());
        tester.AddTearDown(() => focusScopeNode.Dispose());
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FocusScope(focusScopeNode: focusScopeNode, child: new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FocusScope>()));
        focusScopeNode.RequestFocus();
        tester.Pump();
    }

    [Fact(DisplayName = "Focus Focus.of stops at the nearest Focus widget.")]
    public void FocusOfStopsAtTheNearestFocusWidget()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        var key6 = new LabeledGlobalKey<State>("6");
        var scopeNode = new FocusScopeNode();
        tester.AddTearDown(() => scopeNode.Dispose());
        tester.PumpWidget(new FocusScope(
            key: key1,
            focusScopeNode: scopeNode,
            debugLabel: "Key 1",
            child: new Container(
                key: key2,
                child: new Focus(
                    debugLabel: "Key 3",
                    key: key3,
                    child: new Container(
                        key: key4,
                        child: new Focus(debugLabel: "Key 5", key: key5, child: new Container(key: key6)))))));
        Element element1 = tester.Element(Find.ByKey(key1));
        Element element2 = tester.Element(Find.ByKey(key2));
        Element element3 = tester.Element(Find.ByKey(key3));
        Element element4 = tester.Element(Find.ByKey(key4));
        Element element5 = tester.Element(Find.ByKey(key5));
        Element element6 = tester.Element(Find.ByKey(key6));
        FocusNode root = element1.Owner!.FocusManager.RootScope;

        Assert.Null(Focus.MaybeOf(element1));
        Assert.Null(Focus.MaybeOf(element2));
        Assert.Null(Focus.MaybeOf(element3));
        Assert.Equal(root, Focus.Of(element4).Parent!.Parent!.Parent!.Parent);
        Assert.Equal(root, Focus.Of(element5).Parent!.Parent!.Parent!.Parent);
        Assert.Equal(root, Focus.Of(element6).Parent!.Parent!.Parent!.Parent!.Parent);
    }

    [Fact(DisplayName = "Focus Can traverse Focus children.")]
    public void CanTraverseFocusChildren()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var key3 = new LabeledGlobalKey<State>("3");
        var key4 = new LabeledGlobalKey<State>("4");
        var key5 = new LabeledGlobalKey<State>("5");
        var key6 = new LabeledGlobalKey<State>("6");
        var key7 = new LabeledGlobalKey<State>("7");
        var key8 = new LabeledGlobalKey<State>("8");
        tester.PumpWidget(new Focus(child: new Column(
            key: key1,
            children:
            [
                new Focus(key: key2, child: new Focus(key: key3, child: new Container())),
                new Focus(key: key4, child: new Focus(key: key5, child: new Container())),
                new Focus(
                    key: key6,
                    child: new Column(
                        children:
                        [
                            new Focus(key: key7, child: new Container()),
                            new Focus(key: key8, child: new Container()),
                        ])),
            ])));

        Element firstScope = tester.Element(Find.ByKey(key1));
        List<FocusNode> nodes = [];
        List<Key> keys = [];
        bool Visitor(FocusNode node)
        {
            nodes.Add(node);
            keys.Add(node.Context!.Widget.Key!);
            return true;
        }

        tester.Pump();

        Focus.Of(firstScope).Descendants.ToList().ForEach(node => Visitor(node));
        Assert.Equal(7, nodes.Count);
        Assert.Equal(7, keys.Count);
        // Depth first.
        Assert.Equal((Key[])[key3, key2, key5, key4, key7, key8, key6], keys);

        // Just traverses a sub-tree.
        Element secondScope = tester.Element(Find.ByKey(key7));
        nodes.Clear();
        keys.Clear();
        Focus.Of(secondScope).Descendants.ToList().ForEach(node => Visitor(node));
        Assert.Equal(2, nodes.Count);
        Assert.Equal((Key[])[key7, key8], keys);
    }

    [Fact(DisplayName = "Focus Can set focus.")]
    public void CanSetFocus()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        bool gotFocus = default;
        tester.PumpWidget(new Focus(onFocusChange: focused => gotFocus = focused, child: new Container(key: key1)));

        Element firstNode = tester.Element(Find.ByKey(key1));
        FocusNode node = Focus.Of(firstNode);
        node.RequestFocus();

        tester.Pump();

        Assert.True(gotFocus);
        Assert.True(node.HasFocus);
    }

    [Fact(DisplayName = "Focus Focus is ignored when set to not focusable.")]
    public void FocusIsIgnoredWhenSetToNotFocusable()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        bool? gotFocus = null;
        tester.PumpWidget(new Focus(
            canRequestFocus: false,
            onFocusChange: focused => gotFocus = focused,
            child: new Container(key: key1)));

        Element firstNode = tester.Element(Find.ByKey(key1));
        FocusNode node = Focus.Of(firstNode);
        node.RequestFocus();

        tester.Pump();

        Assert.Null(gotFocus);
        Assert.False(node.HasFocus);
    }

    [Fact(DisplayName = "Focus Focus is lost when set to not focusable.")]
    public void FocusIsLostWhenSetToNotFocusable()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        bool? gotFocus = null;
        tester.PumpWidget(new Focus(
            autofocus: true,
            canRequestFocus: true,
            onFocusChange: focused => gotFocus = focused,
            child: new Container(key: key1)));

        Element firstNode = tester.Element(Find.ByKey(key1));
        FocusNode node = Focus.Of(firstNode);
        node.RequestFocus();

        tester.Pump();

        Assert.True(gotFocus);
        Assert.True(node.HasFocus);

        gotFocus = null;
        tester.PumpWidget(new Focus(
            canRequestFocus: false,
            onFocusChange: focused => gotFocus = focused,
            child: new Container(key: key1)));

        firstNode = tester.Element(Find.ByKey(key1));
        node = Focus.Of(firstNode);
        node.RequestFocus();

        tester.Pump();

        Assert.False(gotFocus);
        Assert.False(node.HasFocus);
    }

    [Fact(DisplayName = "Focus Child of unfocusable Focus can get focus.")]
    public void ChildOfUnfocusableFocusCanGetFocus()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        bool? gotFocus = null;
        tester.PumpWidget(new Focus(
            canRequestFocus: false,
            onFocusChange: focused => gotFocus = focused,
            child: new Focus(key: key1, focusNode: focusNode, child: new Container(key: key2))));

        Element childWidget = tester.Element(Find.ByKey(key1));
        FocusNode unfocusableNode = Focus.Of(childWidget);
        unfocusableNode.RequestFocus();

        tester.Pump();

        Assert.Null(gotFocus);
        Assert.False(unfocusableNode.HasFocus);

        Element containerWidget = tester.Element(Find.ByKey(key2));
        FocusNode focusableNode = Focus.Of(containerWidget);
        focusableNode.RequestFocus();

        tester.Pump();

        Assert.True(gotFocus);
        Assert.True(unfocusableNode.HasFocus);
    }

    [Fact(DisplayName = "Focus Nodes are removed when all Focuses are removed.")]
    public void NodesAreRemovedWhenAllFocusesAreRemoved()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        bool gotFocus = default;
        tester.PumpWidget(new FocusScope(child: new Focus(
            onFocusChange: focused => gotFocus = focused,
            child: new Container(key: key1))));

        Element firstNode = tester.Element(Find.ByKey(key1));
        FocusNode node = Focus.Of(firstNode);
        node.RequestFocus();

        tester.Pump();

        Assert.True(gotFocus);
        Assert.True(node.HasFocus);

        tester.PumpWidget(new Container());
        // Even with no other focusable widgets, there will be the top level focus
        // traversal and view focus nodes.
        Assert.Equal(2, FocusManager.Instance.RootScope.Descendants.Count);
    }

    [Fact(DisplayName = "Focus Focus widgets set Semantics information about focus")]
    public void FocusWidgetsSetSemanticsInformationAboutFocus()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<TestFocusState>(null);

        tester.PumpWidget(new TestFocus(key: key));

        SemanticsNode semantics = tester.GetSemantics(Find.ByKey(key));

        Assert.False(key.CurrentState!.FocusNode.HasFocus);
        Assert.Equal(
            SemanticsFlags.IsFocusable, semantics.Flags & (SemanticsFlags.IsFocusable | SemanticsFlags.IsFocused));

        FocusScope.Of(key.CurrentContext!).RequestFocus(key.CurrentState!.FocusNode);
        tester.PumpAndSettle();

        Assert.True(key.CurrentState!.FocusNode.HasFocus);
        Assert.True(semantics.Flags.HasFlag(SemanticsFlags.IsFocused));

        key.CurrentState!.FocusNode.CanRequestFocus = false;
        tester.PumpAndSettle();

        Assert.False(key.CurrentState!.FocusNode.HasFocus);
        Assert.False(key.CurrentState!.FocusNode.CanRequestFocus);
        Assert.Equal((SemanticsFlags)0, semantics.Flags & (SemanticsFlags.IsFocusable | SemanticsFlags.IsFocused));
    }

    [Fact(DisplayName = "Focus Setting canRequestFocus on focus node causes update.")]
    public void SettingCanRequestFocusOnFocusNodeCausesUpdate()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<TestFocusState>(null);

        var testFocus = new TestFocus(key: key);
        tester.PumpWidget(testFocus);

        tester.PumpAndSettle();
        key.CurrentState!.Built = false;
        key.CurrentState!.FocusNode.CanRequestFocus = false;
        tester.PumpAndSettle();
        key.CurrentState!.Built = true;

        Assert.False(key.CurrentState!.FocusNode.CanRequestFocus);
    }

    [Fact(DisplayName = "Focus canRequestFocus causes descendants of scope to be skipped.")]
    public void CanRequestFocusCausesDescendantsOfScopeToBeSkipped()
    {
        using var tester = new FrameworkDartTester();
        var scope1 = new LabeledGlobalKey<State>("scope1");
        var scope2 = new LabeledGlobalKey<State>("scope2");
        var focus1 = new LabeledGlobalKey<State>("focus1");
        var focus2 = new LabeledGlobalKey<State>("focus2");
        var container1 = new LabeledGlobalKey<State>("container");
        void PumpTest(
            bool allowScope1 = true,
            bool allowScope2 = true,
            bool allowFocus1 = true,
            bool allowFocus2 = true)
        {
            tester.PumpWidget(new FocusScope(
                key: scope1,
                canRequestFocus: allowScope1,
                child: new FocusScope(
                    key: scope2,
                    canRequestFocus: allowScope2,
                    child: new Focus(
                        key: focus1,
                        canRequestFocus: allowFocus1,
                        child: new Focus(
                            key: focus2,
                            canRequestFocus: allowFocus2,
                            child: new Container(key: container1))))));
            tester.Pump();
        }

        // Check childless node (focus2).
        PumpTest();
        Focus.Of(container1.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);
        PumpTest(allowFocus2: false);
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        Focus.Of(container1.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        PumpTest();
        Focus.Of(container1.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);

        // Check FocusNode with child (focus1). Shouldn't affect children.
        PumpTest(allowFocus1: false);
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);
        // focus2 has focus.
        Focus.Of(focus2.CurrentContext!).RequestFocus();
        // Try to focus focus1
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);
        // focus2 still has focus.
        Focus.Of(container1.CurrentContext!).RequestFocus();
        // Now try to focus focus2
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);
        PumpTest();
        // Try again, now that we've set focus1's canRequestFocus to true again.
        Focus.Of(container1.CurrentContext!).Unfocus();
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        Focus.Of(container1.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);

        // Check FocusScopeNode with only FocusNode children (scope2). Should affect children.
        PumpTest(allowScope2: false);
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        FocusScope.Of(focus1.CurrentContext!).RequestFocus();
        // Try to focus scope2
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        Focus.Of(focus2.CurrentContext!).RequestFocus();
        // Try to focus focus1
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        Focus.Of(container1.CurrentContext!).RequestFocus();
        // Try to focus focus2
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        PumpTest();
        // Try again, now that we've set scope2's canRequestFocus to true again.
        Focus.Of(container1.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);

        // Check FocusScopeNode with both FocusNode children and FocusScope children (scope1). Should affect children.
        PumpTest(allowScope1: false);
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        FocusScope.Of(scope2.CurrentContext!).RequestFocus();
        // Try to focus scope1
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        FocusScope.Of(focus1.CurrentContext!).RequestFocus();
        // Try to focus scope2
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        Focus.Of(focus2.CurrentContext!).RequestFocus();
        // Try to focus focus1
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        Focus.Of(container1.CurrentContext!).RequestFocus();
        // Try to focus focus2
        tester.Pump();
        Assert.False(Focus.Of(container1.CurrentContext!).HasFocus);
        PumpTest();
        // Try again, now that we've set scope1's canRequestFocus to true again.
        Focus.Of(container1.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.True(Focus.Of(container1.CurrentContext!).HasFocus);
    }

    [Fact(DisplayName = "Focus skipTraversal works as expected.")]
    public void SkipTraversalWorksAsExpected()
    {
        using var tester = new FrameworkDartTester();
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        tester.AddTearDown(() => scope1.Dispose());
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        var focus1 = new FocusNode(debugLabel: "focus1");
        tester.AddTearDown(() => focus1.Dispose());
        var focus2 = new FocusNode(debugLabel: "focus2");
        tester.AddTearDown(() => focus2.Dispose());

        void PumpTest(
            bool traverseScope1 = false,
            bool traverseScope2 = false,
            bool traverseFocus1 = false,
            bool traverseFocus2 = false)
        {
            tester.PumpWidget(new FocusScope(
                focusScopeNode: scope1,
                skipTraversal: traverseScope1,
                child: new FocusScope(
                    focusScopeNode: scope2,
                    skipTraversal: traverseScope2,
                    child: new Focus(
                        focusNode: focus1,
                        skipTraversal: traverseFocus1,
                        child: new Focus(focusNode: focus2, skipTraversal: traverseFocus2, child: new Container())))));
            tester.Pump();
        }

        PumpTest();
        Assert.Equal((FocusNode[])[focus2, focus1, scope2], scope1.TraversalDescendants);

        // Check childless node (focus2).
        PumpTest(traverseFocus2: true);
        Assert.Equal((FocusNode[])[focus1, scope2], scope1.TraversalDescendants);

        // Check FocusNode with child (focus1). Shouldn't affect children.
        PumpTest(traverseFocus1: true);
        Assert.Equal((FocusNode[])[focus2, scope2], scope1.TraversalDescendants);

        // Check FocusScopeNode with only FocusNode children (scope2). Should affect children.
        PumpTest(traverseScope2: true);
        Assert.Equal((FocusNode[])[focus2, focus1], scope1.TraversalDescendants);

        // Check FocusScopeNode with both FocusNode children and FocusScope children (scope1). Should affect children.
        PumpTest(traverseScope1: true);
        Assert.Equal((FocusNode[])[focus2, focus1, scope2], scope1.TraversalDescendants);
    }

    [Fact(DisplayName = "Focus descendantsAreFocusable works as expected.")]
    public void DescendantsAreFocusableWorksAsExpected()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        bool? gotFocus = null;
        tester.PumpWidget(new Focus(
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

    [Fact(DisplayName = "Focus descendantsAreTraversable works as expected.")]
    public void DescendantsAreTraversableWorksAsExpected()
    {
        using var tester = new FrameworkDartTester();
        var scopeNode = new FocusScopeNode(debugLabel: "scope");
        tester.AddTearDown(() => scopeNode.Dispose());
        var node1 = new FocusNode(debugLabel: "node 1");
        tester.AddTearDown(() => node1.Dispose());
        var node2 = new FocusNode(debugLabel: "node 2");
        tester.AddTearDown(() => node2.Dispose());
        var node3 = new FocusNode(debugLabel: "node 3");
        tester.AddTearDown(() => node3.Dispose());

        tester.PumpWidget(new FocusScope(
            focusScopeNode: scopeNode,
            child: new Column(
                children:
                [
                    new Focus(focusNode: node1, child: new Container()),
                    new Focus(
                        focusNode: node2,
                        descendantsAreTraversable: false,
                        child: new Focus(focusNode: node3, child: new Container())),
                ])));
        tester.Pump();

        Assert.Equal((FocusNode[])[node1, node2], scopeNode.TraversalDescendants);
        Assert.Equal((FocusNode[])[], node2.TraversalDescendants);
    }

    [Fact(DisplayName = "Focus Focus doesn't introduce a Semantics node when includeSemantics is false")]
    public void FocusDoesntIntroduceASemanticsNodeWhenIncludeSemanticsIsFalse()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Focus(includeSemantics: false, child: new Container()));
        var expectedSemantics = TestSemantics.Root();
        semantics.ExpectHasSemantics(expectedSemantics);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Focus Focus passes changes in attribute values to its focus node")]
    public void FocusPassesChangesInAttributeValuesToItsFocusNode()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Focus(child: new Container()));
    }

    [Fact(DisplayName = "Focus Focus widget gains input focus when it gains accessibility focus")]
    public void FocusWidgetGainsInputFocusWhenItGainsAccessibilityFocus()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Focus(focusNode: focusNode, child: new Text("Test"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.IsFocusable,
                        actions: SemanticsActions.Focus,
                        label: "Test",
                        textDirection: TextDirection.Rtl),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        Assert.False(focusNode.HasFocus);
        semanticsOwner.PerformAction(1, SemanticsActions.Focus);
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        semantics.Dispose();
    }

    [Fact(DisplayName = "Focus Focus does not crash at zero area")]
    public void FocusDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var focusNode = new FocusNode();
        tester.AddTearDown(() => tester.View.Reset());
        tester.AddTearDown(() => focusNode.Dispose());
        var key = new ValueKey<string>("focus");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Focus(key: key, focusNode: focusNode, child: new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByKey(key)));
        focusNode.RequestFocus();
        tester.Pump();
    }

    [Fact(DisplayName = "ExcludeFocus Descendants of ExcludeFocus aren't focusable.")]
    public void DescendantsOfExcludeFocusArentFocusable()
    {
        using var tester = new FrameworkDartTester();
        var key1 = new LabeledGlobalKey<State>("1");
        var key2 = new LabeledGlobalKey<State>("2");
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        bool? gotFocus = null;
        tester.PumpWidget(new ExcludeFocus(child: new Focus(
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

    [Fact(DisplayName = "ExcludeFocus ExcludeFocus doesn't transfer focus to another descendant.")]
    public void ExcludeFocusDoesntTransferFocusToAnotherDescendant()
    {
        using var tester = new FrameworkDartTester();
        var parentFocusNode = new FocusNode(debugLabel: "group");
        tester.AddTearDown(() => parentFocusNode.Dispose());
        var focusNode1 = new FocusNode(debugLabel: "node 1");
        tester.AddTearDown(() => focusNode1.Dispose());
        var focusNode2 = new FocusNode(debugLabel: "node 2");
        tester.AddTearDown(() => focusNode2.Dispose());
        tester.PumpWidget(new ExcludeFocus(
            excluding: false,
            child: new Focus(
                focusNode: parentFocusNode,
                child: new Column(
                    children:
                    [
                        new Focus(autofocus: true, focusNode: focusNode1, child: new Container()),
                        new Focus(focusNode: focusNode2, child: new Container()),
                    ]))));

        tester.Pump();

        Assert.True(parentFocusNode.HasFocus);
        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasFocus);

        // Move focus to the second node to create some focus history for the scope.
        focusNode2.RequestFocus();
        tester.Pump();

        Assert.True(parentFocusNode.HasFocus);
        Assert.False(focusNode1.HasFocus);
        Assert.True(focusNode2.HasPrimaryFocus);

        // Now turn off the focus for the subtree.
        tester.PumpWidget(new ExcludeFocus(child: new Focus(
            focusNode: parentFocusNode,
            child: new Column(
                children:
                [
                    new Focus(autofocus: true, focusNode: focusNode1, child: new Container()),
                    new Focus(focusNode: focusNode2, child: new Container()),
                ]))));
        tester.Pump();

        Assert.False(focusNode1.HasFocus);
        Assert.False(focusNode2.HasFocus);
        Assert.False(parentFocusNode.HasFocus);
        Assert.True(parentFocusNode.EnclosingScope!.HasPrimaryFocus);
    }

    [Fact(DisplayName = "ExcludeFocus ExcludeFocus doesn't introduce a Semantics node")]
    public void ExcludeFocusDoesntIntroduceASemanticsNode()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = new Size(2400, 1800);
        tester.View.DevicePixelRatio = 3.0;
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new ExcludeFocus(child: new Container()));
        var expectedSemantics = TestSemantics.Root();
        semantics.ExpectHasSemantics(expectedSemantics);
        semantics.Dispose();
    }

    [Fact(DisplayName =
        "ExcludeFocus Setting parent FocusScope.canRequestFocus to false, does not set descendant "
        + "Focus._internalNode._canRequestFocus to false")]
    public void SettingParentFocusScopeCanRequestFocusToFalseDoesNotSetDescendantFocusInternalNo()
    {
        using var tester = new FrameworkDartTester();
        var childFocusNode = new FocusNode(debugLabel: "node 1");
        tester.AddTearDown(() => childFocusNode.Dispose());

        Widget BuildFocusTree(bool parentCanRequestFocus)
        {
            return new FocusScope(
                canRequestFocus: parentCanRequestFocus,
                child: new Column(children: [new Focus(focusNode: childFocusNode, child: new Container())]));
        }

        // childFocusNode.canRequestFocus is true when parent canRequestFocus is true
        tester.PumpWidget(BuildFocusTree(parentCanRequestFocus: true));
        Assert.True(childFocusNode.CanRequestFocus);

        // childFocusNode.canRequestFocus is false when parent canRequestFocus is false
        tester.PumpWidget(BuildFocusTree(parentCanRequestFocus: false));
        Assert.False(childFocusNode.CanRequestFocus);

        // childFocusNode.canRequestFocus is true again when parent canRequestFocus is changed back to true
        tester.PumpWidget(BuildFocusTree(parentCanRequestFocus: true));
        Assert.True(childFocusNode.CanRequestFocus);
    }

    private sealed class TestFocus : StatefulWidget
    {
        public string? DebugLabel { get; }

        public string Name { get; }

        public bool Autofocus { get; }

        public FocusNode? ParentNode { get; }

        public TestFocus(
            Key? key = null,
            string? debugLabel = null,
            string name = "a",
            bool autofocus = false,
            FocusNode? parentNode = null) : base(key: key)
        {
            DebugLabel = debugLabel;
            Name = name;
            Autofocus = autofocus;
            ParentNode = parentNode;
        }

        public override State CreateState() => new TestFocusState();
    }

    private sealed class TestFocusState : State<TestFocus>
    {
        public FocusNode FocusNode { get; set; } = null!;

        private string _label = null!;

        public bool Built { get; set; } = false;

        public override void Dispose()
        {
            FocusNode.RemoveListener(UpdateLabel);
            FocusNode.Dispose();
            base.Dispose();
        }

        public string Label =>
            FocusNode.HasFocus ? $"{Widget.Name.ToUpperInvariant()} FOCUSED" : Widget.Name.ToLowerInvariant();

        public override void InitState()
        {
            base.InitState();
            FocusNode = new FocusNode(debugLabel: Widget.DebugLabel);
            _label = Label;
            FocusNode.AddListener(UpdateLabel);
        }

        private void UpdateLabel()
        {
            SetState(() => _label = Label);
        }

        public override Widget Build(BuildContext context)
        {
            Built = true;
            return new GestureDetector(
                onTap: () => FocusScope.Of(context).RequestFocus(FocusNode),
                child: new Focus(
                    autofocus: Widget.Autofocus,
                    focusNode: FocusNode,
                    parentNode: Widget.ParentNode,
                    debugLabel: Widget.DebugLabel,
                    child: new Text(_label, textDirection: TextDirection.Ltr)));
        }
    }

    private sealed class TestExternalFocusNode : FocusNode
    {
        public bool IsModified { get; set; } = false;

        private FocusOnKeyEventCallback? _onKeyEvent;

        public TestExternalFocusNode()
        {
        }

        public new FocusOnKeyEventCallback? OnKeyEvent => _onKeyEvent;

        // setter
        public void SetOnKeyEvent(FocusOnKeyEventCallback? newValue)
        {
            if (newValue != _onKeyEvent)
            {
                _onKeyEvent = newValue;
                IsModified = true;
            }
        }

        // setter
        public void SetDescendantsAreFocusable(bool newValue)
        {
            base.DescendantsAreFocusable = newValue;
            IsModified = true;
        }

        // setter
        public void SetDescendantsAreTraversable(bool newValue)
        {
            base.DescendantsAreTraversable = newValue;
            IsModified = true;
        }

        // setter
        public void SetSkipTraversal(bool newValue)
        {
            base.SkipTraversal = newValue;
            IsModified = true;
        }

        // setter
        public void SetCanRequestFocus(bool newValue)
        {
            base.CanRequestFocus = newValue;
            IsModified = true;
        }
    }
}
