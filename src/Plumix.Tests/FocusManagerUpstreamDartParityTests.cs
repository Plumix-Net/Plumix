using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/focus_manager_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FocusManagerUpstreamDartParityTests
{
    private readonly GlobalKey<State> _widgetKey = new LabeledGlobalKey<State>(null);

    private BuildContext SetupWidget(FrameworkDartTester tester)
    {
        tester.PumpWidget(new Container(key: _widgetKey));
        return _widgetKey.CurrentContext!;
    }

    [Fact(DisplayName = "FocusNode Can add children.")]
    public void CanAddChildren()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var parent = new FocusNode();
        tester.AddTearDown(() => parent.Dispose());
        FocusAttachment parentAttachment = parent.Attach(context);
        var child1 = new FocusNode();
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode();
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        parentAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        child1Attachment.Reparent(parent: parent);
        Assert.Equal(parent, child1.Parent);
        Assert.Equal(child1, parent.Children.First());
        Assert.Equal(child1, parent.Children.Last());
        child2Attachment.Reparent(parent: parent);
        Assert.Equal(parent, child1.Parent);
        Assert.Equal(parent, child2.Parent);
        Assert.Equal(child1, parent.Children.First());
        Assert.Equal(child2, parent.Children.Last());
    }

    [Fact(DisplayName = "FocusNode Can remove children.")]
    public void CanRemoveChildren()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var parent = new FocusNode();
        tester.AddTearDown(() => parent.Dispose());
        FocusAttachment parentAttachment = parent.Attach(context);
        var child1 = new FocusNode();
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode();
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        parentAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        child1Attachment.Reparent(parent: parent);
        child2Attachment.Reparent(parent: parent);
        Assert.Equal(parent, child1.Parent);
        Assert.Equal(parent, child2.Parent);
        Assert.Equal(child1, parent.Children.First());
        Assert.Equal(child2, parent.Children.Last());
        child1Attachment.Detach();
        Assert.Null(child1.Parent);
        Assert.Equal(parent, child2.Parent);
        Assert.Equal(child2, parent.Children.First());
        Assert.Equal(child2, parent.Children.Last());
        child2Attachment.Detach();
        Assert.Null(child1.Parent);
        Assert.Null(child2.Parent);
        Assert.Empty(parent.Children);
    }

    [Fact(DisplayName = "FocusNode Geometry is transformed properly.")]
    public void GeometryIsTransformedProperly()
    {
        using var tester = new FrameworkDartTester();
        var focusNode1 = new FocusNode(debugLabel: "Test Node 1");
        tester.AddTearDown(() => focusNode1.Dispose());
        var focusNode2 = new FocusNode(debugLabel: "Test Node 2");
        tester.AddTearDown(() => focusNode2.Dispose());

        tester.PumpWidget(new Padding(
            insets: EdgeInsets.All(8.0),
            child: new Column(
                children:
                [
                    new Focus(focusNode: focusNode1, child: new SizedBox(width: 200.0, height: 100.0)),
                    Transform.Translate(
                        offset: new Offset(10.0, 20.0),
                        child: Transform.Scale(
                            scale: 0.33,
                            child: Transform.Rotate(
                                angle: Math.PI,
                                child: new Focus(
                                    focusNode: focusNode2,
                                    child: new SizedBox(width: 200.0, height: 100.0))))),
                ])));
        focusNode2.RequestFocus();
        tester.Pump();

        Assert.Equal(Rect.FromLTRB(300.0, 8.0, 500.0, 108.0), focusNode1.Rect);
        DartMatchers.Near(Rect.FromLTRB(443.0, 194.5, 377.0, 161.5), focusNode2.Rect);
        Assert.Equal(new Size(200.0, 100.0), focusNode1.Size);
        Assert.Equal(new Size(-66.0, -33.0), focusNode2.Size);
        Assert.Equal(new Offset(300.0, 8.0), focusNode1.Offset);
        Assert.Equal(new Offset(443.0, 194.5), focusNode2.Offset);
    }

    [Fact(DisplayName = "FocusNode descendantsAreFocusable disables focus for descendants.")]
    public void DescendantsAreFocusableDisablesFocusForDescendants()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent1 = new FocusNode(debugLabel: "Parent 1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "Parent 2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope);
        parent2Attachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent2);
        child1.RequestFocus();
        tester.Pump();

        Assert.Equal(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        Assert.True(scope.TraversalDescendants.Contains(child1));
        Assert.True(scope.TraversalDescendants.Contains(child2));

        parent2.DescendantsAreFocusable = false;
        // Node should still be focusable, even if descendants are not.
        parent2.RequestFocus();
        tester.Pump();
        Assert.True(parent2.HasPrimaryFocus);

        child2.RequestFocus();
        tester.Pump();
        Assert.NotEqual(child2, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(parent2, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(parent2, scope.FocusedChild);
        Assert.True(scope.TraversalDescendants.Contains(child1));
        Assert.False(scope.TraversalDescendants.Contains(child2));

        parent1.DescendantsAreFocusable = false;
        tester.Pump();
        Assert.NotEqual(child2, FocusManager.Instance.PrimaryFocus);
        Assert.NotEqual(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(parent2, scope.FocusedChild);
        Assert.False(scope.TraversalDescendants.Contains(child1));
        Assert.False(scope.TraversalDescendants.Contains(child2));
    }

    [Fact(DisplayName = "FocusNode descendantsAreTraversable disables traversal for descendants.")]
    public void DescendantsAreTraversableDisablesTraversalForDescendants()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent1 = new FocusNode(debugLabel: "Parent 1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "Parent 2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);

        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope);
        parent2Attachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent2);

        Assert.Equal((FocusNode[])[child1, parent1, child2, parent2], scope.TraversalDescendants);

        parent2.DescendantsAreTraversable = false;
        Assert.Equal((FocusNode[])[child1, parent1, parent2], scope.TraversalDescendants);

        parent1.DescendantsAreTraversable = false;
        Assert.Equal((FocusNode[])[parent1, parent2], scope.TraversalDescendants);

        parent1.DescendantsAreTraversable = true;
        parent2.DescendantsAreTraversable = true;
        scope.DescendantsAreTraversable = false;
        Assert.Equal((FocusNode[])[], scope.TraversalDescendants);
    }

    [Fact(DisplayName = "FocusNode canRequestFocus doesn't affect traversalChildren")]
    public void CanRequestFocusDoesntAffectTraversalChildren()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent1 = new FocusNode(debugLabel: "Parent 1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "Parent 2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope);
        parent2Attachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent2);
        child1.RequestFocus();
        tester.Pump();

        Assert.Equal(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        Assert.True(parent2.TraversalChildren.Contains(child2));
        Assert.True(scope.TraversalChildren.Contains(parent2));

        parent2.CanRequestFocus = false;
        tester.Pump();
        Assert.True(parent2.TraversalChildren.Contains(child2));
        Assert.False(scope.TraversalChildren.Contains(parent2));
    }

    [Theory(DisplayName = "FocusNode FocusManager ignores app lifecycle changes on Android and iOS.")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void FocusManagerIgnoresAppLifecycleChangesOnAndroidAndIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        void SetAppLifecycleState(AppLifecycleState state)
        {
            ByteData? message =
                new StringCodec().EncodeMessage($"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
            WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, _ => { });
        }

        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var focusNode = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => focusNode.Dispose());
        FocusAttachment focusNodeAttachment = focusNode.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        focusNodeAttachment.Reparent(parent: scope);
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        SetAppLifecycleState(AppLifecycleState.Paused);
        Assert.True(focusNode.HasPrimaryFocus);

        SetAppLifecycleState(AppLifecycleState.Resumed);
        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Theory(DisplayName = "FocusNode FocusManager responds to app lifecycle changes.")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void FocusManagerRespondsToAppLifecycleChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        void SetAppLifecycleState(AppLifecycleState state)
        {
            ByteData? message =
                new StringCodec().EncodeMessage($"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
            WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, _ => { });
        }

        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var focusNode = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => focusNode.Dispose());
        FocusAttachment focusNodeAttachment = focusNode.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        focusNodeAttachment.Reparent(parent: scope);
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        SetAppLifecycleState(AppLifecycleState.Paused);
        Assert.False(focusNode.HasPrimaryFocus);

        SetAppLifecycleState(AppLifecycleState.Resumed);
        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusNode Node is removed completely even if app is paused.")]
    public void NodeIsRemovedCompletelyEvenIfAppIsPaused()
    {
        using var tester = new FrameworkDartTester();
        void SetAppLifecycleState(AppLifecycleState state)
        {
            ByteData? message =
                new StringCodec().EncodeMessage($"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
            WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, _ => { });
        }

        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var focusNode = new FocusNode(debugLabel: "Focus Node");
        tester.AddTearDown(() => focusNode.Dispose());
        FocusAttachment focusNodeAttachment = focusNode.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        focusNodeAttachment.Reparent(parent: scope);
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        SetAppLifecycleState(AppLifecycleState.Paused);
        focusNodeAttachment.Detach();
        Assert.False(focusNode.HasPrimaryFocus);

        SetAppLifecycleState(AppLifecycleState.Resumed);
        Assert.False(focusNode.HasPrimaryFocus);
    }

    [Theory(DisplayName = "FocusNode Suspended focus is not restored on resume when another node claimed focus.")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void SuspendedFocusIsNotRestoredOnResumeWhenAnotherNodeClaimedFocus(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        void SetAppLifecycleState(AppLifecycleState state)
        {
            ByteData? message =
                new StringCodec().EncodeMessage($"AppLifecycleState.{state.ToString().ToLowerInvariant()}");
            WidgetsTestUtils.HandlePlatformMessage("flutter/lifecycle", message, _ => { });
        }

        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        scope.Attach(context).Reparent(parent: FocusManager.Instance.RootScope);
        var nodeA = new FocusNode(debugLabel: "A");
        tester.AddTearDown(() => nodeA.Dispose());
        nodeA.Attach(context).Reparent(parent: scope);
        var nodeB = new FocusNode(debugLabel: "B");
        tester.AddTearDown(() => nodeB.Dispose());
        nodeB.Attach(context).Reparent(parent: scope);

        nodeA.RequestFocus();
        tester.Pump();
        Assert.True(nodeA.HasPrimaryFocus);

        // App goes inactive: nodeA's focus is suspended and parked.
        SetAppLifecycleState(AppLifecycleState.Inactive);
        Assert.False(nodeA.HasPrimaryFocus);

        // Another node requests focus before the app resumes (e.g. a different
        // window/view was activated).
        nodeB.RequestFocus();

        // On resume, the suspended nodeA must not steal focus back from nodeB.
        SetAppLifecycleState(AppLifecycleState.Resumed);
        tester.Pump();
        Assert.True(nodeB.HasPrimaryFocus);
        Assert.False(nodeA.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Can setFirstFocus on a scope with no manager.")]
    public void CanSetFirstFocusOnAScopeWithNoManager()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        scope.Attach(context);
        var parent = new FocusScopeNode(debugLabel: "Parent");
        tester.AddTearDown(() => parent.Dispose());
        parent.Attach(context);
        var child1 = new FocusScopeNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusScopeNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        child2.Attach(context);
        scope.SetFirstFocus(parent);
        parent.SetFirstFocus(child1);
        parent.SetFirstFocus(child2);
        child1.RequestFocus();
        tester.Pump();
        Assert.False(scope.HasFocus);
        Assert.False(child1.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.Equal(parent, scope.FocusedChild);
        Assert.Equal(child1, parent.FocusedChild);
        child1Attachment.Detach();
        Assert.False(scope.HasFocus);
        Assert.Equal(parent, scope.FocusedChild);
    }

    [Fact(DisplayName = "FocusScopeNode Removing a node removes it from scope.")]
    public void RemovingANodeRemovesItFromScope()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode();
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent = new FocusNode();
        tester.AddTearDown(() => parent.Dispose());
        FocusAttachment parentAttachment = parent.Attach(context);
        var child1 = new FocusNode();
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode();
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parentAttachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent);
        child2Attachment.Reparent(parent: parent);
        child1.RequestFocus();
        tester.Pump();
        Assert.True(scope.HasFocus);
        Assert.True(child1.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        child1Attachment.Detach();
        Assert.False(scope.HasFocus);
        Assert.Null(scope.FocusedChild);
    }

    [Fact(DisplayName = "FocusScopeNode Can add children to scope and focus")]
    public void CanAddChildrenToScopeAndFocus()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode();
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent = new FocusNode();
        tester.AddTearDown(() => parent.Dispose());
        FocusAttachment parentAttachment = parent.Attach(context);
        var child1 = new FocusNode();
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode();
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parentAttachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent);
        child2Attachment.Reparent(parent: parent);
        Assert.Equal(parent, scope.Children.First());
        Assert.Equal(scope, parent.Parent);
        Assert.Equal(parent, child1.Parent);
        Assert.Equal(parent, child2.Parent);
        Assert.Equal(child1, parent.Children.First());
        Assert.Equal(child2, parent.Children.Last());
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child1, scope.FocusedChild);
        Assert.True(parent.HasFocus);
        Assert.False(parent.HasPrimaryFocus);
        Assert.True(child1.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.False(child2.HasFocus);
        Assert.False(child2.HasPrimaryFocus);
        child2.RequestFocus();
        tester.Pump();
        Assert.Equal(child2, scope.FocusedChild);
        Assert.True(parent.HasFocus);
        Assert.False(parent.HasPrimaryFocus);
        Assert.False(child1.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.True(child2.HasFocus);
        Assert.True(child2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode removing grandchildren from scope updates focusedChild")]
    public void RemovingGrandchildrenFromScopeUpdatesFocusedChild()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);

        // Sets up this focus node tree:
        //
        //  root
        //   |
        // scope1
        //   |
        // child1
        //   |
        // child2
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope2Attachment = scope1.Attach(context);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);

        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child2Attachment = child1.Attach(context);

        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child3Attachment = child2.Attach(context);

        child2Attachment.Reparent(parent: scope1);
        child3Attachment.Reparent(parent: child1);
        Assert.Equal(scope1, child1.Parent);
        Assert.Equal(child1, scope1.Children.First());
        child2.RequestFocus();
        tester.Pump();
        Assert.Equal(child2, scope1.FocusedChild);

        // Detach the middle child and make sure that the scope is updated so that
        // it no longer references child2 as the focused child.
        child2Attachment.Detach();
        Assert.Null(scope1.FocusedChild);
    }

    [Fact(DisplayName = "FocusScopeNode Requesting focus before adding to tree results in a request after adding")]
    public void RequestingFocusBeforeAddingToTreeResultsInARequestAfterAdding()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode();
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var child = new FocusNode();
        tester.AddTearDown(() => child.Dispose());
        child.RequestFocus();
        Assert.False(child.HasPrimaryFocus);
        // not attached yet.
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        tester.Pump();
        Assert.Null(scope.FocusedChild);
        Assert.False(child.HasPrimaryFocus);
        // not attached yet.
        FocusAttachment childAttachment = child.Attach(context);
        Assert.False(child.HasPrimaryFocus);
        // not parented yet.
        childAttachment.Reparent(parent: scope);
        tester.Pump();
        Assert.True(child.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Autofocus works.")]
    public void AutofocusWorks()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent = new FocusNode(debugLabel: "Parent");
        tester.AddTearDown(() => parent.Dispose());
        FocusAttachment parentAttachment = parent.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parentAttachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent);
        child2Attachment.Reparent(parent: parent);

        scope.Autofocus(child2);
        tester.Pump();

        Assert.Equal(child2, scope.FocusedChild);
        Assert.True(parent.HasFocus);
        Assert.False(child1.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.True(child2.HasFocus);
        Assert.True(child2.HasPrimaryFocus);
        child1.RequestFocus();
        scope.Autofocus(child2);

        tester.Pump();

        Assert.Equal(child1, scope.FocusedChild);
        Assert.True(parent.HasFocus);
        Assert.True(child1.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.False(child2.HasFocus);
        Assert.False(child2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Adding a focusedChild to a scope sets scope as focusedChild in parent scope")]
    public void AddingAFocusedChildToAScopeSetsScopeAsFocusedChildInParentScope()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode();
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode();
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var child1 = new FocusNode();
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode();
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: scope1);
        child1Attachment.Reparent(parent: scope1);
        child2Attachment.Reparent(parent: scope2);
        child2.RequestFocus();
        tester.Pump();
        Assert.Equal(child2, scope2.FocusedChild);
        Assert.Equal(scope2, scope1.FocusedChild);
        Assert.False(child1.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.True(child2.HasFocus);
        Assert.True(child2.HasPrimaryFocus);
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child2, scope2.FocusedChild);
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.True(child1.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.False(child2.HasFocus);
        Assert.False(child2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Can move node with focus without losing focus")]
    public void CanMoveNodeWithFocusWithoutLosingFocus()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent1 = new FocusNode(debugLabel: "Parent 1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "Parent 2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope);
        parent2Attachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        Assert.Equal(parent1, scope.Children.First());
        Assert.Equal(parent2, scope.Children.Last());
        Assert.Equal(scope, parent1.Parent);
        Assert.Equal(scope, parent2.Parent);
        Assert.Equal(parent1, child1.Parent);
        Assert.Equal(parent1, child2.Parent);
        Assert.Equal(child1, parent1.Children.First());
        Assert.Equal(child2, parent1.Children.Last());
        child1.RequestFocus();
        tester.Pump();
        child1Attachment.Reparent(parent: parent2);
        tester.Pump();

        Assert.Equal(child1, scope.FocusedChild);
        Assert.Equal(parent2, child1.Parent);
        Assert.Equal(parent1, child2.Parent);
        Assert.Equal(child2, parent1.Children.First());
        Assert.Equal(child1, parent2.Children.First());
    }

    [Fact(DisplayName = "FocusScopeNode FocusScopeNode.canRequestFocus affects descendantsAreFocusable")]
    public void FocusScopeNodeCanRequestFocusAffectsDescendantsAreFocusable()
    {
        var scope = new FocusScopeNode(debugLabel: "Scope");

        scope.DescendantsAreFocusable = false;
        Assert.False(scope.DescendantsAreFocusable);
        Assert.True(scope.CanRequestFocus);

        scope.DescendantsAreFocusable = true;
        Assert.True(scope.DescendantsAreFocusable);
        Assert.True(scope.CanRequestFocus);

        scope.CanRequestFocus = false;
        Assert.False(scope.DescendantsAreFocusable);
        Assert.False(scope.CanRequestFocus);

        scope.CanRequestFocus = true;
        Assert.True(scope.DescendantsAreFocusable);
        Assert.True(scope.CanRequestFocus);
    }

    [Fact(DisplayName = "FocusScopeNode canRequestFocus affects children.")]
    public void CanRequestFocusAffectsChildren()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent1 = new FocusNode(debugLabel: "Parent 1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "Parent 2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope);
        parent2Attachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child1.RequestFocus();
        tester.Pump();

        Assert.Equal(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        Assert.True(scope.TraversalDescendants.Contains(child1));
        Assert.True(scope.TraversalDescendants.Contains(child2));
        Assert.True(scope.TraversalChildren.Contains(parent1));
        Assert.True(parent1.TraversalChildren.Contains(child2));

        scope.CanRequestFocus = false;
        tester.Pump();
        child2.RequestFocus();
        tester.Pump();
        Assert.NotEqual(child2, FocusManager.Instance.PrimaryFocus);
        Assert.NotEqual(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        Assert.False(scope.TraversalDescendants.Contains(child1));
        Assert.False(scope.TraversalDescendants.Contains(child2));
        Assert.False(scope.TraversalChildren.Contains(parent1));
        Assert.False(parent1.TraversalChildren.Contains(child2));
    }

    [Fact(DisplayName = "FocusScopeNode skipTraversal doesn't affect children.")]
    public void SkipTraversalDoesntAffectChildren()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope = new FocusScopeNode(debugLabel: "Scope");
        tester.AddTearDown(() => scope.Dispose());
        FocusAttachment scopeAttachment = scope.Attach(context);
        var parent1 = new FocusNode(debugLabel: "Parent 1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "Parent 2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "Child 1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "Child 2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        scopeAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope);
        parent2Attachment.Reparent(parent: scope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child1.RequestFocus();
        tester.Pump();

        Assert.Equal(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        Assert.True(FocusManager.Instance.RootScope.TraversalDescendants.Contains(scope));
        Assert.True(scope.TraversalDescendants.Contains(child1));
        Assert.True(scope.TraversalDescendants.Contains(child2));

        scope.SkipTraversal = true;
        tester.Pump();
        Assert.Equal(child1, FocusManager.Instance.PrimaryFocus);
        Assert.Equal(child1, scope.FocusedChild);
        Assert.False(FocusManager.Instance.RootScope.TraversalDescendants.Contains(scope));
        Assert.True(scope.TraversalDescendants.Contains(child1));
        Assert.True(scope.TraversalDescendants.Contains(child2));
    }

    [Fact(DisplayName = "FocusScopeNode Can move node between scopes and lose scope focus")]
    public void CanMoveNodeBetweenScopesAndLoseScopeFocus()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        scope1.Attach(context);
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode(debugLabel: "child3");
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode(debugLabel: "child4");
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);

        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.False(parent2.Children.Contains(child1));

        child1Attachment.Reparent(parent: parent2);
        tester.Pump();
        Assert.Null(scope1.FocusedChild);
        Assert.True(parent2.Children.Contains(child1));
    }

    [Fact(DisplayName = "FocusScopeNode ancestors and descendants are computed and recomputed properly")]
    public void AncestorsAndDescendantsAreComputedAndRecomputedProperly()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode(debugLabel: "child3");
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode(debugLabel: "child4");
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);
        child4.RequestFocus();
        tester.Pump();
        FocusScopeNode rootScope = FocusManager.Instance.RootScope;
        List<FocusNode> preamble = [rootScope.Children.First().Children.First(), rootScope.Children.First()];
        Assert.Equal((FocusNode[])[parent2, scope2, FocusManager.Instance.RootScope], child4.Ancestors);
        Assert.Equal(
            (FocusNode[])[.. preamble, child1, child2, parent1, scope1, child3, child4, parent2, scope2],
            rootScope.Descendants);
        scope2Attachment.Reparent(parent: child2);
        tester.Pump();
        Assert.Equal((FocusNode[])[parent2, scope2, child2, parent1, scope1, rootScope], child4.Ancestors);
        Assert.Equal(
            (FocusNode[])[.. preamble, child1, child3, child4, parent2, scope2, child2, parent1, scope1],
            FocusManager.Instance.RootScope.Descendants);
    }

    [Fact(DisplayName = "FocusScopeNode Can move focus between scopes and keep focus")]
    public void CanMoveFocusBetweenScopesAndKeepFocus()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode();
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode();
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode();
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode();
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode();
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode();
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode();
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode();
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);
        child4.RequestFocus();
        tester.Pump();
        child1.RequestFocus();
        tester.Pump();
        Assert.False(child4.HasFocus);
        Assert.False(child4.HasPrimaryFocus);
        Assert.True(child1.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.True(scope1.HasFocus);
        Assert.False(scope1.HasPrimaryFocus);
        Assert.False(scope2.HasFocus);
        Assert.False(scope2.HasPrimaryFocus);
        Assert.True(parent1.HasFocus);
        Assert.False(parent2.HasFocus);
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child4, scope2.FocusedChild);
        scope2.RequestFocus();
        tester.Pump();
        Assert.True(child4.HasFocus);
        Assert.True(child4.HasPrimaryFocus);
        Assert.False(child1.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.False(scope1.HasFocus);
        Assert.False(scope1.HasPrimaryFocus);
        Assert.True(scope2.HasFocus);
        Assert.False(scope2.HasPrimaryFocus);
        Assert.False(parent1.HasFocus);
        Assert.True(parent2.HasFocus);
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child4, scope2.FocusedChild);
    }

    [Fact(DisplayName = "FocusScopeNode Unfocus with disposition previouslyFocusedChild works properly")]
    public void UnfocusWithDispositionPreviouslyFocusedChildWorksProperly()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        scope1.Attach(context);
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode(debugLabel: "child3");
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode(debugLabel: "child4");
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);

        // Build up a history.
        child4.RequestFocus();
        tester.Pump();
        child2.RequestFocus();
        tester.Pump();
        child3.RequestFocus();
        tester.Pump();
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);

        child1.Unfocus(disposition: UnfocusDisposition.PreviouslyFocusedChild);
        tester.Pump();
        Assert.Equal(child2, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.True(scope1.HasFocus);
        Assert.False(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.True(child2.HasPrimaryFocus);

        // Can re-focus child.
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.True(scope1.HasFocus);
        Assert.False(scope2.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.False(child3.HasPrimaryFocus);

        // The same thing happens when unfocusing a second time.
        child1.Unfocus(disposition: UnfocusDisposition.PreviouslyFocusedChild);
        tester.Pump();
        Assert.Equal(child2, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.True(scope1.HasFocus);
        Assert.False(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.True(child2.HasPrimaryFocus);

        // When the scope gets unfocused, then the sibling scope gets focus.
        child1.RequestFocus();
        tester.Pump();
        scope1.Unfocus(disposition: UnfocusDisposition.PreviouslyFocusedChild);
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.False(scope1.HasFocus);
        Assert.True(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.True(child3.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Unfocus with disposition scope works properly")]
    public void UnfocusWithDispositionScopeWorksProperly()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        scope1.Attach(context);
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode(debugLabel: "child3");
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode(debugLabel: "child4");
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);

        // Build up a history.
        child4.RequestFocus();
        tester.Pump();
        child2.RequestFocus();
        tester.Pump();
        child3.RequestFocus();
        tester.Pump();
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);

        child1.Unfocus();
        tester.Pump();
        // Focused child doesn't change.
        Assert.Null(scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        // Focus does change.
        Assert.True(scope1.HasPrimaryFocus);
        Assert.False(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.False(child2.HasPrimaryFocus);

        // Can re-focus child.
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.True(scope1.HasFocus);
        Assert.False(scope2.HasFocus);
        Assert.True(child1.HasPrimaryFocus);
        Assert.False(child3.HasPrimaryFocus);

        // The same thing happens when unfocusing a second time.
        child1.Unfocus();
        tester.Pump();
        Assert.Null(scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.True(scope1.HasPrimaryFocus);
        Assert.False(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.False(child2.HasPrimaryFocus);

        // When the scope gets unfocused, then its parent scope (the root scope)
        // gets focus, but it doesn't mess with the focused children.
        child1.RequestFocus();
        tester.Pump();
        scope1.Unfocus();
        tester.Pump();
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.False(scope1.HasFocus);
        Assert.False(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.False(child3.HasPrimaryFocus);
        Assert.True(FocusManager.Instance.RootScope.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Unfocus works properly when some nodes are unfocusable")]
    public void UnfocusWorksProperlyWhenSomeNodesAreUnfocusable()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        scope1.Attach(context);
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode(debugLabel: "child3");
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode(debugLabel: "child4");
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);

        // Build up a history.
        child4.RequestFocus();
        tester.Pump();
        child2.RequestFocus();
        tester.Pump();
        child3.RequestFocus();
        tester.Pump();
        child1.RequestFocus();
        tester.Pump();
        Assert.True(child1.HasPrimaryFocus);

        scope1.CanRequestFocus = false;
        tester.Pump();

        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.True(child3.HasPrimaryFocus);

        child1.Unfocus();
        tester.Pump();
        Assert.True(child3.HasPrimaryFocus);
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.False(scope1.HasPrimaryFocus);
        Assert.True(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.False(child2.HasPrimaryFocus);

        child1.Unfocus(disposition: UnfocusDisposition.PreviouslyFocusedChild);
        tester.Pump();
        Assert.True(child3.HasPrimaryFocus);
        Assert.Equal(child1, scope1.FocusedChild);
        Assert.Equal(child3, scope2.FocusedChild);
        Assert.False(scope1.HasPrimaryFocus);
        Assert.True(scope2.HasFocus);
        Assert.False(child1.HasPrimaryFocus);
        Assert.False(child2.HasPrimaryFocus);
    }

    [Fact(DisplayName =
        "FocusScopeNode Requesting focus on a scope works properly when some focusedChild nodes are unfocusable")]
    public void RequestingFocusOnAScopeWorksProperlyWhenSomeFocusedChildNodesAreUnfocusable()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        scope1.Attach(context);
        tester.AddTearDown(() => scope1.Dispose());
        FocusAttachment scope1Attachment = scope1.Attach(context);
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        FocusAttachment scope2Attachment = scope2.Attach(context);
        var parent1 = new FocusNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        var child3 = new FocusNode(debugLabel: "child3");
        tester.AddTearDown(() => child3.Dispose());
        FocusAttachment child3Attachment = child3.Attach(context);
        var child4 = new FocusNode(debugLabel: "child4");
        tester.AddTearDown(() => child4.Dispose());
        FocusAttachment child4Attachment = child4.Attach(context);
        scope1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        scope2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: scope1);
        parent2Attachment.Reparent(parent: scope2);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent1);
        child3Attachment.Reparent(parent: parent2);
        child4Attachment.Reparent(parent: parent2);

        // Build up a history.
        child4.RequestFocus();
        tester.Pump();
        child2.RequestFocus();
        tester.Pump();
        child3.RequestFocus();
        tester.Pump();
        child1.RequestFocus();
        tester.Pump();
        Assert.True(child1.HasPrimaryFocus);

        child1.CanRequestFocus = false;
        child3.CanRequestFocus = false;
        tester.Pump();
        scope1.RequestFocus();
        tester.Pump();

        Assert.Equal(child2, scope1.FocusedChild);
        Assert.True(child2.HasPrimaryFocus);

        scope2.RequestFocus();
        tester.Pump();

        Assert.Equal(child4, scope2.FocusedChild);
        Assert.True(child4.HasPrimaryFocus);
    }

    [Fact(DisplayName = "FocusScopeNode Scopes can be focused without sending focus to descendants.")]
    public void ScopesCanBeFocusedWithoutSendingFocusToDescendants()
    {
        using var tester = new FrameworkDartTester();
        var scopeNode = new FocusScopeNode(debugLabel: "Scope1");
        tester.AddTearDown(() => scopeNode.Dispose());
        var childFocusNode = new FocusNode(debugLabel: "Child1");
        tester.AddTearDown(() => childFocusNode.Dispose());
        tester.PumpWidget(FocusScope.WithExternalFocusNode(
            focusScopeNode: scopeNode,
            child: new Focus(
                debugLabel: "Parent1",
                child: new FocusScope(
                    debugLabel: "Scope2",
                    child: Focus.WithExternalFocusNode(focusNode: childFocusNode, child: new SizedBox())))));

        childFocusNode.RequestFocus();
        tester.Pump();
        Assert.True(scopeNode.HasFocus);
        Assert.True(childFocusNode.HasPrimaryFocus);

        scopeNode.RequestScopeFocus();
        tester.Pump();
        Assert.True(scopeNode.HasPrimaryFocus);
        Assert.False(childFocusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Autofocus works when the previous focused node is detached")]
    public void WorksWhenThePreviousFocusedNodeIsDetached()
    {
        using var tester = new FrameworkDartTester();
        var node1 = new FocusNode();
        tester.AddTearDown(() => node1.Dispose());
        var node2 = new FocusNode();
        tester.AddTearDown(() => node2.Dispose());

        tester.PumpWidget(new FocusScope(child: new Focus(
            autofocus: true,
            focusNode: node1,
            child: new Placeholder())));
        tester.Pump();
        Assert.True(node1.HasPrimaryFocus);

        tester.PumpWidget(new FocusScope(child: new SizedBox(child: new Focus(
            autofocus: true,
            focusNode: node2,
            child: new Placeholder()))));
        tester.Pump();
        Assert.True(node2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Autofocus node detached before autofocus is applied")]
    public void NodeDetachedBeforeAutofocusIsApplied()
    {
        using var tester = new FrameworkDartTester();
        var scopeNode = new FocusScopeNode();
        tester.AddTearDown(() => scopeNode.Dispose());
        var node1 = new FocusNode();
        tester.AddTearDown(() => node1.Dispose());

        tester.PumpWidget(new FocusScope(
            focusScopeNode: scopeNode,
            child: new Focus(autofocus: true, focusNode: node1, child: new Placeholder())));
        tester.PumpWidget(new FocusScope(focusScopeNode: scopeNode, child: new Focus(child: new Placeholder())));

        tester.Pump();
        Assert.False(node1.HasPrimaryFocus);
        Assert.True(scopeNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Autofocus autofocus the first candidate")]
    public void AutofocusTheFirstCandidate()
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
            child: new Column(
                children:
                [
                    new Focus(autofocus: true, focusNode: node1, child: new SizedBox()),
                    new Focus(autofocus: true, focusNode: node2, child: new SizedBox()),
                    new Focus(autofocus: true, focusNode: node3, child: new SizedBox()),
                ])));

        Assert.True(node1.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Autofocus Autofocus works with global key reparenting")]
    public void AutofocusWorksWithGlobalKeyReparenting()
    {
        using var tester = new FrameworkDartTester();
        var node = new FocusNode();
        tester.AddTearDown(() => node.Dispose());
        var scope1 = new FocusScopeNode(debugLabel: "scope1");
        tester.AddTearDown(() => scope1.Dispose());
        var scope2 = new FocusScopeNode(debugLabel: "scope2");
        tester.AddTearDown(() => scope2.Dispose());
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new FocusScope(
                        focusScopeNode: scope1,
                        child: new Focus(key: key, focusNode: node, child: new SizedBox())),
                    new FocusScope(focusScopeNode: scope2, child: new SizedBox()),
                ])));

        // _applyFocusChange will be called before persistentCallbacks,
        // guaranteeing the focus changes are applied before the BuildContext
        // `node` attaches to gets reparented.
        scope1.Autofocus(node);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new FocusScope(focusScopeNode: scope1, child: new SizedBox()),
                    new FocusScope(
                        focusScopeNode: scope2,
                        child: new Focus(key: key, focusNode: node, child: new SizedBox())),
                ])));

        Assert.True(node.HasPrimaryFocus);
        Assert.True(scope2.HasFocus);
    }

    [Fact(DisplayName = "Doesn't lose focused child when reparenting if the nearestScope doesn't change.")]
    public void DoesntLoseFocusedChildWhenReparentingIfTheNearestScopeDoesntChange()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var parent1 = new FocusScopeNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        var parent2 = new FocusScopeNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        parent1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: child1);
        parent1.Autofocus(child2);
        tester.Pump();
        parent2Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent2.RequestFocus();
        tester.Pump();
        Assert.Equal(child2, parent1.FocusedChild);
        child2Attachment.Reparent(parent: parent1);
        Assert.Equal(child2, parent1.FocusedChild);
        parent1.RequestFocus();
        tester.Pump();
        Assert.Equal(child2, parent1.FocusedChild);
    }

    [Fact(DisplayName = "Ancestors get notified exactly as often as needed if focused child changes focus.")]
    public void AncestorsGetNotifiedExactlyAsOftenAsNeededIfFocusedChildChangesFocus()
    {
        using var tester = new FrameworkDartTester();
        bool topFocus = false;
        bool parent1Focus = false;
        bool parent2Focus = false;
        bool child1Focus = false;
        bool child2Focus = false;
        int topNotify = 0;
        int parent1Notify = 0;
        int parent2Notify = 0;
        int child1Notify = 0;
        int child2Notify = 0;
        void Clear()
        {
            topFocus = false;
            parent1Focus = false;
            parent2Focus = false;
            child1Focus = false;
            child2Focus = false;
            topNotify = 0;
            parent1Notify = 0;
            parent2Notify = 0;
            child1Notify = 0;
            child2Notify = 0;
        }

        BuildContext context = SetupWidget(tester);
        var top = new FocusScopeNode(debugLabel: "top");
        tester.AddTearDown(() => top.Dispose());
        FocusAttachment topAttachment = top.Attach(context);
        var parent1 = new FocusScopeNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var parent2 = new FocusScopeNode(debugLabel: "parent2");
        tester.AddTearDown(() => parent2.Dispose());
        FocusAttachment parent2Attachment = parent2.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        topAttachment.Reparent(parent: FocusManager.Instance.RootScope);
        parent1Attachment.Reparent(parent: top);
        parent2Attachment.Reparent(parent: top);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: parent2);
        top.AddListener(() =>
        {
            topNotify++;
            topFocus = top.HasFocus;
        });
        parent1.AddListener(() =>
        {
            parent1Notify++;
            parent1Focus = parent1.HasFocus;
        });
        parent2.AddListener(() =>
        {
            parent2Notify++;
            parent2Focus = parent2.HasFocus;
        });
        child1.AddListener(() =>
        {
            child1Notify++;
            child1Focus = child1.HasFocus;
        });
        child2.AddListener(() =>
        {
            child2Notify++;
            child2Focus = child2.HasFocus;
        });
        child1.RequestFocus();
        tester.Pump();
        Assert.True(topFocus);
        Assert.True(parent1Focus);
        Assert.True(child1Focus);
        Assert.False(parent2Focus);
        Assert.False(child2Focus);
        Assert.Equal(1, topNotify);
        Assert.Equal(1, parent1Notify);
        Assert.Equal(1, child1Notify);
        Assert.Equal(0, parent2Notify);
        Assert.Equal(0, child2Notify);

        Clear();
        child1.Unfocus();
        tester.Pump();
        Assert.False(topFocus);
        Assert.True(parent1Focus);
        Assert.False(child1Focus);
        Assert.False(parent2Focus);
        Assert.False(child2Focus);
        Assert.Equal(0, topNotify);
        Assert.Equal(1, parent1Notify);
        Assert.Equal(1, child1Notify);
        Assert.Equal(0, parent2Notify);
        Assert.Equal(0, child2Notify);

        Clear();
        child1.RequestFocus();
        tester.Pump();
        Assert.False(topFocus);
        Assert.True(parent1Focus);
        Assert.True(child1Focus);
        Assert.False(parent2Focus);
        Assert.False(child2Focus);
        Assert.Equal(0, topNotify);
        Assert.Equal(1, parent1Notify);
        Assert.Equal(1, child1Notify);
        Assert.Equal(0, parent2Notify);
        Assert.Equal(0, child2Notify);

        Clear();
        child2.RequestFocus();
        tester.Pump();
        Assert.False(topFocus);
        Assert.False(parent1Focus);
        Assert.False(child1Focus);
        Assert.True(parent2Focus);
        Assert.True(child2Focus);
        Assert.Equal(0, topNotify);
        Assert.Equal(1, parent1Notify);
        Assert.Equal(1, child1Notify);
        Assert.Equal(1, parent2Notify);
        Assert.Equal(1, child2Notify);

        // Changing the focus back before the pump shouldn't cause notifications.
        Clear();
        child1.RequestFocus();
        child2.RequestFocus();
        tester.Pump();
        Assert.False(topFocus);
        Assert.False(parent1Focus);
        Assert.False(child1Focus);
        Assert.False(parent2Focus);
        Assert.False(child2Focus);
        Assert.Equal(0, topNotify);
        Assert.Equal(0, parent1Notify);
        Assert.Equal(0, child1Notify);
        Assert.Equal(0, parent2Notify);
        Assert.Equal(0, child2Notify);
    }

    [Fact(DisplayName = "Focus changes notify listeners.")]
    public void FocusChangesNotifyListeners()
    {
        using var tester = new FrameworkDartTester();
        BuildContext context = SetupWidget(tester);
        var parent1 = new FocusScopeNode(debugLabel: "parent1");
        tester.AddTearDown(() => parent1.Dispose());
        FocusAttachment parent1Attachment = parent1.Attach(context);
        var child1 = new FocusNode(debugLabel: "child1");
        tester.AddTearDown(() => child1.Dispose());
        FocusAttachment child1Attachment = child1.Attach(context);
        var child2 = new FocusNode(debugLabel: "child2");
        tester.AddTearDown(() => child2.Dispose());
        FocusAttachment child2Attachment = child2.Attach(context);
        parent1Attachment.Reparent(parent: FocusManager.Instance.RootScope);
        child1Attachment.Reparent(parent: parent1);
        child2Attachment.Reparent(parent: child1);

        int notifyCount = 0;
        void HandleFocusChange()
        {
            notifyCount++;
        }

        FocusManager.Instance.AddListener(HandleFocusChange);

        parent1.Autofocus(child2);
        Assert.Equal(0, notifyCount);
        tester.Pump();
        Assert.Equal(1, notifyCount);
        notifyCount = 0;

        child1.RequestFocus();
        child2.RequestFocus();
        child1.RequestFocus();
        tester.Pump();
        Assert.Equal(1, notifyCount);
        notifyCount = 0;

        child2.RequestFocus();
        tester.Pump();
        Assert.Equal(1, notifyCount);
        notifyCount = 0;

        child2.Unfocus();
        tester.Pump();
        Assert.Equal(1, notifyCount);
        notifyCount = 0;

        FocusManager.Instance.RemoveListener(HandleFocusChange);
    }

    [DebugOnlyFact(DisplayName = "X dispatches object creation in constructor")]
    public void XDispatchesObjectCreationInConstructor()
    {
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<FocusManager>(() => new FocusManager().Dispose()));
    }

    [DebugOnlyFact(DisplayName = "X dispatches object creation in constructor")]
    public void XDispatchesObjectCreationInConstructor2()
    {
        Assert.Equal(["Created", "Disposed"], DartTestUtils.MemoryEvents<FocusNode>(() => new FocusNode().Dispose()));
    }

    [Fact(DisplayName = "FocusManager notifies listeners when a widget loses focus because it was removed.")]
    public void FocusManagerNotifiesListenersWhenAWidgetLosesFocusBecauseItWasRemoved()
    {
        using var tester = new FrameworkDartTester();
        var nodeA = new FocusNode(debugLabel: "a");
        tester.AddTearDown(() => nodeA.Dispose());
        var nodeB = new FocusNode(debugLabel: "b");
        tester.AddTearDown(() => nodeB.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Column(
                children:
                [
                    new Focus(focusNode: nodeA, child: new Text("a")),
                    new Focus(focusNode: nodeB, child: new Text("b")),
                ])));
        int notifyCount = 0;
        void HandleFocusChange()
        {
            notifyCount++;
        }

        FocusManager.Instance.AddListener(HandleFocusChange);
        tester.AddTearDown(() => FocusManager.Instance.RemoveListener(HandleFocusChange));

        nodeA.RequestFocus();
        tester.Pump();
        Assert.True(nodeA.HasPrimaryFocus);
        Assert.Equal(1, notifyCount);
        notifyCount = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Column(children: [new Focus(focusNode: nodeB, child: new Text("b"))])));

        tester.Pump();
        Assert.False(nodeA.HasPrimaryFocus);
        Assert.False(nodeB.HasPrimaryFocus);
        Assert.Equal(1, notifyCount);
        notifyCount = 0;
    }

    private sealed class LoggingTestFocusNode : FocusNode
    {
        public LoggingTestFocusNode(string? debugLabel = null) : base(debugLabel: debugLabel)
        {
        }

        public override string ToString(DiagnosticLevel minLevel = DiagnosticLevel.Debug)
        {
            throw new InvalidOperationException("Shouldn't call toString here");
        }

        public override string ToStringDeep(
            string prefixLineOne = "",
            string? prefixOtherLines = null,
            DiagnosticLevel minLevel = DiagnosticLevel.Debug,
            int wrapWidth = 65)
        {
            throw new InvalidOperationException("Shouldn't call toStringDeep here");
        }
    }
}
