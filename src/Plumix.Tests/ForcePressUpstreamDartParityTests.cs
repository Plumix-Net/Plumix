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

// Dart parity source: flutter/packages/flutter/test/gestures/force_press_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ForcePressUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "A force press can be recognized")]
    public void AForcePressCanBeRecognized()
    {
        using var tester = new GestureTester();
        // Device specific constants that represent those from the iPhone X
        const double pressureMin = 0.0;
        const double pressureMax = 6.66;

        int started = 0;
        int peaked = 0;
        int updated = 0;
        int ended = 0;

        Offset? startGlobalPosition = null;

        void OnStart(ForcePressDetails details)
        {
            startGlobalPosition = details.GlobalPosition;
            started += 1;
        }

        var force = new ForcePressGestureRecognizer();

        force.OnStart = OnStart;
        force.OnPeak = details => peaked += 1;
        force.OnUpdate = details => updated += 1;
        force.OnEnd = details => ended += 1;

        const int pointerValue = 1;
        var pointer = new TestPointer();
        var down = new PointerDownEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 0.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax);
        pointer.SetDownInfo(down, new Offset(10.0, 10.0));
        force.AddPointer(down);
        tester.CloseArena(pointerValue);

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        // Pressure fed into the test environment simulates the values received directly from the device.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.5,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have not hit the start pressure, so no events should be true.
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.8,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have just hit the start pressure so just the start event should be triggered and one update call should
        // have occurred.
        Assert.Equal(1, started);
        Assert.Equal(0, peaked);
        Assert.Equal(1, updated);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 3.3,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 4.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 5.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have exceeded the start pressure so update should be greater than 0.
        Assert.Equal(1, started);
        Assert.Equal(5, updated);
        Assert.Equal(0, peaked);
        Assert.Equal(0, ended);
        Assert.Equal(new Offset(10.0, 10.0), startGlobalPosition);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 6.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have exceeded the peak pressure so peak pressure should be true.
        Assert.Equal(1, started);
        Assert.Equal(6, updated);
        Assert.Equal(1, peaked);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 3.3,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 4.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 5.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // Update is still called.
        Assert.Equal(1, started);
        Assert.Equal(10, updated);
        Assert.Equal(1, peaked);
        Assert.Equal(0, ended);

        tester.Route(pointer.Up());

        // We have ended the gesture so ended should be true.
        Assert.Equal(1, started);
        Assert.Equal(10, updated);
        Assert.Equal(1, peaked);
        Assert.Equal(1, ended);
    }

    [Fact(DisplayName = "Invalid pressure ranges capabilities are not recognized")]
    public void InvalidPressureRangesCapabilitiesAreNotRecognized()
    {
        using var tester = new GestureTester();
        void TestGestureWithMaxPressure(double pressureMax)
        {
            int started = 0;
            int peaked = 0;
            int updated = 0;
            int ended = 0;

            var force = new ForcePressGestureRecognizer();

            force.OnStart = details => started += 1;
            force.OnPeak = details => peaked += 1;
            force.OnUpdate = details => updated += 1;
            force.OnEnd = details => ended += 1;

            const int pointerValue = 1;
            var pointer = new TestPointer();
            var down = new PointerDownEvent(
                pointer: pointerValue,
                position: new Offset(10.0, 10.0),
                pressure: 0.0,
                pressureMin: 0.0,
                pressureMax: pressureMax);
            pointer.SetDownInfo(down, new Offset(10.0, 10.0));
            force.AddPointer(down);
            tester.CloseArena(pointerValue);

            Assert.Equal(0, started);
            Assert.Equal(0, peaked);
            Assert.Equal(0, updated);
            Assert.Equal(0, ended);

            // Pressure fed into the test environment simulates the values received directly from the device.
            tester.Route(new PointerMoveEvent(
                pointer: pointerValue,
                position: new Offset(10.0, 10.0),
                pressure: 10.0,
                pressureMin: 0.0,
                pressureMax: pressureMax));

            // Regardless of current pressure, this recognizer shouldn't participate or
            // trigger any callbacks.
            Assert.Equal(0, started);
            Assert.Equal(0, peaked);
            Assert.Equal(0, updated);
            Assert.Equal(0, ended);

            tester.Route(pointer.Up());

            // There should still be no callbacks.
            Assert.Equal(0, started);
            Assert.Equal(0, updated);
            Assert.Equal(0, peaked);
            Assert.Equal(0, ended);
        }

        TestGestureWithMaxPressure(0.0);
        TestGestureWithMaxPressure(1.0);
        TestGestureWithMaxPressure(-1.0);
        TestGestureWithMaxPressure(0.5);
    }

    [Fact(DisplayName = "Should recognize drag and not force touch if there is a drag recognizer")]
    public void ShouldRecognizeDragAndNotForceTouchIfThereIsADragRecognizer()
    {
        using var tester = new GestureTester();
        var drag = new PanGestureRecognizer();

        // Device specific constants that represent those from the iPhone X
        const double pressureMin = 0.0;
        const double pressureMax = 6.66;

        int started = 0;
        int peaked = 0;
        int updated = 0;
        int ended = 0;

        var force = new ForcePressGestureRecognizer();

        force.OnStart = _ => started += 1;
        force.OnPeak = _ => peaked += 1;
        force.OnUpdate = _ => updated += 1;
        force.OnEnd = _ => ended += 1;

        int didStartPan = 0;
        drag.OnStart = _ => didStartPan += 1;

        const int pointerValue = 1;
        var pointer = new TestPointer();
        var down = new PointerDownEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressureMin: pressureMin,
            pressureMax: pressureMax);
        pointer.SetDownInfo(down, new Offset(10.0, 10.0));
        force.AddPointer(down);
        drag.AddPointer(down);
        tester.CloseArena(1);

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);
        Assert.Equal(0, didStartPan);

        tester.Route(pointer.Move(new Offset(30.0, 30.0)));
        // moved 20 horizontally and 20 vertically which is 28 total
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);
        Assert.Equal(1, didStartPan);

        // Pressure fed into the test environment simulates the values received directly from the device.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.5,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have not hit the start pressure, so no events should be true.
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);
        Assert.Equal(1, didStartPan);

        // We don't expect any events from the force press recognizer.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 4.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);
        Assert.Equal(1, didStartPan);

        tester.Route(pointer.Up());

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);
        Assert.Equal(1, didStartPan);
    }

    [Fact(DisplayName = "Should call start only once if there is a competing gesture recognizer")]
    public void ShouldCallStartOnlyOnceIfThereIsACompetingGestureRecognizer()
    {
        using var tester = new GestureTester();
        var drag = new PanGestureRecognizer();

        // Device specific constants that represent those from the iPhone X
        const double pressureMin = 0.0;
        const double pressureMax = 6.66;

        int started = 0;
        int peaked = 0;
        int updated = 0;
        int ended = 0;

        var force = new ForcePressGestureRecognizer();

        force.OnStart = _ => started += 1;
        force.OnPeak = _ => peaked += 1;
        force.OnUpdate = _ => updated += 1;
        force.OnEnd = _ => ended += 1;

        int didStartPan = 0;
        drag.OnStart = _ => didStartPan += 1;

        const int pointerValue = 1;
        var pointer = new TestPointer();
        var down = new PointerDownEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressureMin: pressureMin,
            pressureMax: pressureMax);
        pointer.SetDownInfo(down, new Offset(10.0, 10.0));
        force.AddPointer(down);
        drag.AddPointer(down);
        tester.CloseArena(1);

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);
        Assert.Equal(0, didStartPan);

        // Pressure fed into the test environment simulates the values received directly from the device.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 3.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have not hit the start pressure, so no events should be true.
        Assert.Equal(1, started);
        Assert.Equal(0, peaked);
        Assert.Equal(1, updated);
        Assert.Equal(0, ended);
        Assert.Equal(0, didStartPan);

        tester.Route(pointer.Up());

        Assert.Equal(1, started);
        Assert.Equal(0, peaked);
        Assert.Equal(1, updated);
        Assert.Equal(1, ended);
        Assert.Equal(0, didStartPan);
    }

    [Fact(DisplayName = "A force press can be recognized with a custom interpolation function")]
    public void AForcePressCanBeRecognizedWithACustomInterpolationFunction()
    {
        using var tester = new GestureTester();
        // Device specific constants that represent those from the iPhone X
        const double pressureMin = 0.0;
        const double pressureMax = 6.66;

        int started = 0;
        int peaked = 0;
        int updated = 0;
        int ended = 0;

        Offset? startGlobalPosition = null;

        void OnStart(ForcePressDetails details)
        {
            startGlobalPosition = details.GlobalPosition;
            started += 1;
        }

        double InterpolateWithEasing(double min, double max, double t)
        {
            double lerp = (t - min) / (max - min);
            return Curves.EaseIn.Transform(lerp);
        }

        var force = new ForcePressGestureRecognizer(interpolation: InterpolateWithEasing);

        force.OnStart = OnStart;
        force.OnPeak = details => peaked += 1;
        force.OnUpdate = details => updated += 1;
        force.OnEnd = details => ended += 1;

        const int pointerValue = 1;
        var pointer = new TestPointer();
        var down = new PointerDownEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 0.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax);
        pointer.SetDownInfo(down, new Offset(10.0, 10.0));
        force.AddPointer(down);
        tester.CloseArena(pointerValue);

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        // Pressure fed into the test environment simulates the values received directly from the device.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.5,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have not hit the start pressure, so no events should be true.
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.8,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have just hit the start pressure so just the start event should be triggered and one update call should
        // have occurred.
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 3.3,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        Assert.Equal(0, started);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 4.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        Assert.Equal(1, started);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 5.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have exceeded the start pressure so update should be greater than 0.
        Assert.Equal(1, started);
        Assert.Equal(3, updated);
        Assert.Equal(0, peaked);
        Assert.Equal(0, ended);
        Assert.Equal(new Offset(10.0, 10.0), startGlobalPosition);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 6.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have exceeded the peak pressure so peak pressure should be true.
        Assert.Equal(1, started);
        Assert.Equal(4, updated);
        Assert.Equal(0, peaked);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 3.3,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 4.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 6.5,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // Update is still called.
        Assert.Equal(1, started);
        Assert.Equal(8, updated);
        Assert.Equal(1, peaked);
        Assert.Equal(0, ended);

        tester.Route(pointer.Up());

        // We have ended the gesture so ended should be true.
        Assert.Equal(1, started);
        Assert.Equal(8, updated);
        Assert.Equal(1, peaked);
        Assert.Equal(1, ended);
    }

    [Fact(DisplayName = "A pressure outside of the device reported min and max pressure will not give an error")]
    public void APressureOutsideOfTheDeviceReportedMinAndMaxPressureWillNotGiveAnError()
    {
        using var tester = new GestureTester();
        // Device specific constants that represent those from the iPhone X
        const double pressureMin = 0.0;
        const double pressureMax = 6.66;

        int started = 0;
        int peaked = 0;
        int updated = 0;
        int ended = 0;

        var force = new ForcePressGestureRecognizer();

        force.OnStart = _ => started += 1;
        force.OnPeak = _ => peaked += 1;
        force.OnUpdate = _ => updated += 1;
        force.OnEnd = _ => ended += 1;

        const int pointerValue = 1;
        var pointer = new TestPointer();
        var down = new PointerDownEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 0.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax);
        pointer.SetDownInfo(down, new Offset(10.0, 10.0));
        force.AddPointer(down);
        tester.CloseArena(1);

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        // Pressure fed into the test environment simulates the values received directly from the device.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.5,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have not hit the start pressure, so no events should be true.
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        // If the case where the pressure is greater than the max pressure were not handled correctly, this move event
        // would throw an error.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 8.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(pointer.Up());

        Assert.Equal(1, started);
        Assert.Equal(1, peaked);
        Assert.Equal(1, updated);
        Assert.Equal(1, ended);
    }

    [Fact(DisplayName = "A pressure of NAN will not give an error")]
    public void APressureOfNANWillNotGiveAnError()
    {
        using var tester = new GestureTester();
        // Device specific constants that represent those from the iPhone X
        const double pressureMin = 0.0;
        const double pressureMax = 6.66;

        int started = 0;
        int peaked = 0;
        int updated = 0;
        int ended = 0;

        var force = new ForcePressGestureRecognizer();

        force.OnStart = _ => started += 1;
        force.OnPeak = _ => peaked += 1;
        force.OnUpdate = _ => updated += 1;
        force.OnEnd = _ => ended += 1;

        const int pointerValue = 1;
        var pointer = new TestPointer();
        var down = new PointerDownEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 0.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax);
        pointer.SetDownInfo(down, new Offset(10.0, 10.0));
        force.AddPointer(down);
        tester.CloseArena(1);

        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        // Pressure fed into the test environment simulates the values received directly from the device.
        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 2.5,
            pressureMin: pressureMin,
            pressureMax: pressureMax));

        // We have not hit the start pressure, so no events should be true.
        Assert.Equal(0, started);
        Assert.Equal(0, peaked);
        Assert.Equal(0, updated);
        Assert.Equal(0, ended);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 6.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        Assert.Equal(1, peaked);

        tester.Route(new PointerMoveEvent(
            pointer: pointerValue,
            position: new Offset(10.0, 10.0),
            pressure: 0.0 / 0.0,
            pressureMin: pressureMin,
            pressureMax: pressureMax));
        tester.Route(pointer.Up());

        Assert.Equal(1, started);
        Assert.Equal(1, peaked);
        Assert.Equal(1, updated);
        Assert.Equal(1, ended);
    }
}
