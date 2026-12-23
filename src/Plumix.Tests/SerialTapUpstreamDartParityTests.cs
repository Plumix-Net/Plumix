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

// Dart parity source: flutter/packages/flutter/test/gestures/serial_tap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SerialTapUpstreamDartParityTests : UpstreamDartTestBase
{
    private List<string> _events = null!;

    private SerialTapGestureRecognizer _serial = null!;

    private void SetUp()
    {
        _events = [];
        _serial = new SerialTapGestureRecognizer() {
            OnSerialTapDown = (SerialTapDownDetails details) => _events.Add($"down#{details.Count}"),
            OnSerialTapCancel = (SerialTapCancelDetails details) => _events.Add($"cancel#{details.Count}"),
            OnSerialTapUp = (SerialTapUpDetails details) => _events.Add($"up#{details.Count}") };
    }

    private PointerDownEvent _down1 = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));

    private PointerUpEvent _up1 = new PointerUpEvent(pointer: 1, position: new Offset(11.0, 9.0));

    private PointerDownEvent _down6 = new PointerDownEvent(
        pointer: 6,
        position: new Offset(10.0, 10.0),
        buttons: PointerButtons.Secondary);

    private PointerUpEvent _up6 = new PointerUpEvent(pointer: 6, position: new Offset(11.0, 9.0));

    [Fact(DisplayName = "Wins over tap gesture below it in the tree")]
    public void WinsOverTapGestureBelowItInTheTree()
    {
        using var tester = new GestureTester();
        SetUp();
        bool recognizedSingleTap = false;
        bool canceledSingleTap = false;
        var singleTap = new TapGestureRecognizer();
        singleTap.OnTap = () => recognizedSingleTap = true;
        singleTap.OnTapCancel = () => canceledSingleTap = true;

        singleTap.AddPointer(_down1);
        _serial.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Async.Elapse(GestureConstants.PressTimeout);
        // To register the possible single tap.
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
        Assert.False(recognizedSingleTap);
        Assert.True(canceledSingleTap);
    }

    [Fact(DisplayName = "Wins over tap gesture above it in the tree")]
    public void WinsOverTapGestureAboveItInTheTree()
    {
        using var tester = new GestureTester();
        SetUp();
        bool recognizedSingleTap = false;
        bool canceledSingleTap = false;
        var singleTap = new TapGestureRecognizer();
        singleTap.OnTap = () => recognizedSingleTap = true;
        singleTap.OnTapCancel = () => canceledSingleTap = true;

        _serial.AddPointer(_down1);
        singleTap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Async.Elapse(GestureConstants.PressTimeout);
        // To register the possible single tap.
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
        Assert.False(recognizedSingleTap);
        Assert.True(canceledSingleTap);
    }

    [Fact(DisplayName = "Loses to release gesture below it in the tree")]
    public void LosesToReleaseGestureBelowItInTheTree()
    {
        using var tester = new GestureTester();
        SetUp();
        bool recognizedRelease = false;
        var release = new ReleaseGestureRecognizer();
        release.OnRelease = () => recognizedRelease = true;

        release.AddPointer(_down1);
        _serial.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "cancel#1"], _events);
        Assert.True(recognizedRelease);
    }

    [Fact(DisplayName = "Wins over release gesture above it in the tree")]
    public void WinsOverReleaseGestureAboveItInTheTree()
    {
        using var tester = new GestureTester();
        SetUp();
        bool recognizedRelease = false;
        var release = new ReleaseGestureRecognizer();
        release.OnRelease = () => recognizedRelease = true;

        _serial.AddPointer(_down1);
        release.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
        Assert.False(recognizedRelease);
    }

    [Fact(DisplayName = "Fires cancel if competing recognizer declares victory")]
    public void FiresCancelIfCompetingRecognizerDeclaresVictory()
    {
        using var tester = new GestureTester();
        SetUp();
        var winner = new WinningGestureRecognizer();
        winner.AddPointer(_down1);
        _serial.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "cancel#1"], _events);
    }

    [Fact(DisplayName = "Works for non-primary button")]
    public void WorksForNonPrimaryButton()
    {
        using var tester = new GestureTester();
        SetUp();
        _serial.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);
        GestureBinding.Instance.GestureArena.Sweep(6);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    private sealed class WinningGestureRecognizer : PrimaryPointerGestureRecognizer
    {
        public override string DebugDescription => "winner";

        protected override void HandlePrimaryPointer(PointerEvent @event)
        {
            Resolve(GestureDisposition.Accepted);
        }
    }

    private sealed class ReleaseGestureRecognizer : PrimaryPointerGestureRecognizer
    {
        public Action? OnRelease { get; set; }

        public override string DebugDescription => "release";

        protected override void HandlePrimaryPointer(PointerEvent @event)
        {
            if (@event is PointerUpEvent)
            {
                Resolve(GestureDisposition.Accepted);
                OnRelease?.Invoke();
            }
        }
    }
}
