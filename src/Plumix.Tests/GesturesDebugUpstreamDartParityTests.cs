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

// Dart parity source: flutter/packages/flutter/test/gestures/debug_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GesturesDebugUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "debugPrintGestureArenaDiagnostics")]
    public void DebugPrintGestureArenaDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEvent @event = null!;
        GestureDebug.PrintGestureArenaDiagnostics = true;
        DebugPrintCallback oldCallback = Print.DebugPrint;
        List<string> log = [];
        Print.DebugPrint = (s, wrapWidth) => log.Add(s ?? "");

        var tap = new TapGestureRecognizer();
        tap.OnTapDown = details => { };
        tap.OnTapUp = details => { };
        tap.OnTap = () => { };
        tap.OnTapCancel = () => { };
        Assert.Empty(log);

        @event = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));
        tap.AddPointer((PointerDownEvent)@event);
        Assert.Equal(2, log.Count);
        Assert.Equal(
            "Gesture arena 1    ❙ ★ Opening new gesture arena.",
            FrameworkDartTester.IgnoringHashCodes(log[0]));
        Assert.Equal(
            "Gesture arena 1    ❙ Adding: TapGestureRecognizer#00000(state: ready, button: 1)",
            FrameworkDartTester.IgnoringHashCodes(log[1]));
        log.Clear();

        GestureBinding.Instance.GestureArena.Close(1);
        Assert.Equal(1, log.Count);
        Assert.Equal("Gesture arena 1    ❙ Closing with 1 member.", FrameworkDartTester.IgnoringHashCodes(log[0]));
        log.Clear();

        GestureBinding.Instance.PointerRouter.Route(((PointerDownEvent)@event));
        Assert.Empty(log);

        @event = new PointerUpEvent(pointer: 1, position: new Offset(12.0, 8.0));
        GestureBinding.Instance.PointerRouter.Route(@event);
        Assert.Empty(log);

        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(2, log.Count);
        Assert.Equal("Gesture arena 1    ❙ Sweeping with 1 member.", FrameworkDartTester.IgnoringHashCodes(log[0]));
        Assert.Equal(
            "Gesture arena 1    ❙ Winner: TapGestureRecognizer#00000(state: ready, finalPosition: Offset(12.0, "
                + "8.0), button: 1)",
            FrameworkDartTester.IgnoringHashCodes(log[1]));
        log.Clear();

        tap.Dispose();
        Assert.Empty(log);

        GestureDebug.PrintGestureArenaDiagnostics = false;
        Print.DebugPrint = oldCallback;
    }

    [DebugOnlyFact(DisplayName = "debugPrintRecognizerCallbacksTrace")]
    public void DebugPrintRecognizerCallbacksTrace()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEvent @event = null!;
        GestureDebug.PrintRecognizerCallbacksTrace = true;
        DebugPrintCallback oldCallback = Print.DebugPrint;
        List<string> log = [];
        Print.DebugPrint = (s, wrapWidth) => log.Add(s ?? "");

        var tap = new TapGestureRecognizer();
        tap.OnTapDown = details => { };
        tap.OnTapUp = details => { };
        tap.OnTap = () => { };
        tap.OnTapCancel = () => { };
        Assert.Empty(log);

        @event = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));
        tap.AddPointer((PointerDownEvent)@event);
        Assert.Empty(log);

        GestureBinding.Instance.GestureArena.Close(1);
        Assert.Empty(log);

        GestureBinding.Instance.PointerRouter.Route(((PointerDownEvent)@event));
        Assert.Empty(log);

        @event = new PointerUpEvent(pointer: 1, position: new Offset(12.0, 8.0));
        GestureBinding.Instance.PointerRouter.Route(@event);
        Assert.Empty(log);

        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(3, log.Count);
        Assert.Equal(
            "TapGestureRecognizer#00000(state: ready, finalPosition: Offset(12.0, 8.0), button: 1) calling "
                + "onTapDown callback.",
            FrameworkDartTester.IgnoringHashCodes(log[0]));
        Assert.Equal(
            "TapGestureRecognizer#00000(state: ready, won arena, finalPosition: Offset(12.0, 8.0), button: 1, sent "
                + "tap down) calling onTapUp callback.",
            FrameworkDartTester.IgnoringHashCodes(log[1]));
        Assert.Equal(
            "TapGestureRecognizer#00000(state: ready, won arena, finalPosition: Offset(12.0, 8.0), button: 1, sent "
                + "tap down) calling onTap callback.",
            FrameworkDartTester.IgnoringHashCodes(log[2]));
        log.Clear();

        tap.Dispose();
        Assert.Empty(log);

        GestureDebug.PrintRecognizerCallbacksTrace = false;
        Print.DebugPrint = oldCallback;
    }

    [DebugOnlyFact(DisplayName = "debugPrintGestureArenaDiagnostics and debugPrintRecognizerCallbacksTrace")]
    public void DebugPrintGestureArenaDiagnosticsAndDebugPrintRecognizerCallbacksTrace()
    {
        using FrameworkDartTester tester = CreateTester();
        PointerEvent @event = null!;
        GestureDebug.PrintGestureArenaDiagnostics = true;
        GestureDebug.PrintRecognizerCallbacksTrace = true;
        DebugPrintCallback oldCallback = Print.DebugPrint;
        List<string> log = [];
        Print.DebugPrint = (s, wrapWidth) => log.Add(s ?? "");

        var tap = new TapGestureRecognizer();
        tap.OnTapDown = details => { };
        tap.OnTapUp = details => { };
        tap.OnTap = () => { };
        tap.OnTapCancel = () => { };
        Assert.Empty(log);

        @event = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));
        tap.AddPointer((PointerDownEvent)@event);
        Assert.Equal(2, log.Count);
        Assert.Equal(
            "Gesture arena 1    ❙ ★ Opening new gesture arena.",
            FrameworkDartTester.IgnoringHashCodes(log[0]));
        Assert.Equal(
            "Gesture arena 1    ❙ Adding: TapGestureRecognizer#00000(state: ready, button: 1)",
            FrameworkDartTester.IgnoringHashCodes(log[1]));
        log.Clear();

        GestureBinding.Instance.GestureArena.Close(1);
        Assert.Equal(1, log.Count);
        Assert.Equal("Gesture arena 1    ❙ Closing with 1 member.", FrameworkDartTester.IgnoringHashCodes(log[0]));
        log.Clear();

        GestureBinding.Instance.PointerRouter.Route(((PointerDownEvent)@event));
        Assert.Empty(log);

        @event = new PointerUpEvent(pointer: 1, position: new Offset(12.0, 8.0));
        GestureBinding.Instance.PointerRouter.Route(@event);
        Assert.Empty(log);

        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(5, log.Count);
        Assert.Equal("Gesture arena 1    ❙ Sweeping with 1 member.", FrameworkDartTester.IgnoringHashCodes(log[0]));
        Assert.Equal(
            "Gesture arena 1    ❙ Winner: TapGestureRecognizer#00000(state: ready, finalPosition: Offset(12.0, "
                + "8.0), button: 1)",
            FrameworkDartTester.IgnoringHashCodes(log[1]));
        Assert.Equal(
            "                   ❙ TapGestureRecognizer#00000(state: ready, finalPosition: Offset(12.0, 8.0), "
                + "button: 1) calling onTapDown callback.",
            FrameworkDartTester.IgnoringHashCodes(log[2]));
        Assert.Equal(
            "                   ❙ TapGestureRecognizer#00000(state: ready, won arena, finalPosition: Offset(12.0, "
                + "8.0), button: 1, sent tap down) calling onTapUp callback.",
            FrameworkDartTester.IgnoringHashCodes(log[3]));
        Assert.Equal(
            "                   ❙ TapGestureRecognizer#00000(state: ready, won arena, finalPosition: Offset(12.0, "
                + "8.0), button: 1, sent tap down) calling onTap callback.",
            FrameworkDartTester.IgnoringHashCodes(log[4]));
        log.Clear();

        tap.Dispose();
        Assert.Empty(log);

        GestureDebug.PrintGestureArenaDiagnostics = false;
        GestureDebug.PrintRecognizerCallbacksTrace = false;
        Print.DebugPrint = oldCallback;
    }

    [DebugOnlyFact(DisplayName = "TapGestureRecognizer _sentTapDown toString")]
    public void TapGestureRecognizerSentTapDownToString()
    {
        var tap = new TapGestureRecognizer();
        tap.OnTap = () => { };
        // Add a callback so that event can be added
        Assert.Equal(
            "TapGestureRecognizer#00000(state: ready)",
            FrameworkDartTester.IgnoringHashCodes(tap.ToString()));
        var @event = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));
        tap.AddPointer(@event);
        InvokeProtected(tap, "DidExceedDeadline");
        Assert.Equal(
            "TapGestureRecognizer#00000(state: possible, button: 1, sent tap down)",
            FrameworkDartTester.IgnoringHashCodes(tap.ToString()));
        GestureBinding.Instance.GestureArena.Close(1);
        tap.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Gesture details debugFillProperties")]
    public void GestureDetailsDebugFillProperties()
    {
        List<(IDiagnosticable, List<string>)> pairs =
        [
            (new DragDownDetails(), ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)"]),
            (
                new DragStartDetails(),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "sourceTimeStamp: null",
                    "kind: null",
                ]),
            (
                new DragUpdateDetails(Offset.Zero, Offset.Zero, Offset.Zero, null),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "sourceTimeStamp: null",
                    "delta: Offset(0.0, 0.0)",
                    "primaryDelta: null",
                ]),
            (
                new DragEndDetails(),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "velocity: Velocity(0.0, 0.0)",
                    "primaryVelocity: null",
                ]),
            (
                new ForcePressDetails(globalPosition: Offset.Zero, pressure: 1.0),
                ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)", "pressure: 1.0"]),
            (
                new LongPressDownDetails(),
                ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)", "kind: null"]),
            (new LongPressStartDetails(), ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)"]),
            (
                new LongPressMoveUpdateDetails(),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "offsetFromOrigin: Offset(0.0, 0.0)",
                    "localOffsetFromOrigin: Offset(0.0, 0.0)",
                ]),
            (
                new LongPressEndDetails(),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "velocity: Velocity(0.0, 0.0)",
                ]),
            (
                new SerialTapDownDetails(kind: PointerDeviceKind.Unknown),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "kind: unknown",
                    "buttons: 0",
                    "count: 1",
                ]),
            (new SerialTapCancelDetails(), ["count: 1"]),
            (
                new SerialTapUpDetails(),
                ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)", "kind: null", "count: 1"]),
            (
                new ScaleStartDetails(),
                [
                    "focalPoint: Offset(0.0, 0.0)",
                    "localFocalPoint: Offset(0.0, 0.0)",
                    "pointerCount: 0",
                    "sourceTimeStamp: null",
                ]),
            (
                new ScaleUpdateDetails(focalPoint: Offset.Zero),
                [
                    "focalPointDelta: Offset(0.0, 0.0)",
                    "focalPoint: Offset(0.0, 0.0)",
                    "localFocalPoint: Offset(0.0, 0.0)",
                    "scale: 1.0",
                    "horizontalScale: 1.0",
                    "verticalScale: 1.0",
                    "rotation: 0.0",
                    "pointerCount: 0",
                    "sourceTimeStamp: null",
                ]),
            (new ScaleEndDetails(), ["velocity: Velocity(0.0, 0.0)", "scaleVelocity: 0.0", "pointerCount: 0"]),
            (
                new TapDownDetails(kind: PointerDeviceKind.Unknown),
                ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)", "kind: unknown"]),
            (
                new TapUpDetails(kind: PointerDeviceKind.Unknown),
                ["globalPosition: Offset(0.0, 0.0)", "localPosition: Offset(0.0, 0.0)", "kind: unknown"]),
            (
                new TapDragDownDetails(globalPosition: Offset.Zero, localPosition: Offset.Zero, consecutiveTapCount: 1),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "kind: null",
                    "consecutiveTapCount: 1",
                ]),
            (
                new TapDragUpDetails(
                    globalPosition: Offset.Zero,
                    localPosition: Offset.Zero,
                    kind: PointerDeviceKind.Unknown,
                    consecutiveTapCount: 1),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "kind: unknown",
                    "consecutiveTapCount: 1",
                ]),
            (
                new TapDragStartDetails(
                    globalPosition: Offset.Zero,
                    localPosition: Offset.Zero,
                    consecutiveTapCount: 1),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "sourceTimeStamp: null",
                    "kind: null",
                    "consecutiveTapCount: 1",
                ]),
            (
                new TapDragUpdateDetails(
                    globalPosition: Offset.Zero,
                    localPosition: Offset.Zero,
                    offsetFromOrigin: Offset.Zero,
                    localOffsetFromOrigin: Offset.Zero,
                    consecutiveTapCount: 1),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "sourceTimeStamp: null",
                    "delta: Offset(0.0, 0.0)",
                    "primaryDelta: null",
                    "kind: null",
                    "offsetFromOrigin: Offset(0.0, 0.0)",
                    "localOffsetFromOrigin: Offset(0.0, 0.0)",
                    "consecutiveTapCount: 1",
                ]),
            (
                new TapDragEndDetails(consecutiveTapCount: 1),
                [
                    "globalPosition: Offset(0.0, 0.0)",
                    "localPosition: Offset(0.0, 0.0)",
                    "velocity: Velocity(0.0, 0.0)",
                    "primaryVelocity: null",
                    "consecutiveTapCount: 1",
                ]),
        ];

        foreach ((IDiagnosticable detail, List<string> expected) in pairs)
        {
            var builder = new DiagnosticPropertiesBuilder();
            detail.DebugFillProperties(builder);
            List<string> description = builder.Properties
                .Where(node => !node.IsFiltered(DiagnosticLevel.Info))
                .Select(node => node.ToString())
                .ToList();
            Assert.Equal(expected, description);
        }
    }
}
