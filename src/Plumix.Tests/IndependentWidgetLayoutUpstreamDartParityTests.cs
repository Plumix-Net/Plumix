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

// Dart parity source: flutter/packages/flutter/test/widgets/independent_widget_layout_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IndependentWidgetLayoutUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RenderObjectToWidgetAdapter.attachToRenderTree does not schedule frame")]
    public void RenderObjectToWidgetAdapterAttachToRenderTreeDoesNotScheduleFrame()
    {
        using FrameworkDartTester tester = CreateTester();
        // Dart counts PlatformDispatcher.scheduleFrame calls; the scheduler makes one whenever it has no frame yet.
        Assert.False(SchedulerBinding.Instance.HasScheduledFrame);
        var tree = new OffscreenWidgetTree(tester.View);
        tree.PumpWidget(SizedBox.Shrink());
        Assert.False(SchedulerBinding.Instance.HasScheduledFrame);
    }

    [Fact(DisplayName = "no crosstalk between widget build owners")]
    public void NoCrosstalkBetweenWidgetBuildOwners()
    {
        using FrameworkDartTester tester = CreateTester();
        var trigger1 = new Trigger();
        var counter1 = new Counter();
        var trigger2 = new Trigger();
        var counter2 = new Counter();
        var tree = new OffscreenWidgetTree(tester.View);
        // Both counts should start at zero
        Assert.Equal(0, counter1.Count);
        Assert.Equal(0, counter2.Count);
        // Lay out the "onscreen" in the default test binding
        tester.PumpWidget(new TriggerableWidget(trigger: trigger1, counter: counter1));
        // Only the "onscreen" widget should have built
        Assert.Equal(1, counter1.Count);
        Assert.Equal(0, counter2.Count);
        // Lay out the "offscreen" in a separate tree
        tree.PumpWidget(new TriggerableWidget(trigger: trigger2, counter: counter2));
        // Now both widgets should have built
        Assert.Equal(1, counter1.Count);
        Assert.Equal(1, counter2.Count);
        // Mark both as needing layout
        trigger1.Fire();
        trigger2.Fire();
        // Marking as needing layout shouldn't immediately build anything
        Assert.Equal(1, counter1.Count);
        Assert.Equal(1, counter2.Count);
        // Pump the "onscreen" layout
        tester.Pump();
        // Only the "onscreen" widget should have rebuilt
        Assert.Equal(2, counter1.Count);
        Assert.Equal(1, counter2.Count);
        // Pump the "offscreen" layout
        tree.PumpFrame();
        // Now both widgets should have rebuilt
        Assert.Equal(2, counter1.Count);
        Assert.Equal(2, counter2.Count);
        // Mark both as needing layout, again
        trigger1.Fire();
        trigger2.Fire();
        // Now pump the "offscreen" layout first
        tree.PumpFrame();
        // Only the "offscreen" widget should have rebuilt
        Assert.Equal(2, counter1.Count);
        Assert.Equal(3, counter2.Count);
        // Pump the "onscreen" layout
        tester.Pump();
        // Now both widgets should have rebuilt
        Assert.Equal(3, counter1.Count);
        Assert.Equal(3, counter2.Count);
    }

    [Fact(DisplayName = "no crosstalk between focus nodes")]
    public void NoCrosstalkBetweenFocusNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        var tree = new OffscreenWidgetTree(tester.View);
        var onscreenFocus = new FocusNode();
        var offscreenFocus = new FocusNode();

        tester.PumpWidget(new TestFocusable(focusNode: onscreenFocus));
        tree.PumpWidget(new TestFocusable(focusNode: offscreenFocus));

        // Autofocus is delayed one frame.
        tester.Pump();
        tree.PumpFrame();

        Assert.True(onscreenFocus.HasFocus);
        Assert.True(offscreenFocus.HasFocus);
    }

    [Fact(DisplayName = "able to tear down offscreen tree")]
    public void AbleToTearDownOffscreenTree()
    {
        using FrameworkDartTester tester = CreateTester();
        var tree = new OffscreenWidgetTree(tester.View);
        List<WidgetState> states = [];
        tree.PumpWidget(new SizedBox(child: new TestStates(states: states)));
        Assert.Equal((WidgetState[])[WidgetState.Initialized], states);
        Assert.NotNull(tree.RenderView.Child);
        tree.PumpWidget(null);
        // The root node should be allowed to have no child.
        Assert.Equal((WidgetState[])[WidgetState.Initialized, WidgetState.Disposed], states);
        Assert.Null(tree.RenderView.Child);
    }

    private sealed class OffscreenRenderView : RenderView
    {
        public OffscreenRenderView(FlutterView view)
            : base(view, configuration: ViewConfiguration.FromView(view))
        {
        }

        public override void CompositeFrame()
        {
        }
    }

    private sealed class OffscreenWidgetTree
    {
        public FlutterView View { get; }

        public RenderView RenderView { get; }

        public BuildOwner BuildOwner { get; } = new BuildOwner(focusManager: new FocusManager());

        public PipelineOwner PipelineOwner { get; } = new PipelineOwner();

        public RenderObjectToWidgetElement<RenderBox>? Root { get; set; }

        public OffscreenWidgetTree(FlutterView view)
        {
            View = view;
            RenderView = new OffscreenRenderView(view: view);
            RenderView.Attach(PipelineOwner);
            RenderView.PrepareInitialFrame();
            PipelineOwner.RequestVisualUpdate();
        }

        public void PumpWidget(Widget? app)
        {
            Root = new RenderObjectToWidgetAdapter<RenderBox>(
                container: RenderView,
                debugShortDescription: "[root]",
                child: app).AttachToRenderTree(BuildOwner, Root);
            PumpFrame();
        }

        public void PumpFrame()
        {
            BuildOwner.BuildScope(Root!);
            PipelineOwner.FlushLayout();
            PipelineOwner.FlushCompositingBits();
            PipelineOwner.FlushPaint();
            RenderView.CompositeFrame();
            PipelineOwner.FlushSemantics();
            BuildOwner.FinalizeTree();
        }
    }

    private sealed class Counter
    {
        public int Count { get; set; } = 0;
    }

    private sealed class Trigger
    {
        public Action? Callback { get; set; }

        public void Fire()
        {
            Callback?.Invoke();
        }
    }

    private sealed class TriggerableWidget : StatefulWidget
    {
        public Trigger Trigger { get; }

        public Counter Counter { get; }

        public TriggerableWidget(Trigger trigger, Counter counter, Key? key = null) : base(key: key)
        {
            Trigger = trigger;
            Counter = counter;
        }

        public override State CreateState() => new TriggerableState();
    }

    private sealed class TriggerableState : State<TriggerableWidget>
    {
        private int _count = 0;

        public override void InitState()
        {
            base.InitState();
            Widget.Trigger.Callback = Fire;
        }

        public override void DidUpdateWidget(TriggerableWidget oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            Widget.Trigger.Callback = Fire;
        }

        public void Fire()
        {
            SetState(() => _count++);
        }

        public override Widget Build(BuildContext context)
        {
            Widget.Counter.Count++;
            return new Text($"Bang {_count}!", textDirection: TextDirection.Ltr);
        }
    }

    private sealed class TestFocusable : StatefulWidget
    {
        public bool Autofocus { get; }

        public FocusNode FocusNode { get; }

        public TestFocusable(FocusNode focusNode, Key? key = null, bool autofocus = true) : base(key: key)
        {
            FocusNode = focusNode;
            Autofocus = autofocus;
        }

        public override State CreateState() => new TestFocusableState();
    }

    private sealed class TestFocusableState : State<TestFocusable>
    {
        private bool _didAutofocus = false;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            if (!_didAutofocus && Widget.Autofocus)
            {
                _didAutofocus = true;
                FocusScope.Of(Context).Autofocus(Widget.FocusNode);
            }
        }

        public override Widget Build(BuildContext context)
        {
            return new Text("Test focus node", textDirection: TextDirection.Ltr);
        }
    }

    public enum WidgetState
    {
        Initialized,
        Disposed,
    }

    private sealed class TestStates : StatefulWidget
    {
        public List<WidgetState> States { get; }

        public TestStates(List<WidgetState> states, Key? key = null) : base(key: key)
        {
            States = states;
        }

        public override State CreateState() => new TestStatesState();
    }

    private sealed class TestStatesState : State<TestStates>
    {
        public override void InitState()
        {
            base.InitState();
            Widget.States.Add(WidgetState.Initialized);
        }

        public override void Dispose()
        {
            Widget.States.Add(WidgetState.Disposed);
            base.Dispose();
        }

        public override Widget Build(BuildContext context) => new Container();
    }
}
