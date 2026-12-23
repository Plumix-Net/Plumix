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

// Dart parity source: flutter/packages/flutter/test/gestures/gesture_binding_resample_event_on_widget_test.dart
// (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GestureBindingResampleEventOnWidgetUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PointerEvent resampling on a widget")]
    public void PointerEventResamplingOnAWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        TimeSpan CurrentTestFrameTime() => GestureBinding.Instance.SamplingClock.Now() - default(DateTime);
        void RequestFrame() => SchedulerBinding.Instance.ScheduleFrameCallback(_ => { });
        TimeSpan epoch = CurrentTestFrameTime();
        var packet = new PointerDataPacket(
            data:
            [
                new PointerData(viewId: tester.View.ViewId, change: PointerChange.Add, timeStamp: epoch),
                new PointerData(viewId: tester.View.ViewId, change: PointerChange.Down, timeStamp: epoch),
                new PointerData(
                    viewId: tester.View.ViewId,
                    change: PointerChange.Move,
                    physicalX: 15.0,
                    timeStamp: epoch + TimeSpan.FromMilliseconds(10)),
                new PointerData(
                    viewId: tester.View.ViewId,
                    change: PointerChange.Move,
                    physicalX: 30.0,
                    timeStamp: epoch + TimeSpan.FromMilliseconds(20)),
                new PointerData(
                    viewId: tester.View.ViewId,
                    change: PointerChange.Move,
                    physicalX: 45.0,
                    timeStamp: epoch + TimeSpan.FromMilliseconds(30)),
                new PointerData(
                    viewId: tester.View.ViewId,
                    change: PointerChange.Move,
                    physicalX: 50.0,
                    timeStamp: epoch + TimeSpan.FromMilliseconds(40)),
                new PointerData(
                    viewId: tester.View.ViewId,
                    change: PointerChange.Up,
                    physicalX: 60.0,
                    timeStamp: epoch + TimeSpan.FromMilliseconds(40)),
                new PointerData(
                    viewId: tester.View.ViewId,
                    change: PointerChange.Remove,
                    physicalX: 60.0,
                    timeStamp: epoch + TimeSpan.FromMilliseconds(40)),
            ]);

        List<PointerEvent> events = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Listener(
                onPointerDown: @event => events.Add(@event),
                onPointerMove: @event => events.Add(@event),
                onPointerUp: @event => events.Add(@event),
                child: new Text("test"))));

        // The tester's view stands for one the engine added.
        PlatformDispatcher.Instance.AddView(tester.View);
        AddTearDown(() => PlatformDispatcher.Instance.RemoveView(tester.View));
        AddTearDown(GestureBinding.Instance.ResetForTests);
        GestureBinding.Instance.ResamplingEnabled = true;
        var kSamplingOffset = TimeSpan.FromMilliseconds(-5);
        GestureBinding.Instance.SamplingOffset = kSamplingOffset;
        PlatformDispatcher.Instance.OnPointerDataPacket!.Invoke(packet);
        Assert.Equal(0, events.Count);

        RequestFrame();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.Equal(1, events.Count);
        Assert.IsAssignableFrom<PointerDownEvent>(events[0]);
        Assert.Equal(CurrentTestFrameTime() + kSamplingOffset, events[0].TimeStamp);
        Assert.Equal(new Offset(7.5 / tester.View.DevicePixelRatio, 0.0), events[0].Position);

        // Now the system time is epoch + 20ms
        RequestFrame();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.Equal(2, events.Count);
        Assert.Equal(CurrentTestFrameTime() + kSamplingOffset, events[1].TimeStamp);
        Assert.IsAssignableFrom<PointerMoveEvent>(events[1]);
        Assert.Equal(new Offset(22.5 / tester.View.DevicePixelRatio, 0.0), events[1].Position);
        Assert.Equal(new Offset(15.0 / tester.View.DevicePixelRatio, 0.0), events[1].Delta);

        // Now the system time is epoch + 30ms
        RequestFrame();
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.Equal(4, events.Count);
        Assert.Equal(CurrentTestFrameTime() + kSamplingOffset, events[2].TimeStamp);
        Assert.IsAssignableFrom<PointerMoveEvent>(events[2]);
        Assert.Equal(new Offset(37.5 / tester.View.DevicePixelRatio, 0.0), events[2].Position);
        Assert.Equal(new Offset(15.0 / tester.View.DevicePixelRatio, 0.0), events[2].Delta);
        Assert.Equal(CurrentTestFrameTime() + kSamplingOffset, events[3].TimeStamp);
        Assert.IsAssignableFrom<PointerUpEvent>(events[3]);
    }

    [Fact(DisplayName = "Timer should be canceled when resampling stopped")]
    public void TimerShouldBeCanceledWhenResamplingStopped()
    {
        using FrameworkDartTester tester = CreateTester();
        // A timer will be started when event's timeStamp is larger than sampleTime.
        var packet = new PointerDataPacket(
            data: [new PointerData(timeStamp: DateTime.UtcNow - default(DateTime))]);
        GestureBinding.Instance.ResamplingEnabled = true;
        PlatformDispatcher.Instance.OnPointerDataPacket!.Invoke(packet);

        // Expected to stop resampling, but the timer keeps active if _timer?.cancel() not be called.
        GestureBinding.Instance.ResamplingEnabled = false;
    }
}
