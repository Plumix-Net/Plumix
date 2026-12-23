using System.Diagnostics;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/gestures/binding.dart
// Hosts that already work in logical pixels hand `HandlePointerEvent` events directly; an embedder
// that reports physical `PointerDataPacket`s goes through `PlatformDispatcher.OnPointerDataPacket`.

namespace Plumix.Gestures;

/// <summary>Clock used to place touch samples between input and presentation frames.</summary>
/// <remarks>
/// Flutter's <c>SamplingClock</c>. Tests replace it so that sampling and velocity tracking follow a
/// fake clock, the way flutter_test's <c>_TestSamplingClock</c> does.
/// </remarks>
public class SamplingClock
{
    /// <summary>The current date and time.</summary>
    public virtual DateTime Now() => FrameClock.UtcNow;

    /// <summary>A new stopwatch that uses the current time as reported by this clock.</summary>
    public virtual DartStopwatch Stopwatch() => new();
}

public sealed class GestureBinding : IHitTestTarget
{
    private static readonly TimeSpan SamplingInterval = TimeSpan.FromTicks(166670);
    private static readonly TimeSpan DefaultSamplingOffset = TimeSpan.FromMilliseconds(-38);

    internal static event Action<PointerEvent>? PointerEventReceived;

    public static GestureBinding Instance { get; } = new();

    private readonly Dictionary<int, HitTestResult> _hitTests = [];
    private readonly Dictionary<int, Offset> _lastPositions = [];
    private readonly Dictionary<int, (RenderView? Root, int ViewId)> _pointerRoots = [];
    private readonly LinkedList<QueuedPointerEvent> _pendingPointerEvents = [];
    private readonly Dictionary<int, PointerEventResampler> _resamplers = [];
    private readonly Dictionary<int, RenderView?> _resamplerRoots = [];
    private Timer? _resamplingTimer;
    private DateTime _frameTime;
    private DartStopwatch? _frameTimeAge;
    private bool _frameCallbackScheduled;
    private int _resamplingGeneration;
    private bool _samplingResampledEvents;
    private bool _flushingPointerEvents;

    private GestureBinding()
    {
        PlatformDispatcher.Instance.OnPointerDataPacket = HandlePointerDataPacket;
        PlatformDispatcher.Instance.OnHitTest = HandleHitTest;
    }

    /// <summary>One entry of the pending pointer event queue.</summary>
    /// <param name="Root">
    /// The render view a host named for the event, or <see langword="null"/> for an event the engine
    /// reported, which Dart hit-tests in the view named by its <see cref="PointerEvent.ViewId"/>.
    /// </param>
    /// <param name="Event">The event.</param>
    private readonly record struct QueuedPointerEvent(RenderView? Root, PointerEvent Event);

    private static bool Locked => SchedulerBinding.Instance.Locked;

    /// <summary>Flushes the events that arrived while the binding was locked.</summary>
    /// <remarks>Dart's <c>GestureBinding.unlocked</c>, which <see cref="SchedulerBinding.Unlocked"/> calls.</remarks>
    internal void Unlocked()
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        FlushPointerEventQueue();
    }

    /// <summary>
    /// Converts a packet of physical pointer data into logical events and handles them. Dart's
    /// <c>_handlePointerDataPacket</c>: the events wait in the queue while the binding is locked and
    /// a failure is reported rather than thrown.
    /// </summary>
    private void HandlePointerDataPacket(PointerDataPacket packet)
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        try
        {
            // We convert pointer data to logical pixels so that e.g. the touch slop can be
            // defined in a device-independent manner.
            foreach (PointerEvent @event in PointerEventConverter.Expand(packet.Data, DevicePixelRatioForView))
            {
                _pendingPointerEvents.AddLast(new QueuedPointerEvent(null, @event));
            }

            if (!Locked)
            {
                FlushPointerEventQueue();
            }
        }
        catch (Exception error)
        {
            FlutterError.ReportError(new FlutterErrorDetails(
                exception: error,
                stack: error.StackTrace,
                library: "gestures library",
                context: new ErrorDescription("while handling a pointer data packet")));
        }

        EndEventLoopTurn();
    }

    private static double? DevicePixelRatioForView(int viewId)
    {
        return PlatformDispatcher.Instance.View(viewId)?.DevicePixelRatio;
    }

    /// <summary>Compatibility forward to Dart's <c>RendererBinding.initMouseTracker</c>.</summary>
    public void InitMouseTracker(MouseTracker? tracker = null)
    {
        RendererBinding.Instance.InitMouseTracker(tracker);
    }

    public PointerRouter PointerRouter { get; } = new();

    public GestureArenaManager GestureArena { get; } = new();

    public PointerSignalResolver PointerSignalResolver { get; } = new();

    public MouseTracker MouseTracker => RendererBinding.Instance.MouseTracker;

    public bool ResamplingEnabled { get; set; }

    public TimeSpan SamplingOffset { get; set; } = DefaultSamplingOffset;

    public SamplingClock SamplingClock { get; set; } = new();

    /// <summary>
    /// Receives a logical pointer event from the host. The event waits in the same queue as Dart's
    /// engine packet events, so a cancellation requested during a down event goes first and a locked
    /// binding (<see cref="SchedulerBinding.LockEvents"/>) delivers it once it is unlocked.
    /// </summary>
    public void HandlePointerEvent(RenderView root, PointerEvent @event)
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(@event);
        _pendingPointerEvents.AddLast(new QueuedPointerEvent(root, @event));
        FlushPointerEventQueue();
        EndEventLoopTurn();
    }

    /// <summary>
    /// Dart's <c>handlePointerEvent</c>: dispatches an event as it is, with the delta it carries, to the
    /// view its <see cref="PointerEvent.ViewId"/> names.
    /// </summary>
    public void HandlePointerEvent(PointerEvent @event)
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        ArgumentNullException.ThrowIfNull(@event);
        HandleQueuedPointerEvent(new QueuedPointerEvent(null, @event));
        EndEventLoopTurn();
    }

    // A host delivers each event in an event-loop turn of its own, so the microtasks it queued (a default
    // arena win, say) run once every target and route has seen it.
    private void EndEventLoopTurn()
    {
        if (!_flushingPointerEvents)
        {
            EventLoop.FlushMicrotasks();
        }
    }

    /// <summary>
    /// Dart's <c>handlePointerEvent</c>: hands the event to the resampler when resampling is enabled
    /// and dispatches it right away otherwise.
    /// </summary>
    private void HandleQueuedPointerEvent(QueuedPointerEvent queued)
    {
        (RenderView? root, PointerEvent @event) = queued;
        if (ResamplingEnabled)
        {
            if (@event.Kind == PointerDeviceKind.Touch)
            {
                if (!_resamplers.TryGetValue(@event.Device, out PointerEventResampler? resampler))
                {
                    resampler = new PointerEventResampler();
                    _resamplers[@event.Device] = resampler;
                }

                _resamplerRoots[@event.Device] = root;
                resampler.AddEvent(@event);
            }
            else
            {
                HandlePointerEventImmediately(root, @event);
            }

            SampleResampledEvents();
            return;
        }

        StopResampling();
        HandlePointerEventImmediately(root, @event);
    }

    private void SampleResampledEvents()
    {
        if (_samplingResampledEvents)
        {
            return;
        }

        _samplingResampledEvents = true;
        try
        {
            SampleResampledEventsCore();
        }
        finally
        {
            _samplingResampledEvents = false;
        }
    }

    private void SampleResampledEventsCore()
    {
        if (_resamplers.Count == 0)
        {
            StopResamplingTimer();
            _frameTime = default;
            _frameTimeAge = null;
            _frameCallbackScheduled = false;
            _resamplingGeneration++;
            return;
        }

        if (_frameTime == default)
        {
            _frameTime = SamplingClock.Now();
            _frameTimeAge = SamplingClock.Stopwatch();
            _frameTimeAge.Start();
        }

        if (_resamplingTimer?.IsActive != true)
        {
            _resamplingTimer = Timer.Periodic(SamplingInterval, _ => HandleSampleTimeChanged());
        }

        long intervals = _frameTimeAge!.Elapsed.Ticks / SamplingInterval.Ticks;
        DateTime sampleTime = _frameTime
            + TimeSpan.FromTicks(intervals * SamplingInterval.Ticks)
            + SamplingOffset;
        DateTime nextSampleTime = sampleTime + SamplingInterval;
        foreach ((int device, PointerEventResampler resampler) in _resamplers.ToArray())
        {
            RenderView? root = _resamplerRoots[device];
            resampler.Sample(sampleTime, nextSampleTime, @event => DispatchResampledEvent(root, @event));
            if (!resampler.HasPendingEvents && !resampler.IsDown)
            {
                _resamplers.Remove(device);
                _resamplerRoots.Remove(device);
            }
        }

        if (_resamplers.Count == 0)
        {
            StopResamplingTimer();
            _frameTime = default;
            _frameTimeAge = null;
            _frameCallbackScheduled = false;
            _resamplingGeneration++;
        }
        else if (!_frameCallbackScheduled)
        {
            _frameCallbackScheduled = true;
            int generation = _resamplingGeneration;
            SchedulerBinding.Instance.AddPostFrameCallback(_ =>
            {
                if (generation != _resamplingGeneration)
                {
                    return;
                }

                _frameCallbackScheduled = false;
                _frameTime = SamplingClock.Now();
                _frameTimeAge?.Reset();
                // Reset timer to match phase of latest frame callback.
                _resamplingTimer?.Cancel();
                _resamplingTimer = Timer.Periodic(SamplingInterval, _ => HandleSampleTimeChanged());
                if (ResamplingEnabled)
                {
                    SampleResampledEvents();
                }
            }, debugLabel: "Resampler.startTimer");
        }
    }

    private void HandleSampleTimeChanged()
    {
        using EventLoop.FrameworkThreadScope scope = EventLoop.EnterFrameworkThread();
        if (Locked)
        {
            return;
        }

        if (ResamplingEnabled)
        {
            SampleResampledEvents();
        }
        else
        {
            StopResampling();
        }
    }

    private void DispatchResampledEvent(RenderView? root, PointerEvent @event)
    {
        HandlePointerEventImmediately(root, @event);
    }

    private void StopResampling()
    {
        if (_resamplers.Count == 0 && _resamplingTimer is null)
        {
            return;
        }

        _resamplingGeneration++;
        _frameCallbackScheduled = false;
        (RenderView? Root, PointerEventResampler Resampler)[] pending = _resamplers
            .Select(pair => (_resamplerRoots[pair.Key], pair.Value))
            .ToArray();
        _resamplers.Clear();
        _resamplerRoots.Clear();
        foreach ((RenderView? root, PointerEventResampler resampler) in pending)
        {
            resampler.Stop(@event => DispatchResampledEvent(root, @event));
        }

        _frameTime = default;
        _frameTimeAge = null;
        StopResamplingTimer();
    }

    private void StopResamplingTimer()
    {
        _resamplingTimer?.Cancel();
        _resamplingTimer = null;
    }

    /// <summary>
    /// Schedules Dart's <c>cancelPointer</c> before the next queued event. When no event is being
    /// dispatched, the cancellation is delivered in a microtask.
    /// </summary>
    public void CancelPointer(int pointer)
    {
        if (!_pointerRoots.TryGetValue(pointer, out (RenderView? Root, int ViewId) target))
        {
            return;
        }

        var cancel = new PointerCancelEvent(
            pointer: pointer,
            timestampUtc: DateTime.UnixEpoch,
            viewId: target.ViewId);
        bool wasEmpty = _pendingPointerEvents.Count == 0;
        _pendingPointerEvents.AddFirst(new QueuedPointerEvent(target.Root, cancel));
        if (wasEmpty && !Locked && !_flushingPointerEvents)
        {
            EventLoop.ScheduleMicrotask(FlushPointerEventQueue);
        }
    }

    private void FlushPointerEventQueue()
    {
        if (_flushingPointerEvents || Locked)
        {
            return;
        }

        _flushingPointerEvents = true;
        try
        {
            while (_pendingPointerEvents.First is { } first)
            {
                _pendingPointerEvents.RemoveFirst();
                HandleQueuedPointerEvent(first.Value);
            }
        }
        finally
        {
            _flushingPointerEvents = false;
        }
    }

    private void HandlePointerEventImmediately(RenderView? root, PointerEvent @event)
    {
        PointerEventReceived?.Invoke(@event);

        // The engine's own events already carry the delta its packet reported.
        PointerEvent eventWithDelta = root is null ? @event : AttachDelta(@event);
        HitTestResult? result = null;

        if (@event is PointerDownEvent or PointerSignalEvent or PointerHoverEvent or PointerPanZoomStartEvent)
        {
            result = root is null
                ? HitTestInView(@event.Position, @event.ViewId)
                : HitTestInView(root, @event.Position);
            if (@event is PointerDownEvent or PointerPanZoomStartEvent)
            {
                if (_hitTests.ContainsKey(@event.Pointer))
                {
                    throw new AssertionError("A pointer down unexpectedly already has a hit test result.");
                }

                _hitTests[@event.Pointer] = result;
                _pointerRoots[@event.Pointer] = (root, root?.FlutterView.ViewId ?? @event.ViewId);
            }

            if (Constants.KDebugMode && GestureDebug.PrintHitTestResults)
            {
                GestureDebug.Log($"{@event}: {result}");
            }
        }
        else if (@event is PointerUpEvent or PointerCancelEvent or PointerPanZoomEndEvent)
        {
            _hitTests.Remove(@event.Pointer, out result);
            _pointerRoots.Remove(@event.Pointer);
            _lastPositions.Remove(@event.Pointer);
        }
        else if (@event.Down || @event is PointerMoveEvent or PointerPanZoomUpdateEvent)
        {
            _hitTests.TryGetValue(@event.Pointer, out result);
        }

        if (Constants.KDebugMode && GestureDebug.PrintMouseHoverEvents && @event is PointerHoverEvent)
        {
            GestureDebug.Log($"{@event}");
        }

        if (result is not null || @event is PointerAddedEvent or PointerRemovedEvent)
        {
            DispatchEvent(eventWithDelta, result);
        }
    }

    private HitTestResult HitTestInView(RenderView root, Offset position)
    {
        var result = new HitTestResult();
        root.HitTest(result, position);
        result.Add(new HitTestEntry(this));
        return result;
    }

    /// <summary>Delivers events to hit-test targets, reporting one target's failure and continuing.</summary>
    public void DispatchEvent(PointerEvent @event, HitTestResult? hitTestResult)
    {
        MouseTracker.UpdateWithEvent(@event, @event is PointerMoveEvent ? null : hitTestResult);
        if (hitTestResult is null)
        {
            try
            {
                PointerRouter.Route(@event);
            }
            catch (Exception exception)
            {
                ReportDispatchError(exception, @event, null);
            }

            return;
        }

        foreach (HitTestEntry entry in hitTestResult.Path)
        {
            try
            {
                entry.Target.HandleEvent(@event.Transformed(entry.Transform), entry);
            }
            catch (Exception exception)
            {
                ReportDispatchError(exception, @event, entry);
            }
        }
    }

    /// <summary>Dart's final binding-level hit-test target.</summary>
    public void HandleEvent(PointerEvent @event, HitTestEntry entry)
    {
        PointerRouter.Route(@event);
        if (@event is PointerDownEvent or PointerPanZoomStartEvent)
        {
            GestureArena.Close(@event.Pointer);
        }
        else if (@event is PointerUpEvent or PointerPanZoomEndEvent)
        {
            GestureArena.Sweep(@event.Pointer);
        }
        else if (@event is PointerSignalEvent signal)
        {
            PointerSignalResolver.Resolve(signal);
        }
    }

    private static void ReportDispatchError(Exception exception, PointerEvent @event, HitTestEntry? entry)
    {
        FlutterError.ReportError(new FlutterErrorDetailsForPointerEventDispatcher(
            exception,
            stack: exception.StackTrace,
            context: new ErrorDescription(
                entry is null
                    ? "while dispatching a non-hit-tested pointer event"
                    : "while dispatching a pointer event"),
            @event: @event,
            hitTestEntry: entry,
            informationCollector: () =>
            {
                List<DiagnosticsNode> properties =
                [
                    new DiagnosticsProperty<PointerEvent>(
                        "Event",
                        @event,
                        style: DiagnosticsTreeStyle.ErrorProperty),
                ];
                if (entry is not null)
                {
                    properties.Add(new DiagnosticsProperty<IHitTestTarget>(
                        "Target",
                        entry.Target,
                        style: DiagnosticsTreeStyle.ErrorProperty));
                }

                return properties;
            }));
    }

    internal void ScheduleMouseTrackerUpdate()
    {
        RendererBinding.Instance.ScheduleMouseTrackerUpdate();
    }

    /// <summary>Hit-tests the view <paramref name="viewId"/> at <paramref name="position"/>.</summary>
    /// <remarks>
    /// Flutter's <c>HitTestable.hitTestInView</c> into a fresh <see cref="HitTestResult"/>, as
    /// <c>GestureBinding._handlePointerEventImmediately</c> and the native hit-test query do it;
    /// the renderer binding fills the result and adds this binding as the final entry.
    /// </remarks>
    public HitTestResult HitTestInView(Offset position, int viewId)
    {
        var result = new HitTestResult();
        RendererBinding.Instance.HitTestInView(result, position, viewId);
        return result;
    }

    private HitTestResponse HandleHitTest(HitTestRequest request)
    {
        HitTestResult result = HitTestInView(request.Offset, request.ViewId);
        return new HitTestResponse(result.Path.Any(entry => entry.Target is INativeHitTestTarget));
    }

    internal void ResetForTests()
    {
        _resamplingGeneration++;
        StopResamplingTimer();
        _resamplers.Clear();
        _resamplerRoots.Clear();
        _frameTime = default;
        _frameTimeAge = null;
        _frameCallbackScheduled = false;
        _samplingResampledEvents = false;
        ResamplingEnabled = false;
        SamplingOffset = DefaultSamplingOffset;
        SamplingClock = new SamplingClock();
        _hitTests.Clear();
        _lastPositions.Clear();
        _pointerRoots.Clear();
        _pendingPointerEvents.Clear();
        _flushingPointerEvents = false;
        PointerRouter.Reset();
        GestureArena.Reset();
        RendererBinding.Instance.ResetForTests();
    }

    /// <summary>
    /// Gives a host-reported move or hover event the delta Flutter's engine would have computed: the
    /// distance from the pointer's previous position. Every other event type has no settable delta
    /// in Dart, so it is dispatched as reported; a down and a hover still record the position the
    /// next move measures from.
    /// </summary>
    private PointerEvent AttachDelta(PointerEvent @event)
    {
        int pointer = @event.Pointer;
        if (@event.IsResampled)
        {
            _lastPositions[pointer] = @event.Position;
            return @event;
        }

        if (@event is not PointerMoveEvent and not PointerHoverEvent)
        {
            if (@event is PointerDownEvent)
            {
                _lastPositions[pointer] = @event.Position;
            }

            return @event;
        }

        Offset delta = _lastPositions.TryGetValue(pointer, out Offset previousPosition)
            ? @event.Position - previousPosition
            : default;
        _lastPositions[pointer] = @event.Position;
        return delta == @event.Delta ? @event : @event.WithDelta(delta);
    }
}

/// <summary>Dart's error details for one failing pointer event target.</summary>
public class FlutterErrorDetailsForPointerEventDispatcher : FlutterErrorDetails
{
    public FlutterErrorDetailsForPointerEventDispatcher(
        object exception,
        string? stack = null,
        string? library = "gesture library",
        DiagnosticsNode? context = null,
        PointerEvent? @event = null,
        HitTestEntry? hitTestEntry = null,
        InformationCollector? informationCollector = null,
        bool silent = false)
        : base(
            exception,
            stack,
            library,
            context,
            informationCollector: informationCollector,
            silent: silent)
    {
        Event = @event;
        HitTestEntry = hitTestEntry;
    }

    public PointerEvent? Event { get; }

    public HitTestEntry? HitTestEntry { get; }
}
