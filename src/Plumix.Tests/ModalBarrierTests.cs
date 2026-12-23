using Plumix;
using Plumix.Gestures;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ModalBarrierTests
{
    [Fact]
    public void ModalBarrier_DefaultsAndAnimatedDefaultsMatchFlutter()
    {
        var barrier = new ModalBarrier();

        Assert.Null(barrier.Color);
        Assert.True(barrier.Dismissible);
        Assert.Null(barrier.OnDismiss);
        Assert.Null(barrier.SemanticsLabel);
        Assert.True(barrier.BarrierSemanticsDismissible);
        Assert.Null(barrier.ClipDetailsNotifier);
        Assert.Null(barrier.SemanticsOnTapHint);

        var animation = new ManualAnimation<Color?>(Colors.Red);
        var animated = new AnimatedModalBarrier(animation);

        Assert.Same(animation, animated.Color);
        Assert.True(animated.Dismissible);
        Assert.Null(animated.SemanticsLabel);
        Assert.Null(animated.BarrierSemanticsDismissible);
        Assert.Null(animated.OnDismiss);
        Assert.Null(animated.ClipDetailsNotifier);
        Assert.Null(animated.SemanticsOnTapHint);
        Assert.Throws<ArgumentNullException>(() => new AnimatedModalBarrier(null!));
    }

    [Fact]
    public void ModalBarrier_PlatformSemanticsPolicyMatchesFlutter()
    {
        Assert.True(ModalBarrier.PlatformSupportsDismissingBarrier(TargetPlatform.Android));
        Assert.True(ModalBarrier.PlatformSupportsDismissingBarrier(TargetPlatform.IOS));
        Assert.True(ModalBarrier.PlatformSupportsDismissingBarrier(TargetPlatform.MacOS));
        Assert.False(ModalBarrier.PlatformSupportsDismissingBarrier(TargetPlatform.Fuchsia));
        Assert.False(ModalBarrier.PlatformSupportsDismissingBarrier(TargetPlatform.Linux));
        Assert.False(ModalBarrier.PlatformSupportsDismissingBarrier(TargetPlatform.Windows));
    }

    [Theory]
    [InlineData(TargetPlatform.Android, true)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, true)]
    [InlineData(TargetPlatform.Fuchsia, false)]
    [InlineData(TargetPlatform.Linux, false)]
    [InlineData(TargetPlatform.Windows, false)]
    public void ModalBarrier_BuildsSourceShapedBlockingOpaqueSurface(TargetPlatform platform, bool semanticsSupported)
    {
        TargetPlatform? previous = PlatformDefaults.DebugTargetPlatformOverride;
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        try
        {
            int dismissCount = 0;
            var owner = TestBuildOwner.Create();
            var root = new TestRootElement(new Directionality(
                TextDirection.Rtl,
                new ModalBarrier(
                    color: Colors.SlateBlue,
                    semanticsLabel: "Close overlay",
                    semanticsOnTapHint: "Close the overlay",
                    onDismiss: () => dismissCount++)));
            Mount(root, owner);

            var block = FindWidget<BlockSemantics>(root);
            var exclude = FindWidget<ExcludeSemantics>(root);
            var gesture = FindWidget<RawGestureDetector>(root);
            var barrierGesture = FindWidget<ModalBarrierGestureDetector>(root);
            var semantics = FindWidget<Semantics>(root);
            var constraints = FindWidget<ConstrainedBox>(root);
            var coloredBox = FindWidget<ColoredBox>(root);

            Assert.True(block.Blocking);
            Assert.Equal(HitTestBehavior.Opaque, gesture.Behavior);
            Assert.Equal([typeof(AnyTapGestureRecognizer)], gesture.Gestures.Keys);
            Assert.Equal(BoxConstraints.Expand(), constraints.Constraints);
            Assert.Equal(Colors.SlateBlue, coloredBox.Color);
            Assert.Equal("Close the overlay", semantics.Properties.HintOverrides?.OnTapHint);

            // Only platforms that support dismissing the barrier expose it to semantics.
            Assert.Equal(!semanticsSupported, exclude.Excluding);
            Assert.Equal(semanticsSupported ? "Close overlay" : null, semantics.Properties.Label);
            // Dart's `textDirection: semanticsDismissible && semanticsLabel != null ? ... : null`.
            Assert.Equal(semanticsSupported ? TextDirection.Rtl : null, semantics.Properties.TextDirection);

            barrierGesture.OnDismiss();
            Assert.Equal(1, dismissCount);
            root.UnmountRoot();
        }
        finally
        {
            PlatformDefaults.DebugTargetPlatformOverride = previous;
        }
    }

    // Dart: modal_barrier_test.dart 'pops the Navigator when dismissed by (non-)primary tap'.
    [Theory]
    [InlineData(PointerButtons.Primary)]
    [InlineData(PointerButtons.Secondary)]
    [InlineData(PointerButtons.Tertiary)]
    public void ModalBarrier_TapWithAnyButtonDismissesOnRelease(PointerButtons button)
    {
        using var tester = new FrameworkDartTester();
        int dismissCount = 0;
        tester.PumpWidget(new Directionality(
            TextDirection.Ltr,
            new ModalBarrier(onDismiss: () => dismissCount++)));

        TestGesture gesture = tester.StartGesture(new Offset(100, 100), PointerDeviceKind.Mouse, button);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, dismissCount);

        gesture.Up();
        Assert.Equal(1, dismissCount);
    }

    [Fact]
    public void ModalBarrier_NonDismissibleTapEmitsAlertFeedback()
    {
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);

        var owner = TestBuildOwner.Create();
        var root = new TestRootElement(new ModalBarrier(dismissible: false));
        Mount(root, owner);

        FindWidget<ModalBarrierGestureDetector>(root).OnDismiss();

        MethodCall call = Assert.Single(platform.Log);
        Assert.Equal("SystemSound.play", call.Method);
        Assert.Equal("SystemSoundType.alert", call.Arguments);
        root.UnmountRoot();
    }

    [Fact]
    public void AnimatedModalBarrier_RebuildsWithCurrentAnimationColor()
    {
        var animation = new ManualAnimation<Color?>(Colors.Red);
        var owner = TestBuildOwner.Create();
        var root = new TestRootElement(new AnimatedModalBarrier(animation));
        Mount(root, owner);

        Assert.Equal(Colors.Red, FindWidget<ModalBarrier>(root).Color);

        animation.SetValue(Colors.Blue);
        owner.PumpFrame();

        Assert.Equal(Colors.Blue, FindWidget<ModalBarrier>(root).Color);
        root.UnmountRoot();
    }

    [Fact]
    public void SemanticsClipper_TracksNotifierAndUpdatesBarrierFocusBounds()
    {
        var notifier = new ValueNotifier<EdgeInsets>(EdgeInsets.FromLTRB(10, 5, 20, 15));
        var label = new RenderSemanticsAnnotations(
            new SemanticsProperties(label: "Barrier"),
            child: new RenderConstrainedBox(BoxConstraints.Expand()),
            textDirection: TextDirection.Ltr);
        var clipper = new RenderSemanticsClipper(notifier, label);
        var renderView = new RenderView(new FlutterView(new Size(800, 600))) { Child = clipper };
        var pipeline = new PipelineOwner(renderView);
        pipeline.Attach(renderView);

        pipeline.FlushLayout(new Size(100, 80));
        pipeline.FlushSemantics();

        var root = pipeline.SemanticsOwner!.RootNode;
        Assert.NotNull(root);
        var clipperNode = Assert.Single(root!.Children);
        Assert.Equal(Rect.FromLTWH(10, 5, 70, 60), clipperNode.GlobalRect);
        Assert.Equal("Barrier", clipperNode.Label);
        Assert.Empty(clipperNode.Children);

        notifier.Value = EdgeInsets.FromLTRB(4, 3, 6, 7);
        pipeline.FlushSemantics();

        root = pipeline.SemanticsOwner!.RootNode;
        Assert.NotNull(root);
        clipperNode = Assert.Single(root!.Children);
        Assert.Equal(Rect.FromLTWH(4, 3, 90, 70), clipperNode.GlobalRect);
        notifier.Dispose();
    }

    [Fact]
    public void BlockSemantics_DropsPreviouslyPaintedSiblingSemantics()
    {
        var behind = new RenderSemanticsAnnotations(
            new SemanticsProperties(label: "Behind"),
            child: new RenderConstrainedBox(BoxConstraints.TightFor(width: 30, height: 20)),
            textDirection: TextDirection.Ltr);
        var foreground = new RenderSemanticsAnnotations(
            new SemanticsProperties(label: "Foreground"),
            child: new RenderConstrainedBox(BoxConstraints.TightFor(width: 30, height: 20)),
            textDirection: TextDirection.Ltr);
        var block = new RenderBlockSemantics(child: foreground);
        var stack = new RenderStack(children: [behind, block], textDirection: TextDirection.Ltr);
        var renderView = new RenderView(new FlutterView(new Size(800, 600))) { Child = stack };
        var pipeline = new PipelineOwner(renderView);
        pipeline.Attach(renderView);

        pipeline.FlushLayout(new Size(100, 80));
        pipeline.FlushSemantics();

        var labels = new List<string>();
        Visit(pipeline.SemanticsOwner!.RootNode);
        Assert.DoesNotContain("Behind", labels);
        Assert.Contains("Foreground", labels);

        block.Blocking = false;
        pipeline.FlushSemantics();
        labels.Clear();
        Visit(pipeline.SemanticsOwner!.RootNode);
        Assert.Contains("Behind", labels);
        Assert.Contains("Foreground", labels);
        return;

        void Visit(SemanticsNode? node)
        {
            if (node == null)
            {
                return;
            }

            if (node.Label != null)
            {
                labels.Add(node.Label);
            }

            foreach (var child in node.Children)
            {
                Visit(child);
            }
        }
    }

    private static void Mount(TestRootElement root, BuildOwner owner)
    {
        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();
    }

    private static T FindWidget<T>(Element root) where T : Widget
    {
        T? result = null;
        Visit(root);
        return result ?? throw new InvalidOperationException($"Widget {typeof(T).Name} was not found.");

        void Visit(Element element)
        {
            if (result != null)
            {
                return;
            }

            if (element.Widget is T match)
            {
                result = match;
                return;
            }

            element.VisitChildren(Visit);
        }
    }

    private sealed class ManualAnimation<T> : Animation<T>
    {
        private readonly List<Action> _listeners = [];
        private readonly List<Action<AnimationStatus>> _statusListeners = [];
        private T _value;

        public ManualAnimation(T value)
        {
            _value = value;
        }

        public override T Value => _value;

        public override AnimationStatus Status => AnimationStatus.Completed;

        public void SetValue(T value)
        {
            _value = value;
            foreach (var listener in _listeners.ToArray())
            {
                listener();
            }
        }

        public override void AddListener(Action listener) => _listeners.Add(listener);

        public override void RemoveListener(Action listener) => _listeners.Remove(listener);

        public override void AddStatusListener(Action<AnimationStatus> listener)
        {
            _statusListeners.Add(listener);
        }

        public override void RemoveStatusListener(Action<AnimationStatus> listener)
        {
            _statusListeners.Remove(listener);
        }
    }

    private sealed class TestRootElement : Element, IRenderObjectHost
    {
        private Element? _child;

        public TestRootElement(Widget widget) : base(widget)
        {
        }

        protected override void OnMount()
        {
            base.OnMount();
            Rebuild();
        }

        protected override void PerformRebuild()
        {
            base.PerformRebuild();
            _child = UpdateChild(_child, Widget, Slot);
        }

        public override void Update(Widget newWidget)
        {
            base.Update(newWidget);
            Owner!.BuildScope(this, () => Rebuild(force: true));
        }

        public override void VisitChildren(Action<Element> visitor)
        {
            if (_child != null)
            {
                visitor(_child);
            }
        }

        public override void ForgetChild(Element child)
        {
            if (ReferenceEquals(_child, child))
            {
                _child = null;
            }
        }


        public void InsertRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }

        public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
        {
            if (!Equals(oldSlot, newSlot))
            {
                throw new InvalidOperationException("TestRootElement does not support slot moves.");
            }
        }

        public void RemoveRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }
    }
}
