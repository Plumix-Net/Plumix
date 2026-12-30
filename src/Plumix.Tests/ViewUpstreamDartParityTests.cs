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

// Dart parity source: flutter/packages/flutter/test/widgets/view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ViewUpstreamDartParityTests : UpstreamDartTestBase
{
    [Theory(DisplayName = "ViewFocusEvent direction decides whether the focused child is kept")]
    [InlineData(ViewFocusDirection.Undefined, "b")]
    [InlineData(ViewFocusDirection.Forward, "a")]
    public void ViewFocusEventDirectionDecidesTheFocusedChild(ViewFocusDirection direction, string focused)
    {
        using FrameworkDartTester tester = CreateTester();
        var nodeA = new FocusNode(debugLabel: "a");
        var nodeB = new FocusNode(debugLabel: "b");
        AddTearDown(nodeA.Dispose);
        AddTearDown(nodeB.Dispose);
        FlutterView view = null!;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Focus(focusNode: nodeA, child: new Text("a")),
                    new Focus(focusNode: nodeB, child: new Text("b")),
                    new Builder(builder: context =>
                    {
                        view = View.Of(context);
                        return SizedBox.Shrink();
                    }),
                ])));

        // Focus leaves the view, which parks it on the root scope.
        tester.PlatformDispatcher.OnViewFocusChange(new ViewFocusEvent(
            viewId: view.ViewId,
            state: ViewFocusState.Unfocused,
            direction: ViewFocusDirection.Undefined));
        tester.Pump();
        Assert.True(FocusManager.Instance.RootScope.HasPrimaryFocus);

        // A screen reader focuses the control and the view in the same frame.
        nodeB.RequestFocus();
        tester.PlatformDispatcher.OnViewFocusChange(new ViewFocusEvent(
            viewId: view.ViewId,
            state: ViewFocusState.Focused,
            direction: direction));
        tester.Pump();

        Assert.Equal(focused == "a", nodeA.HasPrimaryFocus);
        Assert.Equal(focused == "b", nodeB.HasPrimaryFocus);
    }

    private Color _green = new Color(0xff00ff00);

    [Fact(DisplayName = "Widgets running with pumpWidget can find View")]
    public void WidgetsRunningWithPumpWidgetCanFindView()
    {
        using FrameworkDartTester tester = CreateTester();
        FlutterView? view = null;
        FlutterView? viewMaybeOf = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            view = View.Of(context);
            viewMaybeOf = View.MaybeOf(context);
            return new Container();
        }));

        Assert.NotNull(view);
        Assert.IsAssignableFrom<FlutterView>(view);
        Assert.NotNull(viewMaybeOf);
        Assert.IsAssignableFrom<FlutterView>(viewMaybeOf);
    }

    [DebugOnlyFact(DisplayName = "cannot find View behind a LookupBoundary")]
    public void CannotFindViewBehindALookupBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new LookupBoundary(child: new Container()));

        BuildContext context = tester.Element(Find.ByType<Container>());

        Assert.Null(View.MaybeOf(context));
        FlutterError error1 = Assert.ThrowsAny<FlutterError>(() => View.Of(context));
        Assert.Contains(
            "The context provided to View.of() does have a View widget ancestor, but it is hidden by a LookupBoundary.",
            error1.Message);
    }

    [Fact(DisplayName = "child of view finds view, parentPipelineOwner, mediaQuery")]
    public void ChildOfViewFindsViewParentPipelineOwnerMediaQuery()
    {
        using FrameworkDartTester tester = CreateTester();
        FlutterView? outsideView = null;
        FlutterView? insideView = null;
        PipelineOwner? outsideParent = null;
        PipelineOwner? insideParent = null;

        tester.PumpWidget(
            new Builder(builder: context =>
            {
                outsideView = View.MaybeOf(context);
                outsideParent = View.PipelineOwnerOf(context);
                return new View(
                    view: tester.View,
                    child: new Builder(builder: context =>
                    {
                        insideView = View.MaybeOf(context);
                        insideParent = View.PipelineOwnerOf(context);
                        return new SizedBox();
                    }));
            }),
            wrapWithView: false);
        Assert.Null(outsideView);
        Assert.Equal(tester.View, insideView);

        Assert.NotNull(outsideParent);
        Assert.NotNull(insideParent);
        Assert.NotEqual(insideParent, outsideParent);

        Assert.Equal(RendererBinding.Instance.RootPipelineOwner, outsideParent);
        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByType<SizedBox>()).Owner, insideParent);

        List<PipelineOwner> pipelineOwners = [];
        RendererBinding.Instance.RootPipelineOwner.VisitChildren(child => pipelineOwners.Add(child));
        Assert.Equal(insideParent, pipelineOwners.Single());
    }

    [DebugOnlyFact(DisplayName = "cannot have multiple views with same FlutterView")]
    public void CannotHaveMultipleViewsWithSameFlutterView()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new ViewCollection(
                views:
                [
                    new View(view: tester.View, child: new SizedBox()),
                    new View(view: tester.View, child: new SizedBox()),
                ]),
            wrapWithView: false);

        FlutterError actual2 = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.Contains("Multiple widgets used the same GlobalKey", actual2.Message);
    }

    [Fact(DisplayName = "ViewAnchor layout order")]
    public void ViewAnchorLayoutOrder()
    {
        using FrameworkDartTester tester = CreateTester();
        Finder FindSpyWidget(int label)
        {
            return Find.ByWidgetPredicate(w => w is SpyRenderWidget && ((SpyRenderWidget)w).Label == label);
        }

        List<string> log = [];
        tester.PumpWidget(new SpyRenderWidget(
            label: 1,
            log: log,
            child: new ViewAnchor(
                view: new View(view: new FakeView(tester.View), child: new SpyRenderWidget(label: 2, log: log)),
                child: new SpyRenderWidget(label: 3, log: log))));
        log.Clear();
        tester.RenderObject<RenderObject>(FindSpyWidget(3)).MarkNeedsLayout();
        tester.RenderObject<RenderObject>(FindSpyWidget(2)).MarkNeedsLayout();
        tester.RenderObject<RenderObject>(FindSpyWidget(1)).MarkNeedsLayout();
        tester.Pump();
        Assert.Equal((string[])["layout 1", "layout 3", "layout 2"], log);
    }

    [Fact(DisplayName = "attaches itself correctly")]
    public void AttachesItselfCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        Key viewKey = new UniqueKey();
        PipelineOwner parentPipelineOwner = null!;
        tester.PumpWidget(new ViewAnchor(
            view: new Builder(builder: context =>
            {
                parentPipelineOwner = View.PipelineOwnerOf(context);
                return new View(key: viewKey, view: new FakeView(tester.View), child: new SizedBox());
            }),
            child: new ColoredBox(color: _green)));

        Assert.NotEqual(RendererBinding.Instance.RootPipelineOwner, parentPipelineOwner);

        RenderView rawView = tester.RenderObject<RenderView>(Find.ByKey(viewKey));
        Assert.Contains(rawView, RendererBinding.Instance.RenderViews);

        List<PipelineOwner> children = [];
        parentPipelineOwner.VisitChildren(child => children.Add(child));
        PipelineOwner rawViewOwner = rawView.Owner!;
        Assert.Contains(rawViewOwner, children);

        // Remove that View from the tree.
        tester.PumpWidget(new ViewAnchor(child: new ColoredBox(color: _green)));

        Assert.Null(rawView.Owner);
        Assert.DoesNotContain(rawView, RendererBinding.Instance.RenderViews);
        children.Clear();
        parentPipelineOwner.VisitChildren(child => children.Add(child));
        Assert.DoesNotContain(rawViewOwner, children);
    }

    [Fact(DisplayName = "ViewFocusEvents cause unfocusing and refocusing")]
    public void ViewFocusEventsCauseUnfocusingAndRefocusing()
    {
        using FrameworkDartTester tester = CreateTester();
        FlutterView view = null!;
        FocusNode focusNode = null!;
        tester.PumpWidget(new Focus(child: new Builder(builder: context =>
        {
            view = View.Of(context);
            focusNode = Focus.Of(context);
            return new Container();
        })));

        var unfocusEvent = new ViewFocusEvent(
            viewId: view.ViewId,
            state: ViewFocusState.Unfocused,
            direction: ViewFocusDirection.Forward);

        var focusEvent = new ViewFocusEvent(
            viewId: view.ViewId,
            state: ViewFocusState.Focused,
            direction: ViewFocusDirection.Backward);

        focusNode.RequestFocus();
        tester.Pump();

        Assert.True(focusNode.HasPrimaryFocus);
        Assert.False(FocusManager.Instance.RootScope.HasPrimaryFocus);

        tester.PlatformDispatcher.OnViewFocusChange(unfocusEvent);
        tester.Pump();

        Assert.False(focusNode.HasPrimaryFocus);
        Assert.True(FocusManager.Instance.RootScope.HasPrimaryFocus);

        tester.PlatformDispatcher.OnViewFocusChange(focusEvent);
        tester.Pump();

        Assert.True(focusNode.HasPrimaryFocus);
        Assert.False(FocusManager.Instance.RootScope.HasPrimaryFocus);
    }

    [Fact(DisplayName = "View notifies engine that a view should have focus when a widget focus change occurs.")]
    public void ViewNotifiesEngineThatAViewShouldHaveFocusWhenAWidgetFocusChangeOccurs()
    {
        using FrameworkDartTester tester = CreateTester();
        var nodeA = new FocusNode(debugLabel: "a");

        FlutterView? view = null;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Column(
                children:
                [
                    new Focus(focusNode: nodeA, child: new Text("a")),
                    new Builder(builder: context =>
                    {
                        view = View.Of(context);
                        return SizedBox.Shrink();
                    }),
                ])));
        int notifyCount = 0;
        void HandleFocusChange()
        {
            notifyCount++;
        }

        WidgetsBinding.Instance.FocusManager.AddListener(HandleFocusChange);
        AddTearDown(() => WidgetsBinding.Instance.FocusManager.RemoveListener(HandleFocusChange));
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        nodeA.RequestFocus();
        tester.Pump();
        List<ViewFocusEvent> events = tester.Binding.PlatformDispatcher.TestFocusEvents;
        Assert.Equal(1, events.Count);
        Assert.Equal(view?.ViewId, events[^1].ViewId);
        Assert.Equal(ViewFocusDirection.Forward, events[^1].Direction);
        Assert.Equal(ViewFocusState.Focused, events[^1].State);
        Assert.True(nodeA.HasPrimaryFocus);
        Assert.Equal(1, notifyCount);
        notifyCount = 0;
    }

    [Fact(DisplayName = "Switching focus between views yields the correct events.")]
    public void SwitchingFocusBetweenViewsYieldsTheCorrectEvents()
    {
        using FrameworkDartTester tester = CreateTester();
        var nodeA = new FocusNode(debugLabel: "a");

        FlutterView? view = null;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Column(
                children:
                [
                    new Focus(focusNode: nodeA, child: new Text("a")),
                    new Builder(builder: context =>
                    {
                        view = View.Of(context);
                        return SizedBox.Shrink();
                    }),
                ])));
        int notifyCount = 0;
        void HandleFocusChange()
        {
            notifyCount++;
        }

        WidgetsBinding.Instance.FocusManager.AddListener(HandleFocusChange);
        AddTearDown(() => WidgetsBinding.Instance.FocusManager.RemoveListener(HandleFocusChange));
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        // Focus and make sure engine is notified.
        nodeA.RequestFocus();
        tester.Pump();
        List<ViewFocusEvent> events = tester.Binding.PlatformDispatcher.TestFocusEvents;
        Assert.Equal(1, events.Count);
        Assert.Equal(view?.ViewId, events[^1].ViewId);
        Assert.Equal(ViewFocusDirection.Forward, events[^1].Direction);
        Assert.Equal(ViewFocusState.Focused, events[^1].State);
        Assert.True(nodeA.HasPrimaryFocus);
        Assert.Equal(1, notifyCount);
        notifyCount = 0;
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        // Unfocus all views.
        tester.Binding.PlatformDispatcher.OnViewFocusChange(new ViewFocusEvent(
            viewId: view!.ViewId,
            state: ViewFocusState.Unfocused,
            direction: ViewFocusDirection.Forward));
        tester.Pump();
        Assert.False(nodeA.HasFocus);
        Assert.Empty(tester.Binding.PlatformDispatcher.TestFocusEvents);
        Assert.Equal(1, notifyCount);
        notifyCount = 0;
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        // Focus another view.
        tester.Binding.PlatformDispatcher.OnViewFocusChange(new ViewFocusEvent(
            viewId: 100,
            state: ViewFocusState.Focused,
            direction: ViewFocusDirection.Forward));

        // Focusing another view should unfocus this node without notifying the
        // engine to unfocus.
        tester.Pump();
        Assert.False(nodeA.HasFocus);
        Assert.Empty(tester.Binding.PlatformDispatcher.TestFocusEvents);
        Assert.Equal(0, notifyCount);
        notifyCount = 0;
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        // Re-focusing the node should notify the engine that this view is focused.
        nodeA.RequestFocus();
        tester.Pump();
        Assert.True(nodeA.HasPrimaryFocus);
        events = tester.Binding.PlatformDispatcher.TestFocusEvents;
        Assert.Equal(1, events.Count);
        Assert.Equal(view?.ViewId, events[^1].ViewId);
        Assert.Equal(ViewFocusDirection.Forward, events[^1].Direction);
        Assert.Equal(ViewFocusState.Focused, events[^1].State);
        Assert.Equal(1, notifyCount);
        notifyCount = 0;
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();
    }

    [Fact(DisplayName = "A view does not request focus when a nested child view is focused")]
    public void AViewDoesNotRequestFocusWhenANestedChildViewIsFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/187436.
        // The child view's focus scope is nested under the surrounding view's scope
        // (e.g. a child window rendered through a ViewAnchor). Focusing a node in
        // the child view must not make the surrounding view request native focus,
        // which on Win32 would pull the surrounding window back to the front.
        var childNode = new FocusNode(debugLabel: "child");

        var childFlutterView = new FakeView(tester.View);

        FlutterView? parentView = null;
        tester.PumpWidget(new Builder(builder: context =>
        {
            parentView = View.Of(context);
            return new ViewAnchor(
                view: new View(view: childFlutterView, child: new Focus(focusNode: childNode, child: new SizedBox())),
                child: new SizedBox());
        }));
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        childNode.RequestFocus();
        tester.Pump();

        Assert.True(childNode.HasPrimaryFocus);
        List<ViewFocusEvent> events = tester.Binding.PlatformDispatcher.TestFocusEvents;
        // Only the child view is asked to take focus; the surrounding view must not
        // request focus.
        Assert.All(events, @event => Assert.Equal(childFlutterView.ViewId, @event.ViewId));
        Assert.DoesNotContain(parentView!.ViewId, events.Select(@event => @event.ViewId));
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();
    }

    [Fact(DisplayName = "Moving focus from a nested child view to the parent view requests focus for the parent view")]
    public void MovingFocusFromANestedChildViewToTheParentViewRequestsFocusForTheParentView()
    {
        using FrameworkDartTester tester = CreateTester();
        var parentNode = new FocusNode(debugLabel: "parent");
        var childNode = new FocusNode(debugLabel: "child");

        var childFlutterView = new FakeView(tester.View);
        FlutterView parentFlutterView = tester.View;

        tester.PumpWidget(new ViewAnchor(
            view: new View(view: childFlutterView, child: new Focus(focusNode: childNode, child: new SizedBox())),
            child: new Focus(focusNode: parentNode, child: new SizedBox())));

        // Focus a node in the nested child view first.
        childNode.RequestFocus();
        tester.Pump();
        Assert.True(childNode.HasPrimaryFocus);
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();

        // Move focus to a node in the parent view: the parent view must be asked to
        // take focus.
        parentNode.RequestFocus();
        tester.Pump();
        Assert.True(parentNode.HasPrimaryFocus);
        List<ViewFocusEvent> events = tester.Binding.PlatformDispatcher.TestFocusEvents;
        Assert.Contains(parentFlutterView.ViewId, events.Select(@event => @event.ViewId));
        Assert.DoesNotContain(childFlutterView.ViewId, events.Select(@event => @event.ViewId));
        tester.Binding.PlatformDispatcher.ResetFocusedViewTestValues();
    }

    private sealed class SpyRenderWidget : SizedBox
    {
        public int Label { get; }

        public List<string> Log { get; }

        public SpyRenderWidget(int label, List<string> log, Key? key = null, Widget? child = null) : base(key: key,
            child: child)
        {
            Label = label;
            Log = log;
        }

        public override RenderSpy CreateRenderObject(BuildContext context)
        {
            return new RenderSpy(additionalConstraints: BoxConstraints.Unbounded, label: Label, log: Log);
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderSpy)renderObject).Label = Label;
            ((RenderSpy)renderObject).Log = Log;
        }
    }

    private sealed class RenderSpy : RenderConstrainedBox
    {
        public int Label { get; set; }

        public List<string> Log { get; set; }

        public RenderSpy(BoxConstraints additionalConstraints, int label,
            List<string> log) : base(additionalConstraints: additionalConstraints)
        {
            Label = label;
            Log = log;
        }

        protected override void PerformLayout()
        {
            Log.Add($"layout {Label}");
            base.PerformLayout();
        }
    }
}
