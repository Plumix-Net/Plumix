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

// Dart parity source: flutter/packages/flutter/test/gestures/resampler_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ResamplerUpstreamDartParityTests : UpstreamDartTestBase
{
    private static PointerEvent CreateSimulatedPointerAddedEvent(int timeStampUs, double x, double y)
    {
        return new PointerAddedEvent(timestampUtc: default(DateTime)
            + TimeSpan.FromMicroseconds(timeStampUs), position: new Offset(x, y));
    }

    private static PointerEvent CreateSimulatedPointerRemovedEvent(int timeStampUs, double x, double y)
    {
        return new PointerRemovedEvent(timestampUtc: default(DateTime)
            + TimeSpan.FromMicroseconds(timeStampUs), position: new Offset(x, y));
    }

    private static PointerEvent CreateSimulatedPointerDownEvent(int timeStampUs, double x, double y)
    {
        return new PointerDownEvent(timestampUtc: default(DateTime)
            + TimeSpan.FromMicroseconds(timeStampUs), position: new Offset(x, y));
    }

    private static PointerEvent CreateSimulatedPointerMoveEvent(
        int timeStampUs,
        double x,
        double y,
        double deltaX,
        double deltaY)
    {
        return new PointerMoveEvent(
            timestampUtc: default(DateTime) + TimeSpan.FromMicroseconds(timeStampUs),
            position: new Offset(x, y),
            delta: new Offset(deltaX, deltaY));
    }

    private static PointerEvent CreateSimulatedPointerHoverEvent(
        int timeStampUs,
        double x,
        double y,
        double deltaX,
        double deltaY)
    {
        return new PointerHoverEvent(
            timestampUtc: default(DateTime) + TimeSpan.FromMicroseconds(timeStampUs),
            position: new Offset(x, y),
            delta: new Offset(deltaX, deltaY));
    }

    private static PointerEvent CreateSimulatedPointerUpEvent(int timeStampUs, double x, double y)
    {
        return new PointerUpEvent(timestampUtc: default(DateTime)
            + TimeSpan.FromMicroseconds(timeStampUs), position: new Offset(x, y));
    }

    [Fact(DisplayName = "basic")]
    public void Basic()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 50.0);
        PointerEvent event1 = CreateSimulatedPointerHoverEvent(2000, 10.0, 40.0, 10.0, -10.0);
        PointerEvent event2 = CreateSimulatedPointerDownEvent(2000, 10.0, 40.0);
        PointerEvent event3 = CreateSimulatedPointerMoveEvent(3000, 20.0, 30.0, 10.0, -10.0);
        PointerEvent event4 = CreateSimulatedPointerMoveEvent(4000, 30.0, 20.0, 10.0, -10.0);
        PointerEvent event5 = CreateSimulatedPointerUpEvent(4000, 30.0, 20.0);
        PointerEvent event6 = CreateSimulatedPointerHoverEvent(5000, 40.0, 10.0, 10.0, -10.0);
        PointerEvent event7 = CreateSimulatedPointerHoverEvent(6000, 50.0, 0.0, 10.0, -10.0);
        PointerEvent event8 = CreateSimulatedPointerRemovedEvent(6000, 50.0, 0.0);

        resampler.AddEvent(event0);
        resampler.AddEvent(event1);
        resampler.AddEvent(event2);
        resampler.AddEvent(event3);
        resampler.AddEvent(event4);
        resampler.AddEvent(event5);
        resampler.AddEvent(event6);
        resampler.AddEvent(event7);
        resampler.AddEvent(event8);

        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(500), TimeSpan.Zero, result.Add);

        // No pointer event should have been returned yet.
        Assert.True(result.Count == 0);

        resampler.Sample(TimeSpan.FromMicroseconds(1500), TimeSpan.Zero, result.Add);

        // Add pointer event should have been returned.
        Assert.Equal(1, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(1500), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(5.0, result[0].Position.Dx);
        Assert.Equal(45.0, result[0].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(2500), TimeSpan.Zero, result.Add);

        // Hover and down pointer events should have been returned.
        Assert.Equal(3, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(2500), result[1].TimeStamp);
        Assert.True(result[1] is PointerHoverEvent);
        Assert.Equal(15.0, result[1].Position.Dx);
        Assert.Equal(35.0, result[1].Position.Dy);
        Assert.Equal(10.0, result[1].Delta.Dx);
        Assert.Equal(-10.0, result[1].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(2500), result[2].TimeStamp);
        Assert.True(result[2] is PointerDownEvent);
        Assert.Equal(15.0, result[2].Position.Dx);
        Assert.Equal(35.0, result[2].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(3500), TimeSpan.Zero, result.Add);

        // Move pointer event should have been returned.
        Assert.Equal(4, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(3500), result[3].TimeStamp);
        Assert.True(result[3] is PointerMoveEvent);
        Assert.Equal(25.0, result[3].Position.Dx);
        Assert.Equal(25.0, result[3].Position.Dy);
        Assert.Equal(10.0, result[3].Delta.Dx);
        Assert.Equal(-10.0, result[3].Delta.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(4500), TimeSpan.Zero, result.Add);

        // Move and up pointer events should have been returned.
        Assert.Equal(6, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(4500), result[4].TimeStamp);
        Assert.True(result[4] is PointerMoveEvent);
        Assert.Equal(35.0, result[4].Position.Dx);
        Assert.Equal(15.0, result[4].Position.Dy);
        Assert.Equal(10.0, result[4].Delta.Dx);
        Assert.Equal(-10.0, result[4].Delta.Dy);
        // buttons field needs to be a valid value
        Assert.Equal(PointerButtons.Primary, result[4].Buttons);
        Assert.Equal(TimeSpan.FromMicroseconds(4500), result[5].TimeStamp);
        Assert.True(result[5] is PointerUpEvent);
        Assert.Equal(35.0, result[5].Position.Dx);
        Assert.Equal(15.0, result[5].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(5500), TimeSpan.Zero, result.Add);

        // Hover pointer event should have been returned.
        Assert.Equal(7, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[6].TimeStamp);
        Assert.True(result[6] is PointerHoverEvent);
        Assert.Equal(45.0, result[6].Position.Dx);
        Assert.Equal(5.0, result[6].Position.Dy);
        Assert.Equal(10.0, result[6].Delta.Dx);
        Assert.Equal(-10.0, result[6].Delta.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(6500), TimeSpan.Zero, result.Add);

        // Hover and removed pointer events should have been returned.
        Assert.Equal(9, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(6500), result[7].TimeStamp);
        Assert.True(result[7] is PointerHoverEvent);
        Assert.Equal(50.0, result[7].Position.Dx);
        Assert.Equal(0.0, result[7].Position.Dy);
        Assert.Equal(5.0, result[7].Delta.Dx);
        Assert.Equal(-5.0, result[7].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(6500), result[8].TimeStamp);
        Assert.True(result[8] is PointerRemovedEvent);
        Assert.Equal(50.0, result[8].Position.Dx);
        Assert.Equal(0.0, result[8].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(7500), TimeSpan.Zero, result.Add);

        // No pointer event should have been returned.
        Assert.Equal(9, result.Count);
    }

    [Fact(DisplayName = "stream")]
    public void Stream()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 50.0);
        PointerEvent event1 = CreateSimulatedPointerHoverEvent(2000, 10.0, 40.0, 10.0, -10.0);
        PointerEvent event2 = CreateSimulatedPointerDownEvent(2000, 10.0, 40.0);
        PointerEvent event3 = CreateSimulatedPointerMoveEvent(3000, 20.0, 30.0, 10.0, -10.0);
        PointerEvent event4 = CreateSimulatedPointerMoveEvent(4000, 30.0, 20.0, 10.0, -10.0);
        PointerEvent event5 = CreateSimulatedPointerUpEvent(4000, 30.0, 20.0);
        PointerEvent event6 = CreateSimulatedPointerHoverEvent(5000, 40.0, 10.0, 10.0, -10.0);
        PointerEvent event7 = CreateSimulatedPointerHoverEvent(6000, 50.0, 0.0, 10.0, -10.0);
        PointerEvent event8 = CreateSimulatedPointerRemovedEvent(6000, 50.0, 0.0);

        resampler.AddEvent(event0);

        //
        // Initial sample time a 0.5 ms.
        //
        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(500), TimeSpan.Zero, result.Add);

        // No pointer event should have been returned yet.
        Assert.True(result.Count == 0);

        resampler.AddEvent(event1);
        resampler.AddEvent(event2);

        resampler.Sample(TimeSpan.FromMicroseconds(500), TimeSpan.Zero, result.Add);

        // No pointer event should have been returned yet.
        Assert.True(result.Count == 0);

        //
        // Advance sample time to 1.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(1500), TimeSpan.Zero, result.Add);

        // Added pointer event should have been returned.
        Assert.Equal(1, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(1500), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(5.0, result[0].Position.Dx);
        Assert.Equal(45.0, result[0].Position.Dy);

        resampler.AddEvent(event3);

        resampler.Sample(TimeSpan.FromMicroseconds(1500), TimeSpan.Zero, result.Add);

        // No more pointer events should have been returned.
        Assert.Equal(1, result.Count);

        //
        // Advance sample time to 2.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(2500), TimeSpan.Zero, result.Add);

        // Hover and down pointer events should have been returned.
        Assert.Equal(3, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(2500), result[1].TimeStamp);
        Assert.True(result[1] is PointerHoverEvent);
        Assert.Equal(15.0, result[1].Position.Dx);
        Assert.Equal(35.0, result[1].Position.Dy);
        Assert.Equal(10.0, result[1].Delta.Dx);
        Assert.Equal(-10.0, result[1].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(2500), result[2].TimeStamp);
        Assert.True(result[2] is PointerDownEvent);
        Assert.Equal(15.0, result[2].Position.Dx);
        Assert.Equal(35.0, result[2].Position.Dy);

        resampler.AddEvent(event4);
        resampler.AddEvent(event5);

        resampler.Sample(TimeSpan.FromMicroseconds(2500), TimeSpan.Zero, result.Add);

        // No more pointer events should have been returned.
        Assert.Equal(3, result.Count);

        //
        // Advance sample time to 3.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(3500), TimeSpan.Zero, result.Add);

        // Move pointer event should have been returned.
        Assert.Equal(4, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(3500), result[3].TimeStamp);
        Assert.True(result[3] is PointerMoveEvent);
        Assert.Equal(25.0, result[3].Position.Dx);
        Assert.Equal(25.0, result[3].Position.Dy);
        Assert.Equal(10.0, result[3].Delta.Dx);
        Assert.Equal(-10.0, result[3].Delta.Dy);

        resampler.AddEvent(event6);

        resampler.Sample(TimeSpan.FromMicroseconds(3500), TimeSpan.Zero, result.Add);

        // No more pointer events should have been returned.
        Assert.Equal(4, result.Count);

        //
        // Advance sample time to 4.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(4500), TimeSpan.Zero, result.Add);

        // Move and up pointer events should have been returned.
        Assert.Equal(6, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(4500), result[4].TimeStamp);
        Assert.True(result[4] is PointerMoveEvent);
        Assert.Equal(35.0, result[4].Position.Dx);
        Assert.Equal(15.0, result[4].Position.Dy);
        Assert.Equal(10.0, result[4].Delta.Dx);
        Assert.Equal(-10.0, result[4].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(4500), result[5].TimeStamp);
        Assert.True(result[5] is PointerUpEvent);
        Assert.Equal(35.0, result[5].Position.Dx);
        Assert.Equal(15.0, result[5].Position.Dy);

        resampler.AddEvent(event7);
        resampler.AddEvent(event8);

        resampler.Sample(TimeSpan.FromMicroseconds(4500), TimeSpan.Zero, result.Add);

        // No more pointer events should have been returned.
        Assert.Equal(6, result.Count);

        //
        // Advance sample time to 5.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(5500), TimeSpan.Zero, result.Add);

        // Hover pointer event should have been returned.
        Assert.Equal(7, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[6].TimeStamp);
        Assert.True(result[6] is PointerHoverEvent);
        Assert.Equal(45.0, result[6].Position.Dx);
        Assert.Equal(5.0, result[6].Position.Dy);
        Assert.Equal(10.0, result[6].Delta.Dx);
        Assert.Equal(-10.0, result[6].Delta.Dy);

        //
        // Advance sample time to 6.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(6500), TimeSpan.Zero, result.Add);

        // Hover and removed pointer event should have been returned.
        Assert.Equal(9, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(6500), result[7].TimeStamp);
        Assert.True(result[7] is PointerHoverEvent);
        Assert.Equal(50.0, result[7].Position.Dx);
        Assert.Equal(0.0, result[7].Position.Dy);
        Assert.Equal(5.0, result[7].Delta.Dx);
        Assert.Equal(-5.0, result[7].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(6500), result[8].TimeStamp);
        Assert.True(result[8] is PointerRemovedEvent);
        Assert.Equal(50.0, result[8].Position.Dx);
        Assert.Equal(0.0, result[8].Position.Dy);

        //
        // Advance sample time to 7.5 ms.
        //
        resampler.Sample(TimeSpan.FromMicroseconds(7500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.Equal(9, result.Count);
    }

    [Fact(DisplayName = "advance slowly")]
    public void AdvanceSlowly()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 0.0);
        PointerEvent event1 = CreateSimulatedPointerDownEvent(1000, 0.0, 0.0);
        PointerEvent event2 = CreateSimulatedPointerMoveEvent(2000, 10.0, 0.0, 10.0, 0.0);
        PointerEvent event3 = CreateSimulatedPointerMoveEvent(3000, 20.0, 0.0, 10.0, 0.0);
        PointerEvent event4 = CreateSimulatedPointerUpEvent(3000, 20.0, 0.0);
        PointerEvent event5 = CreateSimulatedPointerRemovedEvent(3000, 20.0, 0.0);

        resampler.AddEvent(event0);
        resampler.AddEvent(event1);
        resampler.AddEvent(event2);
        resampler.AddEvent(event3);
        resampler.AddEvent(event4);
        resampler.AddEvent(event5);

        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(1500), TimeSpan.Zero, result.Add);

        // Added and down pointer events should have been returned.
        Assert.Equal(2, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(1500), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(5.0, result[0].Position.Dx);
        Assert.Equal(0.0, result[0].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(1500), result[1].TimeStamp);
        Assert.True(result[1] is PointerDownEvent);
        Assert.Equal(5.0, result[1].Position.Dx);
        Assert.Equal(0.0, result[1].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(1500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.Equal(2, result.Count);

        resampler.Sample(TimeSpan.FromMicroseconds(1750), TimeSpan.Zero, result.Add);

        // Move pointer event should have been returned.
        Assert.Equal(3, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(1750), result[2].TimeStamp);
        Assert.True(result[2] is PointerMoveEvent);
        Assert.Equal(7.5, result[2].Position.Dx);
        Assert.Equal(0.0, result[2].Position.Dy);
        Assert.Equal(2.5, result[2].Delta.Dx);
        Assert.Equal(0.0, result[2].Delta.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(2000), TimeSpan.Zero, result.Add);

        // Another move pointer event should have been returned.
        Assert.Equal(4, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(2000), result[3].TimeStamp);
        Assert.True(result[3] is PointerMoveEvent);
        Assert.Equal(10.0, result[3].Position.Dx);
        Assert.Equal(0.0, result[3].Position.Dy);
        Assert.Equal(2.5, result[3].Delta.Dx);
        Assert.Equal(0.0, result[3].Delta.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(3000), TimeSpan.Zero, result.Add);

        // Move, up and removed pointer events should have been returned.
        Assert.Equal(7, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(3000), result[4].TimeStamp);
        Assert.True(result[4] is PointerMoveEvent);
        Assert.Equal(20.0, result[4].Position.Dx);
        Assert.Equal(0.0, result[4].Position.Dy);
        Assert.Equal(10.0, result[4].Delta.Dx);
        Assert.Equal(0.0, result[4].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(3000), result[5].TimeStamp);
        Assert.True(result[5] is PointerUpEvent);
        Assert.Equal(20.0, result[5].Position.Dx);
        Assert.Equal(0.0, result[5].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(3000), result[6].TimeStamp);
        Assert.True(result[6] is PointerRemovedEvent);
        Assert.Equal(20.0, result[6].Position.Dx);
        Assert.Equal(0.0, result[6].Position.Dy);
    }

    [Fact(DisplayName = "advance fast")]
    public void AdvanceFast()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 0.0);
        PointerEvent event1 = CreateSimulatedPointerDownEvent(1000, 0.0, 0.0);
        PointerEvent event2 = CreateSimulatedPointerMoveEvent(2000, 5.0, 0.0, 5.0, 0.0);
        PointerEvent event3 = CreateSimulatedPointerMoveEvent(3000, 20.0, 0.0, 15.0, 0.0);
        PointerEvent event4 = CreateSimulatedPointerUpEvent(4000, 30.0, 0.0);
        PointerEvent event5 = CreateSimulatedPointerRemovedEvent(4000, 30.0, 0.0);

        resampler.AddEvent(event0);
        resampler.AddEvent(event1);
        resampler.AddEvent(event2);
        resampler.AddEvent(event3);
        resampler.AddEvent(event4);
        resampler.AddEvent(event5);

        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(2500), TimeSpan.Zero, result.Add);

        // Added and down pointer events should have been returned.
        Assert.Equal(2, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(2500), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(12.5, result[0].Position.Dx);
        Assert.Equal(0.0, result[0].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(2500), result[1].TimeStamp);
        Assert.True(result[1] is PointerDownEvent);
        Assert.Equal(12.5, result[1].Position.Dx);
        Assert.Equal(0.0, result[1].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(5500), TimeSpan.Zero, result.Add);

        // Move, up and removed pointer events should have been returned.
        Assert.Equal(5, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[2].TimeStamp);
        Assert.True(result[2] is PointerMoveEvent);
        Assert.Equal(30.0, result[2].Position.Dx);
        Assert.Equal(0.0, result[2].Position.Dy);
        Assert.Equal(17.5, result[2].Delta.Dx);
        Assert.Equal(0.0, result[2].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[3].TimeStamp);
        Assert.True(result[3] is PointerUpEvent);
        Assert.Equal(30.0, result[3].Position.Dx);
        Assert.Equal(0.0, result[3].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[4].TimeStamp);
        Assert.True(result[4] is PointerRemovedEvent);
        Assert.Equal(30.0, result[4].Position.Dx);
        Assert.Equal(0.0, result[4].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(6500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.Equal(5, result.Count);
    }

    [Fact(DisplayName = "skip")]
    public void Skip()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 0.0);
        PointerEvent event1 = CreateSimulatedPointerDownEvent(1000, 0.0, 0.0);
        PointerEvent event2 = CreateSimulatedPointerMoveEvent(2000, 10.0, 0.0, 10.0, 0.0);
        PointerEvent event3 = CreateSimulatedPointerUpEvent(3000, 10.0, 0.0);
        PointerEvent event4 = CreateSimulatedPointerHoverEvent(4000, 20.0, 0.0, 10.0, 0.0);
        PointerEvent event5 = CreateSimulatedPointerDownEvent(4000, 20.0, 0.0);
        PointerEvent event6 = CreateSimulatedPointerMoveEvent(5000, 30.0, 0.0, 10.0, 0.0);
        PointerEvent event7 = CreateSimulatedPointerUpEvent(5000, 30.0, 0.0);
        PointerEvent event8 = CreateSimulatedPointerRemovedEvent(5000, 30.0, 0.0);

        resampler.AddEvent(event0);
        resampler.AddEvent(event1);
        resampler.AddEvent(event2);
        resampler.AddEvent(event3);
        resampler.AddEvent(event4);
        resampler.AddEvent(event5);
        resampler.AddEvent(event6);
        resampler.AddEvent(event7);
        resampler.AddEvent(event8);

        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(1500), TimeSpan.Zero, result.Add);

        // Added and down pointer events should have been returned.
        Assert.Equal(2, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(1500), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(5.0, result[0].Position.Dx);
        Assert.Equal(0.0, result[0].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(1500), result[1].TimeStamp);
        Assert.True(result[1] is PointerDownEvent);
        Assert.Equal(5.0, result[1].Position.Dx);
        Assert.Equal(0.0, result[1].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(5500), TimeSpan.Zero, result.Add);

        // All remaining pointer events should have been returned.
        Assert.Equal(7, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[2].TimeStamp);
        Assert.True(result[2] is PointerMoveEvent);
        Assert.Equal(30.0, result[2].Position.Dx);
        Assert.Equal(0.0, result[2].Position.Dy);
        Assert.Equal(25.0, result[2].Delta.Dx);
        Assert.Equal(0.0, result[2].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[3].TimeStamp);
        Assert.True(result[3] is PointerUpEvent);
        Assert.Equal(30.0, result[3].Position.Dx);
        Assert.Equal(0.0, result[3].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[4].TimeStamp);
        Assert.True(result[4] is PointerDownEvent);
        Assert.Equal(30.0, result[4].Position.Dx);
        Assert.Equal(0.0, result[4].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[5].TimeStamp);
        Assert.True(result[5] is PointerUpEvent);
        Assert.Equal(30.0, result[5].Position.Dx);
        Assert.Equal(0.0, result[5].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[6].TimeStamp);
        Assert.True(result[6] is PointerRemovedEvent);
        Assert.Equal(30.0, result[6].Position.Dx);
        Assert.Equal(0.0, result[6].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(6500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.Equal(7, result.Count);
    }

    [Fact(DisplayName = "skip all")]
    public void SkipAll()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 0.0);
        PointerEvent event1 = CreateSimulatedPointerDownEvent(1000, 0.0, 0.0);
        PointerEvent event2 = CreateSimulatedPointerMoveEvent(4000, 30.0, 0.0, 30.0, 0.0);
        PointerEvent event3 = CreateSimulatedPointerUpEvent(4000, 30.0, 0.0);
        PointerEvent event4 = CreateSimulatedPointerRemovedEvent(4000, 30.0, 0.0);

        resampler.AddEvent(event0);
        resampler.AddEvent(event1);
        resampler.AddEvent(event2);
        resampler.AddEvent(event3);
        resampler.AddEvent(event4);

        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.True(result.Count == 0);

        resampler.Sample(TimeSpan.FromMicroseconds(5500), TimeSpan.Zero, result.Add);

        // All remaining pointer events should have been returned.
        Assert.Equal(4, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(30.0, result[0].Position.Dx);
        Assert.Equal(0.0, result[0].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[1].TimeStamp);
        Assert.True(result[1] is PointerDownEvent);
        Assert.Equal(30.0, result[1].Position.Dx);
        Assert.Equal(0.0, result[1].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[2].TimeStamp);
        Assert.True(result[2] is PointerUpEvent);
        Assert.Equal(30.0, result[2].Position.Dx);
        Assert.Equal(0.0, result[2].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5500), result[3].TimeStamp);
        Assert.True(result[3] is PointerRemovedEvent);
        Assert.Equal(30.0, result[3].Position.Dx);
        Assert.Equal(0.0, result[3].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(6500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.Equal(4, result.Count);
    }

    [Fact(DisplayName = "stop")]
    public void Stop()
    {
        var resampler = new PointerEventResampler();
        PointerEvent event0 = CreateSimulatedPointerAddedEvent(1000, 0.0, 0.0);
        PointerEvent event1 = CreateSimulatedPointerDownEvent(2000, 0.0, 0.0);
        PointerEvent event2 = CreateSimulatedPointerMoveEvent(3000, 10.0, 0.0, 10.0, 0.0);
        PointerEvent event3 = CreateSimulatedPointerMoveEvent(4000, 20.0, 0.0, 10.0, 0.0);
        PointerEvent event4 = CreateSimulatedPointerUpEvent(4000, 20.0, 0.0);
        PointerEvent event5 = CreateSimulatedPointerRemovedEvent(5000, 20.0, 0.0);

        resampler.AddEvent(event0);
        resampler.AddEvent(event1);
        resampler.AddEvent(event2);
        resampler.AddEvent(event3);
        resampler.AddEvent(event4);
        resampler.AddEvent(event5);

        List<PointerEvent> result = [];

        resampler.Sample(TimeSpan.FromMicroseconds(500), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.True(result.Count == 0);

        resampler.Stop(result.Add);

        // All pointer events should have been returned with original
        // time stamps and positions.
        Assert.Equal(6, result.Count);
        Assert.Equal(TimeSpan.FromMicroseconds(1000), result[0].TimeStamp);
        Assert.True(result[0] is PointerAddedEvent);
        Assert.Equal(0.0, result[0].Position.Dx);
        Assert.Equal(0.0, result[0].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(2000), result[1].TimeStamp);
        Assert.True(result[1] is PointerDownEvent);
        Assert.Equal(0.0, result[1].Position.Dx);
        Assert.Equal(0.0, result[1].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(3000), result[2].TimeStamp);
        Assert.True(result[2] is PointerMoveEvent);
        Assert.Equal(10.0, result[2].Position.Dx);
        Assert.Equal(0.0, result[2].Position.Dy);
        Assert.Equal(10.0, result[2].Delta.Dx);
        Assert.Equal(0.0, result[2].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(4000), result[3].TimeStamp);
        Assert.True(result[3] is PointerMoveEvent);
        Assert.Equal(20.0, result[3].Position.Dx);
        Assert.Equal(0.0, result[3].Position.Dy);
        Assert.Equal(10.0, result[3].Delta.Dx);
        Assert.Equal(0.0, result[3].Delta.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(4000), result[4].TimeStamp);
        Assert.True(result[4] is PointerUpEvent);
        Assert.Equal(20.0, result[4].Position.Dx);
        Assert.Equal(0.0, result[4].Position.Dy);
        Assert.Equal(TimeSpan.FromMicroseconds(5000), result[5].TimeStamp);
        Assert.True(result[5] is PointerRemovedEvent);
        Assert.Equal(20.0, result[5].Position.Dx);
        Assert.Equal(0.0, result[5].Position.Dy);

        resampler.Sample(TimeSpan.FromMicroseconds(10000), TimeSpan.Zero, result.Add);

        // No pointer events should have been returned.
        Assert.Equal(6, result.Count);
    }
}
