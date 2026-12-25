using Plumix.Cupertino;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity sources:
// flutter/packages/flutter/test/material/page_transitions_theme_test.dart
// flutter/packages/flutter/test/material/predictive_back_page_transitions_builder_test.dart
// flutter/packages/flutter/test/material/page_test.dart

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialPageTransitionsTests : IDisposable
{
    public MaterialPageTransitionsTests()
    {
        SchedulerBinding.ResetForTests();
        GestureBinding.Instance.ResetForTests();
    }

    public void Dispose()
    {
        SchedulerBinding.ResetForTests();
        GestureBinding.Instance.ResetForTests();
    }

    [Fact]
    public void PageTransitionsTheme_ExposesPinnedPlatformDefaultsAndFallbacks()
    {
        var theme = new PageTransitionsTheme();

        Assert.IsType<PredictiveBackPageTransitionsBuilder>(theme.Builders[TargetPlatform.Android]);
        Assert.IsType<CupertinoPageTransitionsBuilder>(theme.Builders[TargetPlatform.IOS]);
        Assert.IsType<CupertinoPageTransitionsBuilder>(theme.Builders[TargetPlatform.MacOS]);
        Assert.IsType<ZoomPageTransitionsBuilder>(theme.Builders[TargetPlatform.Linux]);
        Assert.IsType<ZoomPageTransitionsBuilder>(theme.Builders[TargetPlatform.Windows]);
        Assert.False(theme.Builders.ContainsKey(TargetPlatform.Fuchsia));

        var emptyTheme = new PageTransitionsTheme(
            new Dictionary<TargetPlatform, PageTransitionsBuilder>());
        Assert.NotNull(emptyTheme.DelegatedTransition(TargetPlatform.IOS));
    }

    [Fact]
    public void PageTransitionBuilders_ExposeExactDurationsSnapshotFlagsAndFallbackColors()
    {
        Color fallback = Colors.Black;
        var fade = new FadeForwardsPageTransitionsBuilder(backgroundColor: fallback);
        var zoom = new ZoomPageTransitionsBuilder(
            allowSnapshotting: false,
            allowEnterRouteSnapshotting: false,
            backgroundColor: fallback);
        var predictive = new PredictiveBackPageTransitionsBuilder(fallback);
        var fullscreen = new PredictiveBackFullscreenPageTransitionsBuilder(fallback);

        Assert.Equal(TimeSpan.FromMilliseconds(450), fade.TransitionDuration);
        Assert.Equal(TimeSpan.FromMilliseconds(300), zoom.TransitionDuration);
        Assert.False(zoom.AllowSnapshotting);
        Assert.False(zoom.AllowEnterRouteSnapshotting);
        Assert.Equal(fallback, zoom.BackgroundColor);
        Assert.Equal(TimeSpan.FromMilliseconds(450), predictive.TransitionDuration);
        Assert.Equal(TimeSpan.FromMilliseconds(300), fullscreen.TransitionDuration);
        Assert.Null(predictive.DelegatedTransition);
        Assert.Null(fullscreen.DelegatedTransition);
    }

    [Fact]
    public void EmphasizedCurveAndTweenSequence_MatchFlutterControlPointsAndWeights()
    {
        Assert.Equal(0.0, Curves.EaseInOutCubicEmphasized.Transform(0.0), precision: 6);
        Assert.Equal(0.4, Curves.EaseInOutCubicEmphasized.Transform(0.166666), precision: 5);
        Assert.Equal(1.0, Curves.EaseInOutCubicEmphasized.Transform(1.0), precision: 6);

        var sequence = new TweenSequence<double>(
        [
            new TweenSequenceItem<double>(new DoubleTween(0.0, 0.4), 0.166666),
            new TweenSequenceItem<double>(new DoubleTween(0.4, 1.0), 1.0 - 0.166666),
        ]);
        Assert.Equal(0.0, sequence.Transform(0.0), precision: 6);
        Assert.Equal(0.4, sequence.Transform(0.166666), precision: 5);
        Assert.Equal(1.0, sequence.Transform(1.0), precision: 6);

        Assert.Equal(0.0, Curves.FastEaseInToSlowEaseOut.Transform(0.0), precision: 6);
        Assert.Equal(0.541, Curves.FastEaseInToSlowEaseOut.Transform(0.198), precision: 5);
        Assert.Equal(1.0, Curves.FastEaseInToSlowEaseOut.Transform(1.0), precision: 6);
        Assert.Equal(0.0, Curves.EaseInToLinear.Transform(0.0), precision: 6);
        Assert.Equal(1.0, Curves.EaseInToLinear.Transform(1.0), precision: 6);
        Assert.Equal(0.0, Curves.LinearToEaseOut.Transform(0.0), precision: 6);
        Assert.Equal(1.0, Curves.LinearToEaseOut.Transform(1.0), precision: 6);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void CupertinoPageTransition_EdgeSwipeTracksCancelsAndCommitsInLogicalDirection(
        TextDirection textDirection)
    {
        const double width = 400.0;
        const double height = 800.0;
        NavigatorState? navigator = null;
        var observer = new RecordingNavigatorObserver();
        var rootRoute = new MaterialPageRoute(
            context =>
            {
                navigator ??= Navigator.Of(context);
                return new SizedBox(width: width, height: height, child: new ColoredBox(Colors.White));
            },
            settings: new RouteSettings(Name: "root"));
        Widget app = new MediaQuery(
            new MediaQueryData(
                Size: new Size(width, height),
                Padding: textDirection == TextDirection.Ltr
                    ? EdgeInsets.FromLTRB(24.0, 0.0, 0.0, 0.0)
                    : EdgeInsets.FromLTRB(0.0, 0.0, 24.0, 0.0)),
            new Theme(
                ThemeData.Light with { Platform = TargetPlatform.IOS },
                new Directionality(
                    textDirection,
                    new Navigator(rootRoute, observers: [observer]))));
        using var harness = new RenderHarness(app);
        harness.Pump(new Size(width, height));
        Settle(harness.Owner);
        harness.Pump(new Size(width, height));

        var detailsRoute = new MaterialPageRoute(
            _ => new SizedBox(width: width, height: height, child: new ColoredBox(Colors.Blue)),
            settings: new RouteSettings(Name: "details"));
        navigator!.Push(detailsRoute);
        harness.Pump(new Size(width, height));
        Settle(harness.Owner);
        harness.Pump(new Size(width, height));
        Assert.Contains(
            FindRenderObjects<RenderDecoratedBox>(harness.RenderView),
            renderObject => renderObject.Decoration.GetType().Name == "CupertinoEdgeShadowDecoration");

        DateTime start = new(2026, 8, 9, 12, 0, 0, DateTimeKind.Utc);
        double edge = textDirection == TextDirection.Ltr ? 5.0 : width - 5.0;
        double cancelX = textDirection == TextDirection.Ltr ? 125.0 : width - 125.0;
        DispatchDrag(harness, pointer: 41, edge, cancelX, start);
        harness.Pump(new Size(width, height));

        Assert.Same(detailsRoute, navigator.CurrentRoute);
        Assert.True(detailsRoute.PopGestureInProgress);
        Assert.InRange(detailsRoute.Animation.Value, 0.70, 0.80);
        Assert.Equal(1, observer.StartUserGestureCount);

        DispatchUp(harness, pointer: 41, cancelX, start.AddSeconds(2.0));
        PumpAfter(harness, new Size(width, height), TimeSpan.FromMilliseconds(351));

        Assert.Same(detailsRoute, navigator.CurrentRoute);
        Assert.False(detailsRoute.PopGestureInProgress);
        Assert.Equal(1, observer.StopUserGestureCount);

        DateTime commitStart = start.AddSeconds(3.0);
        double commitX = textDirection == TextDirection.Ltr ? 325.0 : width - 325.0;
        DispatchDrag(harness, pointer: 42, edge, commitX, commitStart);
        harness.Pump(new Size(width, height));

        Assert.InRange(detailsRoute.Animation.Value, 0.15, 0.30);
        DispatchUp(harness, pointer: 42, commitX, commitStart.AddSeconds(2.0));
        Assert.Same(rootRoute, navigator.CurrentRoute);

        PumpAfter(harness, new Size(width, height), TimeSpan.FromMilliseconds(351));
        Assert.False(navigator.UserGestureInProgress);
        Assert.Equal(2, observer.StartUserGestureCount);
        Assert.Equal(2, observer.StopUserGestureCount);
        Assert.Equal(1, observer.PopCount);
    }

    [Fact]
    public void CupertinoPageTransition_FlingThresholdAndShadowMatchPinnedConstants()
    {
        Assert.Equal(20.0, CupertinoPageTransitionsBuilder.BackGestureWidth);
        Assert.Equal(1.0, CupertinoPageTransitionsBuilder.MinFlingVelocity);
        Assert.Equal(
            TimeSpan.FromMilliseconds(350),
            CupertinoPageTransitionsBuilder.DroppedSwipePageAnimationDuration);

        var builder = new CupertinoPageTransitionsBuilder();
        Assert.Equal(TimeSpan.FromMilliseconds(500), builder.TransitionDuration);
        Assert.NotNull(builder.DelegatedTransition);
    }

    [Fact]
    public void PredictiveBackEvent_DecodesPlatformPayloadAndIdentifiesButtonEvents()
    {
        var gesture = PredictiveBackEvent.FromMap(
            new Dictionary<string, object?>
            {
                ["progress"] = 0.25,
                ["swipeEdge"] = 1,
                ["touchOffset"] = new object?[] { 12.0, 24.0 },
            });

        Assert.Equal(0.25, gesture.Progress);
        Assert.Equal(SwipeEdge.Right, gesture.SwipeEdge);
        Assert.Equal(new Offset(12.0, 24.0), gesture.TouchOffset);
        Assert.False(gesture.IsButtonEvent);
        Assert.True(new PredictiveBackEvent(0.0, SwipeEdge.Left).IsButtonEvent);
    }

    [Fact]
    public async Task WidgetsBinding_KeepsTheStartTimePredictiveObserverSetForTheWholeGesture()
    {
        var binding = new WidgetsBinding();
        var first = new RecordingBackObserver(accept: true);
        var late = new RecordingBackObserver(accept: true);
        var rejected = new RecordingBackObserver(accept: false);
        binding.AddObserver(first);
        binding.AddObserver(rejected);
        var start = new PredictiveBackEvent(0.0, SwipeEdge.Left, new Offset(2.0, 3.0));

        Assert.True(binding.HandleStartBackGesture(start));
        binding.AddObserver(late);
        binding.HandleUpdateBackGestureProgress(
            new PredictiveBackEvent(0.5, SwipeEdge.Left, new Offset(40.0, 3.0)));
        _ = await binding.HandleCommitBackGesture();

        Assert.Equal(1, first.StartCount);
        Assert.Equal(1, first.UpdateCount);
        Assert.Equal(1, first.CommitCount);
        Assert.Equal(1, rejected.StartCount);
        Assert.Equal(0, rejected.UpdateCount);
        Assert.Equal(0, late.StartCount);
        Assert.Equal(0, late.UpdateCount);
    }

    [Fact]
    public async Task MaterialPageRoute_PredictiveGestureUpdatesCancelsAndCommitsTheRoute()
    {
        NavigatorState? navigator = null;
        var initialRoute = new MaterialPageRoute(
            context =>
            {
                navigator ??= Navigator.Of(context);
                return new SizedBox(width: 20.0, height: 20.0);
            },
            settings: new RouteSettings(Name: "root"));
        var root = MountNavigator(initialRoute);
        var detailsRoute = new MaterialPageRoute(
            _ => new SizedBox(width: 20.0, height: 20.0),
            settings: new RouteSettings(Name: "details"));

        navigator!.Push(detailsRoute);
        Settle(root.TestOwner);
        Assert.True(detailsRoute.PopGestureEnabled);

        var start = new PredictiveBackEvent(0.0, SwipeEdge.Left, new Offset(8.0, 300.0));
        Assert.True(WidgetsBinding.Instance.HandleStartBackGesture(start));
        WidgetsBinding.Instance.HandleUpdateBackGestureProgress(
            new PredictiveBackEvent(0.5, SwipeEdge.Left, new Offset(80.0, 340.0)));
        root.TestOwner.PumpFrame();

        Assert.True(detailsRoute.PopGestureInProgress);
        Assert.Equal(0.5, detailsRoute.Animation.Value, precision: 6);
        Assert.Contains(FindWidgets<ClipRRect>(root), clip => clip.BorderRadius.Physical.TopLeft.X > 0.0);

        WidgetsBinding.Instance.HandleCancelBackGesture();
        Settle(root.TestOwner);
        Assert.Same(detailsRoute, navigator.CurrentRoute);
        Assert.False(detailsRoute.PopGestureInProgress);

        Assert.True(WidgetsBinding.Instance.HandleStartBackGesture(start));
        WidgetsBinding.Instance.HandleUpdateBackGestureProgress(
            new PredictiveBackEvent(0.6, SwipeEdge.Left, new Offset(100.0, 360.0)));
        _ = await WidgetsBinding.Instance.HandleCommitBackGesture();
        root.TestOwner.PumpFrame();
        Assert.Same(initialRoute, navigator.CurrentRoute);
        Settle(root.TestOwner);
        Assert.False(navigator.UserGestureInProgress);

        root.UnmountRoot();
    }

    // Android 14 starts the back gesture when a finger lands on the edge, where the app bar's back button is.
    [Fact]
    public void MaterialPageRoute_PoppedByATapAtTheEdgeRunsTheOrdinaryTransition()
    {
        NavigatorState? navigator = null;
        var root = MountNavigator(new MaterialPageRoute(context =>
        {
            navigator ??= Navigator.Of(context);
            return new SizedBox(width: 20.0, height: 20.0);
        }));
        navigator!.Push(new MaterialPageRoute(_ => new SizedBox(width: 20.0, height: 20.0)));
        Settle(root.TestOwner);

        var gesture = new AndroidBackGesture();
        gesture.TouchDown(40.0, 200.0, inGestureArea: true);
        gesture.Started(new PredictiveBackEvent(0.0, SwipeEdge.Left, new Offset(40.0, 200.0)), time: 1000);
        gesture.TouchUp(40.0, 200.0, devicePixelRatio: 2.75, time: 1010);
        navigator.Pop();
        gesture.Cancelled();
        root.TestOwner.PumpFrame();

        Assert.False(navigator.UserGestureInProgress);
        Assert.Empty(FindWidgets<PredictiveBackSharedElementPageTransition>(root));

        Settle(root.TestOwner);
        root.UnmountRoot();
    }

    // Android sends onBackProgressed(0) right after onBackStarted: the dragged value is exactly 1.0, the
    // controller reports Completed, and that must not end the gesture before the user lets go.
    [Fact]
    public async Task MaterialPageRoute_PredictiveGestureSurvivesAZeroProgressUpdateAndCommits()
    {
        NavigatorState? navigator = null;
        var initialRoute = new MaterialPageRoute(
            context =>
            {
                navigator ??= Navigator.Of(context);
                return new SizedBox(width: 20.0, height: 20.0);
            },
            settings: new RouteSettings(Name: "root"));
        var root = MountNavigator(initialRoute);
        var detailsRoute = new MaterialPageRoute(
            _ => new SizedBox(width: 20.0, height: 20.0),
            settings: new RouteSettings(Name: "details"));
        navigator!.Push(detailsRoute);
        Settle(root.TestOwner);

        Assert.True(WidgetsBinding.Instance.HandleStartBackGesture(
            new PredictiveBackEvent(0.0, SwipeEdge.Left, new Offset(8.0, 300.0))));
        WidgetsBinding.Instance.HandleUpdateBackGestureProgress(
            new PredictiveBackEvent(0.0, SwipeEdge.Left, new Offset(8.0, 300.0)));
        Assert.True(navigator.UserGestureInProgress);
        WidgetsBinding.Instance.HandleUpdateBackGestureProgress(
            new PredictiveBackEvent(0.5, SwipeEdge.Left, new Offset(200.0, 300.0)));
        root.TestOwner.PumpFrame();
        Assert.Equal(0.5, detailsRoute.Animation.Value, precision: 6);

        _ = await WidgetsBinding.Instance.HandleCommitBackGesture();
        root.TestOwner.PumpFrame();
        Assert.Same(initialRoute, navigator.CurrentRoute);
        Assert.True(navigator.UserGestureInProgress);
        Settle(root.TestOwner);
        Assert.False(navigator.UserGestureInProgress);

        root.UnmountRoot();
    }

    [Fact]
    public void ModalRoute_UsesTheIncomingRoutesDelegatedTransition()
    {
        NavigatorState? navigator = null;
        var initialRoute = new TestPageRoute(
            context =>
            {
                navigator ??= Navigator.Of(context);
                return new SizedBox(width: 10.0, height: 10.0);
            });
        var root = MountNavigator(initialRoute);
        var delegatedRoute = new TestPageRoute(
            _ => new SizedBox(width: 10.0, height: 10.0),
            delegatedTransition: (_, _, _, _, child) => new Opacity(0.5, child));

        navigator!.Push(delegatedRoute);
        root.TestOwner.PumpFrame();

        Assert.NotNull(initialRoute.ReceivedTransition);
        Assert.Contains(FindWidgets<Opacity>(root), opacity => opacity.Value == 0.5);

        root.UnmountRoot();
    }

    private static TestRootElement MountNavigator(Route initialRoute)
    {
        var theme = ThemeData.Light with
        {
            Platform = TargetPlatform.Android,
        };
        Widget rootWidget = new MediaQuery(
            new MediaQueryData(
                Size: new Size(400.0, 800.0),
                DisplayCornerRadii: BorderRadius.Circular(33.3)),
            new Theme(
                theme,
                new Directionality(
                    TextDirection.Ltr,
                    new Navigator(initialRoute))));
        var root = new TestRootElement(rootWidget);
        root.Attach(root.TestOwner);
        root.TestOwner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        root.TestOwner.PumpFrame();
        Settle(root.TestOwner);
        return root;
    }

    private static void Settle(BuildOwner owner)
    {
        double now = AnimationPump.CurrentSeconds;
        AnimationPump.Prime();
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(now + 1.0));
        owner.PumpFrame();
    }

    private static void PumpAfter(RenderHarness harness, Size size, TimeSpan duration)
    {
        AnimationPump.Advance(duration.TotalSeconds);
        harness.Pump(size);
    }

    private static void DispatchDrag(
        RenderHarness harness,
        int pointer,
        double startX,
        double endX,
        DateTime timestamp)
    {
        harness.Dispatch(new PointerDownEvent(
            pointer,
            PointerDeviceKind.Touch,
            new Offset(startX, 300.0),
            PointerButtons.Primary,
            timestamp));
        harness.Dispatch(new PointerMoveEvent(
            pointer,
            PointerDeviceKind.Touch,
            new Offset(endX, 300.0),
            PointerButtons.Primary,
            timestamp.AddMilliseconds(100.0)));
    }

    private static void DispatchUp(
        RenderHarness harness,
        int pointer,
        double x,
        DateTime timestamp)
    {
        harness.Dispatch(new PointerUpEvent(
            pointer,
            PointerDeviceKind.Touch,
            new Offset(x, 300.0),
            PointerButtons.None,
            timestamp));
    }

    private static IReadOnlyList<T> FindWidgets<T>(TestRootElement root) where T : Widget
    {
        var widgets = new List<T>();
        CollectWidgets(root, widgets);
        return widgets;
    }

    private static void CollectWidgets<T>(Element element, ICollection<T> widgets) where T : Widget
    {
        if (element.Widget is T match)
        {
            widgets.Add(match);
        }

        element.VisitChildren(child => CollectWidgets(child, widgets));
    }

    private static IReadOnlyList<T> FindRenderObjects<T>(RenderObject? root) where T : RenderObject
    {
        var results = new List<T>();
        if (root is null)
        {
            return results;
        }

        if (root is T match)
        {
            results.Add(match);
        }

        root.VisitChildren(child => results.AddRange(FindRenderObjects<T>(child)));
        return results;
    }

    private sealed class RecordingBackObserver : WidgetsBindingObserver
    {
        private readonly bool _accept;

        public RecordingBackObserver(bool accept)
        {
            _accept = accept;
        }

        public int StartCount { get; private set; }

        public int UpdateCount { get; private set; }

        public int CommitCount { get; private set; }

        public bool HandleStartBackGesture(PredictiveBackEvent backEvent)
        {
            _ = backEvent;
            StartCount += 1;
            return _accept;
        }

        public void HandleUpdateBackGestureProgress(PredictiveBackEvent backEvent)
        {
            _ = backEvent;
            UpdateCount += 1;
        }

        public void HandleCommitBackGesture()
        {
            CommitCount += 1;
        }
    }

    private sealed class RecordingNavigatorObserver : NavigatorObserver
    {
        public int StartUserGestureCount { get; private set; }

        public int StopUserGestureCount { get; private set; }

        public int PopCount { get; private set; }

        public override void DidStartUserGesture(Route route, Route? previousRoute)
        {
            _ = route;
            _ = previousRoute;
            StartUserGestureCount += 1;
        }

        public override void DidStopUserGesture()
        {
            StopUserGestureCount += 1;
        }

        public override void DidPop(Route route, Route? previousRoute)
        {
            _ = route;
            _ = previousRoute;
            PopCount += 1;
        }
    }

    private sealed class TestPageRoute : PageRoute
    {
        private readonly WidgetBuilder _builder;
        private readonly DelegatedTransitionBuilder? _delegatedTransition;

        public TestPageRoute(
            WidgetBuilder builder,
            DelegatedTransitionBuilder? delegatedTransition = null)
        {
            _builder = builder;
            _delegatedTransition = delegatedTransition;
        }

        public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(300);

        public override DelegatedTransitionBuilder? DelegatedTransition => _delegatedTransition;

        public override Widget BuildPage(BuildContext context)
        {
            return _builder(context);
        }
    }

    private sealed class TestRootElement : Element, IRenderObjectHost
    {
        private Element? _child;

        public TestRootElement(Widget widget) : base(widget)
        {
        }

        public BuildOwner TestOwner { get; } = new();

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
            if (_child is not null)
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
        }

        public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
        {
        }

        public void RemoveRenderObjectChild(RenderObject child, object? slot)
        {
        }

    }

    private sealed class RenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly PipelineOwner _pipeline;
        private readonly RenderRootElement _root;

        public RenderHarness(Widget widget)
        {
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);
            _root = new RenderRootElement(RenderView, widget);
            _root.Attach(_owner);
            _owner.BuildScope(_root, () => _root.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public BuildOwner Owner => _owner;

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public void Dispatch(PointerEvent @event)
        {
            GestureBinding.Instance.HandlePointerEvent(RenderView, @event);
        }

        public void Dispose()
        {
            _root.UnmountRoot();
        }

        private sealed class RenderRootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _renderView;
            private Element? _child;

            public RenderRootElement(RenderView renderView, Widget widget) : base(widget)
            {
                _renderView = renderView;
            }

            public override RenderObject? RenderObject => _child?.RenderObject;

            public override Element? RenderObjectAttachingChild => _child;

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
                if (_child is not null)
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
                _renderView.Child = child as RenderBox;
            }

            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
            {
            }

            public void RemoveRenderObjectChild(RenderObject child, object? slot)
            {
                if (ReferenceEquals(_renderView.Child, child))
                {
                    _renderView.Child = null;
                }
            }

        }
    }
}
