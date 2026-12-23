using Plumix.Gestures;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/test/gestures/gesture_tester.dart

namespace Plumix.Tests;

/// <summary>Dart's <c>GestureTester</c>: drives recognizers through the arena and the router in fake time.</summary>
internal sealed class GestureTester : IDisposable
{
    public GestureTester()
    {
        GestureBinding.Instance.ResetForTests();
        Async = new FakeAsyncClock();
    }

    public FakeAsyncClock Async { get; }

    public void CloseArena(int pointer) => GestureBinding.Instance.GestureArena.Close(pointer);

    public void Route(PointerEvent @event)
    {
        GestureBinding.Instance.PointerRouter.Route(@event);
        Async.FlushMicrotasks();
    }

    public void Dispose() => Async.Dispose();
}

/// <summary>package:fake_async's <c>FakeAsync</c> over the timers and microtasks of the event loop.</summary>
internal sealed class FakeAsyncClock : IDisposable
{
    private readonly FakeGestureTimers _timers = new();

    /// <summary>Dart's <c>FakeAsync().run</c>.</summary>
    public void Run(Action<FakeAsyncClock> body) => body(this);

    public void Elapse(TimeSpan duration)
    {
        FlushMicrotasks();
        _timers.Elapse(duration);
        FlushMicrotasks();
    }

    public void FlushMicrotasks() => EventLoop.FlushMicrotasks();

    public void Dispose() => _timers.Dispose();
}

/// <summary>Pointer times as Dart's <c>Duration</c>s: the framework spells them as UTC dates from zero.</summary>
internal static class GestureTimeExtensions
{
    extension(PointerEvent @event)
    {
        public TimeSpan TimeStamp => @event.TimestampUtc - default(DateTime);
    }

    public static void AddPosition(this VelocityTracker tracker, TimeSpan time, Offset position) =>
        tracker.AddPosition(default(DateTime) + time, position);

    public static void Sample(
        this PointerEventResampler resampler,
        TimeSpan sampleTime,
        TimeSpan nextSampleTime,
        Action<PointerEvent> callback) =>
        resampler.Sample(default(DateTime) + sampleTime, default(DateTime) + nextSampleTime, callback);
}
