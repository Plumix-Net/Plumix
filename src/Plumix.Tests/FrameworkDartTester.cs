using System.Text.RegularExpressions;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit.Sdk;

// C#-only test infrastructure: the subset of flutter_test's `WidgetTester` and
// `TestWidgetsFlutterBinding` that the Dart-ported framework tests (`FrameworkDart*Tests`) use.

namespace Plumix.Tests;

/// <summary>
/// Drives a widget tree the way <c>flutter_test</c> does: <see cref="PumpWidget"/> attaches it under
/// the reusable <see cref="View"/> and a <c>[root]</c> <see cref="RootWidget"/>. Each scheduled frame
/// runs through the requested <see cref="EnginePhase"/> and <see cref="BuildOwner.FinalizeTree"/>
/// from a persistent frame callback, so frame exceptions are reported instead of escaping the pump.
/// </summary>
/// <remarks>
/// Reported errors are kept the way <c>TestWidgetsFlutterBinding</c> keeps them: the first one is
/// pending until <see cref="TakeException"/>, any further one is unexpected, and either left over at
/// the end of the test fails it.
/// </remarks>
internal sealed partial class FrameworkDartTester : IDisposable
{
    private static int _nextViewId = 7000;
    private static int _nextPointer = 7000;

    private readonly BuildOwner _owner = TestBuildOwner.Create();
    private readonly FlutterExceptionHandler? _previousOnError;
    private readonly List<FlutterErrorDetails> _unexpected = [];
    private readonly Stack<Action> _tearDowns = [];
    private readonly Action _drawFrame;
    private FlutterErrorDetails? _pending;
    private TimeSpan _clock;
    private readonly FakeGestureTimers? _timers;
    private RootElement _root;
    private bool _disposed;
    private readonly FlutterView _flutterView;
    private readonly ReusableRenderView _renderView;
    private readonly PipelineOwner _pipelineOwner;
    private EnginePhase _phase = EnginePhase.SendSemanticsUpdate;
    private readonly FrameworkDartTester? _previousCurrent;
    private readonly Action? _previousWarmUpFrameOverride;
    private readonly bool _previousAllowFirstFrameLeavesFrames;
    private readonly bool _previousDisableShadows;
    private Widget _lastRootWidget = new SizedBox();

    /// <param name="fakeGestureTimers">
    /// Runs every framework <see cref="Timer"/> created during the test (long press, double tap, snack
    /// bar, tooltip, ...) on the pump clock, the way <c>testWidgets</c> runs them under <c>FakeAsync</c>.
    /// On by default, as in Dart; <see langword="false"/> leaves them on the real clock.
    /// </param>
    /// <param name="devicePixelRatio">
    /// The view's ratio; the logical size stays 800x600. flutter_test's own view runs at 3.0.
    /// </param>
    /// <param name="logicalSize">
    /// The view's logical size, 800x600 by default; Dart tests change it through
    /// <c>tester.view.physicalSize</c> (<see cref="TestFlutterView.PhysicalSize"/>).
    /// </param>
    /// <param name="semanticsEnabled">
    /// <c>testWidgets(semanticsEnabled: true)</c>, Dart's default: a semantics handle stays open for the
    /// whole test (<see cref="EnsureSemantics"/>).
    /// </param>
    /// <param name="registerTestTextInput">
    /// flutter_test's <c>registerTestTextInput</c>, Dart's default: <see cref="TestTextInput"/> is the
    /// platform side of the text input channel from the start instead of from its first use.
    /// </param>
    public FrameworkDartTester(
        bool fakeGestureTimers = true,
        double devicePixelRatio = 1.0,
        Size? logicalSize = null,
        bool semanticsEnabled = true,
        bool registerTestTextInput = true)
    {
        GestureBinding.Instance.ResetForTests();
        // flutter_test's postTest ends every test with ServicesBinding.resetInternalState: no lifecycle
        // state and frames enabled. A host detached by an earlier test must not disable this one's frames.
        SchedulerBinding.Instance.ResetInternalState();
        // AutomatedTestWidgetsFlutterBinding.runTest gives every test its own semantics ids from 1.
        SemanticsNode.DebugResetSemanticsIdCounter();
        WidgetsBinding.Instance.ResetLifecycleStateForTests();
        FocusManager.Instance.PrepareForTests();
        _timers = fakeGestureTimers ? new FakeGestureTimers() : null;
        Size size = logicalSize ?? new Size(800, 600);
        _flutterView = new FlutterView(
            new Size(size.Width * devicePixelRatio, size.Height * devicePixelRatio),
            devicePixelRatio,
            Interlocked.Increment(ref _nextViewId));
        _renderView = new ReusableRenderView(_flutterView);
        _pipelineOwner = new PipelineOwner(
            onSemanticsOwnerCreated: () => (_pipelineOwner!.RootNode as RenderView)?.ScheduleInitialSemantics(),
            onSemanticsUpdate: _flutterView.UpdateSemantics,
            onSemanticsOwnerDisposed: () => (_pipelineOwner!.RootNode as RenderView)?.ClearSemantics());
        _owner.OnBuildScheduled = SchedulerBinding.Instance.EnsureVisualUpdate;
        View = new TestFlutterView(_flutterView);
        // flutter_tester's engine reports its 2400x1800 view at 3x (tester_main.cc), so dart:ui's
        // Canvas.drawShadow scales elevations by 3 whatever the test sets on tester.view.
        UI.PlatformDispatcher.Instance.EngineDevicePixelRatioOverride = 3.0;
        // flutter_tester reports these two (tester_main.cc); an earlier test's host reported this machine's.
        UI.PlatformDispatcher.Instance.UpdateLocales([new Locale("en", "US"), new Locale("zh", "CN")]);
        Binding = new FrameworkDartTestBinding(this);
        _previousCurrent = Current;
        Current = this;
        InstallRestorationManager();
        InstallAnnouncementCapture();
        if (registerTestTextInput)
        {
            _ = TestTextInput;
        }

        _previousOnError = FlutterError.OnError;
        FlutterError.OnError = HandleError;
        _drawFrame = DrawFrame;
        _previousWarmUpFrameOverride = SchedulerBinding.Instance.ScheduleWarmUpFrameOverrideForTests;
        _previousAllowFirstFrameLeavesFrames = RendererBinding.Instance.AllowFirstFrameLeavesFramesToTests;
        // AutomatedTestWidgetsFlutterBinding's scheduleWarmUpFrame and allowFirstFrame overrides: the
        // warm-up frame runs at once instead of on timers the test might never run.
        SchedulerBinding.Instance.ScheduleWarmUpFrameOverrideForTests = RunWarmUpFrame;
        RendererBinding.Instance.AllowFirstFrameLeavesFramesToTests = true;
        // AutomatedTestWidgetsFlutterBinding.disableShadows: tests paint elevation shadows as outlines
        // unless they opt in to real ones with `RenderingDebug.DisableShadows = false`.
        _previousDisableShadows = RenderingDebug.DisableShadows;
        RenderingDebug.DisableShadows = true;

        double seconds = Math.Max(
            FrameClock.CurrentSeconds,
            SchedulerBinding.Instance.CurrentSystemFrameTimeStamp.TotalSeconds);
        // Whole microseconds, like Dart's clock: the scheduler rounds frame time stamps to them, and a fraction here
        // could round two frames a microsecond closer together than the test pumped.
        _clock = TimeSpan.FromMicroseconds(Math.Ceiling((seconds + 1.0) * 1e6));
        GestureBinding.Instance.SamplingClock = new TestSamplingClock(this);

        // The Dart binding already has a root element when a test starts, so every pumpWidget goes
        // through the update path inside a frame. Bootstrap one here for the same reason.
        if (semanticsEnabled)
        {
            _semanticsHandle = EnsureSemantics();
        }

        _root = new RootWidget(child: Wrap(new SizedBox()), debugShortDescription: "[root]").Attach(_owner);
        SchedulerBinding.Instance.ScheduleFrame();
        Pump();
    }

    /// <summary>
    /// The tester that was created last and is not disposed yet: the one <see cref="Finder"/>s evaluate
    /// against when no tester is passed (flutter_test's finders search the one global binding).
    /// </summary>
    public static FrameworkDartTester? Current { get; private set; }

    /// <summary>Dart's <c>tester.view</c>: the test view, with settable metrics.</summary>
    public TestFlutterView View { get; }

    /// <summary>Dart's <c>tester.binding</c>, reduced to what the ported tests use.</summary>
    public FrameworkDartTestBinding Binding { get; }

    public BuildOwner Owner => _owner;

    public RootElement Root => _root;

    /// <summary>The render view the <see cref="View"/> widget created for <see cref="View"/>.</summary>
    public RenderView RenderView =>
        RendererBinding.Instance.RenderViews.First(view => ReferenceEquals(view.FlutterView, _flutterView));

    /// <summary>Dart's <c>WidgetTester.pumpWidget</c>.</summary>
    /// <param name="wrapWithView">
    /// Dart's <c>wrapWithView</c>: <see langword="false"/> attaches <paramref name="widget"/> as the root
    /// itself, for a tree that brings its own views.
    /// </param>
    public void PumpWidget(
        Widget widget,
        TimeSpan? duration = null,
        bool wrapWithView = true,
        EnginePhase phase = EnginePhase.SendSemanticsUpdate)
    {
        _lastRootWidget = wrapWithView ? Wrap(widget) : widget;
        _root = new RootWidget(child: _lastRootWidget, debugShortDescription: "[root]")
            .Attach(_owner, _root);
        SchedulerBinding.Instance.ScheduleFrame();
        Pump(duration, phase);
    }

    /// <summary>Dart's <c>WidgetTester.pump</c>: advances time and runs a frame only if one is scheduled.</summary>
    public void Pump(TimeSpan? duration = null, EnginePhase phase = EnginePhase.SendSemanticsUpdate)
    {
        _clock += duration ?? TimeSpan.Zero;
        // Like AutomatedTestWidgetsFlutterBinding.pump, only an explicit duration elapses fake time.
        if (duration is { } elapsed)
        {
            _timers?.Elapse(elapsed);
        }

        _phase = phase;
        RendererBinding binding = RendererBinding.Instance;
        binding.EnsurePersistentFrameCallback();
        Action? previous = binding.DrawFrameOverrideForTests;
        binding.DrawFrameOverrideForTests = _drawFrame;
        try
        {
            if (SchedulerBinding.Instance.HasScheduledFrame)
            {
                EventLoop.FlushMicrotasks();
                SchedulerBinding.Instance.HandleBeginFrame(_clock);
                EventLoop.FlushMicrotasks();
                SchedulerBinding.Instance.HandleDrawFrame();
            }
            // AutomatedTestWidgetsFlutterBinding.pump drains the fake-async microtasks after the frame.
            EventLoop.FlushMicrotasks();
        }
        finally
        {
            binding.DrawFrameOverrideForTests = previous;
        }
    }

    /// <summary>
    /// flutter_test's <c>WidgetTester.runAsync</c> around a wait for the engine: lets the real event
    /// loop run the tasks the engine posted (image decodes complete there), which the fake clock of
    /// <see cref="Pump"/> never runs.
    /// </summary>
    public void RunAsync() => EventLoop.RunPendingTasks();

    /// <summary>
    /// flutter_test's <c>AutomatedTestWidgetsFlutterBinding.scheduleWarmUpFrame</c>: the begin and
    /// draw halves of the frame run synchronously, with the microtasks drained after each.
    /// </summary>
    private void RunWarmUpFrame()
    {
        RendererBinding binding = RendererBinding.Instance;
        binding.EnsurePersistentFrameCallback();
        Action? previous = binding.DrawFrameOverrideForTests;
        binding.DrawFrameOverrideForTests = _drawFrame;
        try
        {
            SchedulerBinding.Instance.HandleBeginFrame(null);
            EventLoop.FlushMicrotasks();
            SchedulerBinding.Instance.HandleDrawFrame();
            EventLoop.FlushMicrotasks();
        }
        finally
        {
            binding.DrawFrameOverrideForTests = previous;
        }
    }

    /// <summary>
    /// Dart's <c>WidgetTester.pumpAndSettle([duration, phase, timeout])</c>: pumps frames
    /// <paramref name="duration"/> apart (100ms by default) until none is scheduled, failing once the
    /// clock passes <paramref name="timeout"/> (10 minutes of test time by default).
    /// </summary>
    public int PumpAndSettle(
        TimeSpan? duration = null,
        EnginePhase phase = EnginePhase.SendSemanticsUpdate,
        TimeSpan? timeout = null)
    {
        TimeSpan step = duration ?? TimeSpan.FromMilliseconds(100);
        TimeSpan limit = timeout ?? TimeSpan.FromMinutes(10);
        if (step <= TimeSpan.Zero || limit <= TimeSpan.Zero)
        {
            throw new AssertionError("pumpAndSettle duration and timeout must be greater than zero.");
        }

        TimeSpan endTime = _clock + limit;
        int count = 0;
        do
        {
            if (_clock > endTime)
            {
                throw new XunitException("pumpAndSettle timed out");
            }

            Pump(step, phase);
            count += 1;
        }
        while (SchedulerBinding.Instance.HasScheduledFrame);

        return count;
    }

    /// <summary>Dart's <c>WidgetTester.takeException</c>.</summary>
    public object? TakeException()
    {
        object? exception = _pending?.Exception;
        _pending = null;
        return exception;
    }

    /// <summary>Every element below the root, depth-first in child order.</summary>
    public IReadOnlyList<Element> AllElements()
    {
        var elements = new List<Element>();
        void Visit(Element element)
        {
            elements.Add(element);
            element.VisitChildren(Visit);
        }

        _root.VisitChildren(Visit);
        return elements;
    }

    /// <summary>Dart's <c>find.byType(T)</c>: exact runtime type.</summary>
    public IReadOnlyList<Element> ElementsOfType<TWidget>() where TWidget : Widget
        => AllElements().Where(element => element.Widget.GetType() == typeof(TWidget)).ToList();

    /// <summary>Dart's <c>tester.element(find.byType(T))</c>: exactly one match.</summary>
    public Element ElementOfType<TWidget>() where TWidget : Widget => ElementsOfType<TWidget>().Single();

    /// <summary>Dart's <c>find.byKey(key)</c>.</summary>
    public IReadOnlyList<Element> ElementsWithKey(Key key)
        => AllElements().Where(element => Equals(element.Widget.Key, key)).ToList();

    /// <summary>Dart's <c>find.byWidget(widget)</c>.</summary>
    public Element ElementOfWidget(Widget widget)
        => AllElements().Single(element => ReferenceEquals(element.Widget, widget));

    /// <summary>Dart's <c>find.text(text)</c> over <see cref="Text"/> widgets.</summary>
    public IReadOnlyList<Element> ElementsWithText(string text)
        => AllElements().Where(element => element.Widget is Text { Data: var data } && data == text).ToList();

    /// <summary>
    /// Every on-stage element below the root, the set flutter_test's finders search by default
    /// (<c>skipOffstage: true</c>): the walk follows <see cref="Element.DebugVisitOnstageChildren"/>.
    /// </summary>
    public IReadOnlyList<Element> OnstageElements()
    {
        var elements = new List<Element>();
        void Visit(Element element)
        {
            elements.Add(element);
            element.DebugVisitOnstageChildren(Visit);
        }

        _root.DebugVisitOnstageChildren(Visit);
        return elements;
    }

    /// <summary>Dart's default <c>find.text(text)</c>, which skips offstage elements.</summary>
    public IReadOnlyList<Element> OnstageElementsWithText(string text)
        => OnstageElements().Where(element => element.Widget is Text { Data: var data } && data == text).ToList();

    /// <summary>Dart's default <c>find.byKey(key)</c>, which skips offstage elements.</summary>
    public IReadOnlyList<Element> OnstageElementsWithKey(Key key)
        => OnstageElements().Where(element => Equals(element.Widget.Key, key)).ToList();

    /// <summary>Dart's <c>tester.stateList</c>, by state type.</summary>
    public IReadOnlyList<TState> StateList<TState>() where TState : State
        => AllElements().OfType<StatefulElement>().Select(element => element.State).OfType<TState>().ToList();

    /// <summary>Dart's <c>tester.state</c>, by state type: exactly one match.</summary>
    public TState State<TState>() where TState : State => StateList<TState>().Single();

    /// <summary>Dart's <c>tester.getCenter</c>.</summary>
    public Offset GetCenter(Element element)
    {
        var box = (RenderBox)element.FindRenderObject()!;
        return box.LocalToGlobal(new Offset(box.Size.Width / 2.0, box.Size.Height / 2.0));
    }

    /// <summary>Dart's <c>tester.startGesture</c>: dispatches the down event and returns the pointer.</summary>
    public int StartGesture(Offset location)
    {
        int pointer = Interlocked.Increment(ref _nextPointer);
        SendEventToBinding(new PointerDownEvent(
            pointer: pointer,
            kind: PointerDeviceKind.Touch,
            position: location,
            buttons: PointerButtons.Primary,
            timestampUtc: DateTime.UtcNow));
        return pointer;
    }

    /// <summary>Dart's <c>TestGesture.up</c>.</summary>
    public void Up(int pointer, Offset location)
    {
        SendEventToBinding(new PointerUpEvent(
            pointer: pointer,
            kind: PointerDeviceKind.Touch,
            position: location,
            buttons: PointerButtons.None,
            timestampUtc: DateTime.UtcNow));
    }

    /// <summary>Dart's <c>tester.tap</c>: a down and an up at the element's center, no pump.</summary>
    public void Tap(Element element) => TapAt(GetCenter(element));

    /// <summary>Flutter's <c>equalsIgnoringHashCodes</c> normalization.</summary>
    public static string IgnoringHashCodes(string value) => Regex.Replace(value, "#[0-9a-fA-F]{5}", "#00000");

    /// <summary>
    /// flutter_test's <c>addTearDown</c>: runs <paramref name="tearDown"/> once the tree is replaced, the last
    /// one added first.
    /// </summary>
    public void AddTearDown(Action tearDown) => _tearDowns.Push(tearDown);

    private void RunTearDowns()
    {
        while (_tearDowns.TryPop(out Action? tearDown))
        {
            tearDown();
        }
    }

    /// <summary>
    /// Ends the test the way <c>TestWidgetsFlutterBinding</c> does: the tree is replaced and unmounted,
    /// then an exception that was reported and never taken fails the test, and so does an animation that
    /// still runs or a timer still pending on the fake clock (<c>_verifyInvariants</c>).
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        FlutterErrorDetails? leftover = _pending;
        var unexpected = new List<FlutterErrorDetails>(_unexpected);
        _semanticsHandle?.Dispose();
        _semanticsHandle = null;
        IReadOnlyList<Timer> pendingTimers = [];
        FlutterErrorDetails? runningAnimation = null;
        try
        {
            try
            {
                PumpWidget(new SizedBox(key: new UniqueKey()));
                EventLoop.FlushMicrotasks();
            }
            catch (Exception)
            {
                // Teardown of a deliberately broken tree may fail; the test's own assertions already ran.
            }

            // As in Dart, the view outlives the tear-downs, which may still send pointer events to it.
            bool hasTearDowns = _tearDowns.Count > 0;
            pendingTimers = _timers?.PendingTimers ?? [];
            try
            {
                RunTearDowns();
            }
            finally
            {
                try
                {
                    _root.UnmountRoot();
                    EventLoop.FlushMicrotasks();
                }
                catch (Exception)
                {
                    // As above.
                }
            }

            pendingTimers = hasTearDowns ? pendingTimers : _timers?.PendingTimers ?? [];
            FlutterError.OnError = details => runningAnimation = details;
            SchedulerBinding.Instance.DebugAssertNoTransientCallbacks(
                "An animation is still running even after the widget tree was disposed.");
        }
        finally
        {
            _testTextInput?.Dispose();
            _testTextInput = null;
            UninstallAnnouncementCapture();
            UninstallRestorationManager();
            ResetPlatformDispatcherTestValues();
            SystemContextMenuController.ResetForTests();
            ServicesBinding.SystemContextMenuClient = null;
            if (ReferenceEquals(Current, this))
            {
                Current = _previousCurrent;
            }

            FlutterError.OnError = _previousOnError;
            SchedulerBinding.Instance.ScheduleWarmUpFrameOverrideForTests = _previousWarmUpFrameOverride;
            RendererBinding.Instance.AllowFirstFrameLeavesFramesToTests = _previousAllowFirstFrameLeavesFrames;
            RenderingDebug.DisableShadows = _previousDisableShadows;
            _timers?.Dispose();
            HardwareKeyboard.Instance.ClearState();
            GestureBinding.Instance.SamplingClock = new SamplingClock();
            SchedulerBinding.Instance.ResetInternalState();
            _pipelineOwner.Dispose();
        }

        if (leftover is not null || unexpected.Count > 0)
        {
            IEnumerable<string> messages = new[] { leftover }
                .Concat(unexpected)
                .Where(details => details is not null)
                .Select(details => details!.Exception.ToString() ?? string.Empty);
            throw new XunitException(
                "A test reported exceptions that were never taken with TakeException():\n"
                + string.Join("\n---\n", messages));
        }

        if (runningAnimation is not null)
        {
            throw new XunitException(runningAnimation.ToString());
        }

        if (pendingTimers.Count > 0)
        {
            IEnumerable<string> timers = pendingTimers.Select(static timer =>
                $"Timer (duration: {timer.Duration}, periodic: {timer.IsPeriodic}), created:\n"
                + timer.CreationStackTrace);
            throw new XunitException(
                "A Timer is still pending even after the widget tree was disposed.\nPending timers:\n"
                + string.Join("\n", timers));
        }
    }

    private Widget Wrap(Widget widget) => new View(
        _flutterView,
        widget,
        deprecatedDoNotUseWillBeRemovedWithoutNoticePipelineOwner: _pipelineOwner,
        deprecatedDoNotUseWillBeRemovedWithoutNoticeRenderView: _renderView);

    /// <summary>
    /// flutter_test's <c>_TestSamplingClock</c>: sampling and velocity-tracking stopwatches follow the
    /// pump clock, so a slow machine cannot make a fling look like it stopped.
    /// </summary>
    private sealed class TestSamplingClock(FrameworkDartTester tester) : SamplingClock
    {
        public override DateTime Now() => EventTimeOrigin + tester._clock;

        public override DartStopwatch Stopwatch() => new(() => tester._clock);
    }

    private void DrawFrame()
    {
        // Dart's WidgetsBinding.drawFrame: build, the render pipeline, then finalizeTree. A throw
        // skips the rest of the frame and is reported by the scheduler's callback guard.
        _owner.BuildScope(_root);
        ApplySurfaceSize();
        RendererBinding binding = RendererBinding.Instance;
        if (_phase >= EnginePhase.FlushSemantics)
        {
            binding.DrawFrame();
        }
        else if (_phase >= EnginePhase.Layout)
        {
            binding.RootPipelineOwner.FlushLayout();
            if (_phase >= EnginePhase.CompositingBits)
            {
                binding.RootPipelineOwner.FlushCompositingBits();
                if (_phase >= EnginePhase.Paint)
                {
                    binding.RootPipelineOwner.FlushPaint();
                    if (_phase >= EnginePhase.Composite && binding.SendFramesToEngine)
                    {
                        foreach (RenderView view in binding.RenderViews.ToArray())
                        {
                            view.CompositeFrame();
                        }
                    }
                }
            }
        }
        _owner.FinalizeTree();
    }

    private void HandleError(FlutterErrorDetails details)
    {
        if (_disposed)
        {
            return;
        }

        if (_pending is null)
        {
            _pending = details;
        }
        else
        {
            _unexpected.Add(details);
        }
    }
}

/// <summary>flutter_test's EnginePhase: the last pipeline phase a pump executes.</summary>
internal enum EnginePhase
{
    Build,
    Layout,
    CompositingBits,
    Paint,
    Composite,
    FlushSemantics,
    SendSemanticsUpdate,
}

/// <summary>flutter/packages/flutter/test/widgets/test_widgets.dart: <c>FlipWidget</c>.</summary>
internal sealed class FrameworkDartFlipWidget(Widget left, Widget right, Key? key = null) : StatefulWidget(key)
{
    public Widget Left { get; } = left;

    public Widget Right { get; } = right;

    public override State CreateState() => new FrameworkDartFlipWidgetState();
}

/// <summary>flutter/packages/flutter/test/widgets/test_widgets.dart: <c>FlipWidgetState</c>.</summary>
internal sealed class FrameworkDartFlipWidgetState : State<FrameworkDartFlipWidget>
{
    private bool _showLeft = true;

    public void Flip() => SetState(() => _showLeft = !_showLeft);

    public override Widget Build(BuildContext context) => _showLeft ? Widget.Left : Widget.Right;
}

/// <summary>flutter/packages/flutter/test/widgets/test_widgets.dart: the shared constants and helpers.</summary>
internal static class FrameworkDartTestWidgets
{
    public static readonly BoxDecoration BoxDecorationA = new(Color: new Color(0xFFFF0000));

    public static readonly BoxDecoration BoxDecorationB = new(Color: new Color(0xFF00FF00));

    public static readonly BoxDecoration BoxDecorationC = new(Color: new Color(0xFF0000FF));

    /// <summary>Dart's <c>flipStatefulWidget</c>.</summary>
    public static void FlipStatefulWidget(FrameworkDartTester tester, bool skipOffstage = true)
        => tester.State<FrameworkDartFlipWidgetState>(
            Find.ByType<FrameworkDartFlipWidget>(skipOffstage: skipOffstage)).Flip();
}
