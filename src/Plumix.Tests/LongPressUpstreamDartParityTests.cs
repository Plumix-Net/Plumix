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

// Dart parity source: flutter/packages/flutter/test/gestures/long_press_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LongPressUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly PointerDownEvent Down = new PointerDownEvent(pointer: 5, position: new Offset(10.0, 10.0));

    private static readonly PointerUpEvent Up = new PointerUpEvent(pointer: 5, position: new Offset(11.0, 9.0));

    private static readonly PointerMoveEvent Move = new PointerMoveEvent(
        pointer: 5,
        position: new Offset(100.0, 200.0));

    private static readonly PointerDownEvent Down2 = new PointerDownEvent(
        pointer: 6,
        position: new Offset(10.0, 10.0));

    private static readonly PointerUpEvent Up2 = new PointerUpEvent(pointer: 6, position: new Offset(11.0, 9.0));

    private static readonly PointerDownEvent Down3 = new PointerDownEvent(
        pointer: 7,
        position: new Offset(30.0, 30.0),
        buttons: PointerButtons.Secondary);

    private LongPressGestureRecognizer _gesture = null!;

    private List<string> _recognized = null!;

    private void SetUpHandlers()
    {
        _gesture.OnLongPressDown = details => _recognized.Add("down");
        _gesture.OnLongPressCancel = () => _recognized.Add("cancel");
        _gesture.OnLongPress = () => _recognized.Add("start");
        _gesture.OnLongPressMoveUpdate = details => _recognized.Add("move");
        _gesture.OnLongPressUp = () => _recognized.Add("end");
    }

    private void LongPressSetUp()
    {
        _recognized = [];
        _gesture = new LongPressGestureRecognizer();
        SetUpHandlers();
    }

    [Fact(DisplayName = "Long press Should recognize long press")]
    public void ShouldRecognizeLongPress()
    {
        using var tester = new GestureTester();
        LongPressSetUp();
        _gesture.AddPointer(Down);
        tester.CloseArena(5);
        Assert.Equal((string[])[], _recognized);
        tester.Route(Down);
        Assert.Equal((string[])["down"], _recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal((string[])["down"], _recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(700));
        Assert.Equal((string[])["down", "start"], _recognized);
        _gesture.Dispose();
        Assert.Equal((string[])["down", "start"], _recognized);
    }

    [Fact(DisplayName = "Long press Moving after accept is ok")]
    public void MovingAfterAcceptIsOk()
    {
        using var tester = new GestureTester();
        LongPressSetUp();
        _gesture.AddPointer(Down);
        tester.CloseArena(5);
        Assert.Equal((string[])[], _recognized);
        tester.Route(Down);
        Assert.Equal((string[])["down"], _recognized);
        tester.Async.Elapse(TimeSpan.FromSeconds(1));
        Assert.Equal((string[])["down", "start"], _recognized);
        tester.Route(Move);
        Assert.Equal((string[])["down", "start", "move"], _recognized);
        tester.Route(Up);
        Assert.Equal((string[])["down", "start", "move", "end"], _recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal((string[])["down", "start", "move", "end"], _recognized);
        _gesture.Dispose();
        Assert.Equal((string[])["down", "start", "move", "end"], _recognized);
    }

    [Fact(DisplayName = "Long press Should recognize both tap down and long press")]
    public void ShouldRecognizeBothTapDownAndLongPress()
    {
        using var tester = new GestureTester();
        LongPressSetUp();
        var tap = new TapGestureRecognizer();
        tap.OnTapDown = _ => _recognized.Add("tap_down");

        tap.AddPointer(Down);
        _gesture.AddPointer(Down);
        tester.CloseArena(5);
        Assert.Equal((string[])[], _recognized);
        tester.Route(Down);
        Assert.Equal((string[])["down"], _recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal((string[])["down", "tap_down"], _recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(700));
        Assert.Equal((string[])["down", "tap_down", "start"], _recognized);
        tap.Dispose();
        _gesture.Dispose();
        Assert.Equal((string[])["down", "tap_down", "start"], _recognized);
    }

    [Fact(DisplayName = "Long press Drag start delayed by microtask")]
    public void DragStartDelayedByMicrotask()
    {
        using var tester = new GestureTester();
        LongPressSetUp();
        var drag = new HorizontalDragGestureRecognizer();
        bool isDangerousStack = false;
        drag.OnStart = details =>
        {
            Assert.False(isDangerousStack);
            _recognized.Add("drag_start");
        };

        drag.AddPointer(Down);
        _gesture.AddPointer(Down);
        tester.CloseArena(5);
        Assert.Equal((string[])[], _recognized);
        tester.Route(Down);
        Assert.Equal((string[])["down"], _recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal((string[])["down"], _recognized);
        isDangerousStack = true;
        _gesture.Dispose();
        isDangerousStack = false;
        Assert.Equal((string[])["down", "cancel"], _recognized);
        tester.Async.FlushMicrotasks();
        Assert.Equal((string[])["down", "cancel", "drag_start"], _recognized);
        drag.Dispose();
    }

    [Fact(DisplayName = "Long press non-allowed pointer does not inadvertently reset the recognizer")]
    public void NonAllowedPointerDoesNotInadvertentlyResetTheRecognizer()
    {
        using var tester = new GestureTester();
        LongPressSetUp();
        _gesture = new LongPressGestureRecognizer() { SupportedDevices = new HashSet<PointerDeviceKind>(
            (PointerDeviceKind[])[PointerDeviceKind.Touch]) };
        SetUpHandlers();

        // Accept a long-press gesture
        _gesture.AddPointer(Down);
        tester.CloseArena(5);
        tester.Route(Down);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(500));
        Assert.Equal((string[])["down", "start"], _recognized);

        // Add a non-allowed pointer (doesn't match the kind filter)
        _gesture.AddPointer(new PointerDownEvent(
            pointer: 101,
            kind: PointerDeviceKind.Mouse,
            position: new Offset(10.0, 10.0)));
        Assert.Equal((string[])["down", "start"], _recognized);

        // Moving the primary pointer should result in a normal event
        tester.Route(new PointerMoveEvent(pointer: 5, position: new Offset(15.0, 15.0)));
        Assert.Equal((string[])["down", "start", "move"], _recognized);
        _gesture.Dispose();
    }

    private LongPressGestureRecognizer _longPressDragGesture = null!;

    private Offset? _longPressDragUpdate;

    private List<string> _longPressDragRecognized = null!;

    private void LongPressDragSetUpHandlers()
    {
        _longPressDragGesture.OnLongPressDown = details => _longPressDragRecognized.Add("down");
        _longPressDragGesture.OnLongPressCancel = () => _longPressDragRecognized.Add("cancel");
        _longPressDragGesture.OnLongPress = () => _longPressDragRecognized.Add("start");
        _longPressDragGesture.OnLongPressMoveUpdate = details =>
        {
            _longPressDragRecognized.Add("move");
            _longPressDragUpdate = details.GlobalPosition;
        };
        _longPressDragGesture.OnLongPressUp = () => _longPressDragRecognized.Add("end");
    }

    private void LongPressDragSetUp()
    {
        _longPressDragGesture = new LongPressGestureRecognizer();
        LongPressDragSetUpHandlers();
        _longPressDragRecognized = [];
    }

    [Fact(DisplayName = "long press drag Should recognize long press down")]
    public void ShouldRecognizeLongPressDown()
    {
        using var tester = new GestureTester();
        LongPressDragSetUp();
        _longPressDragGesture.AddPointer(Down);
        tester.CloseArena(5);
        Assert.Equal((string[])[], _longPressDragRecognized);
        tester.Route(Down);
        Assert.Equal((string[])["down"], _longPressDragRecognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal((string[])["down"], _longPressDragRecognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(700));
        Assert.Equal((string[])["down", "start"], _longPressDragRecognized);
        _longPressDragGesture.Dispose();
        Assert.Equal((string[])["down", "start"], _longPressDragRecognized);
    }

    private PointerMoveEvent _moveR = new PointerMoveEvent(
        pointer: 5,
        buttons: PointerButtons.Secondary,
        position: new Offset(10.0, 10.0));

    private LongPressGestureRecognizer _enforceConsistentButtonRestrictionGesture = null!;

    private readonly List<string> _enforceConsistentButtonRestrictionRecognized = [];

    private void EnforceConsistentButtonRestrictionSetUp()
    {
        _enforceConsistentButtonRestrictionGesture = new LongPressGestureRecognizer() {
            OnLongPressDown = (LongPressDownDetails details) => _enforceConsistentButtonRestrictionRecognized.Add(
                "down"),
            OnLongPressCancel = () => _enforceConsistentButtonRestrictionRecognized.Add("cancel"),
            OnLongPressStart = (LongPressStartDetails details) => _enforceConsistentButtonRestrictionRecognized.Add(
                "start"),
            OnLongPressEnd = (LongPressEndDetails details) => _enforceConsistentButtonRestrictionRecognized.Add(
                "end") };
    }

    private void EnforceConsistentButtonRestrictionTearDown()
    {
        _enforceConsistentButtonRestrictionGesture.Dispose();
        _enforceConsistentButtonRestrictionRecognized.Clear();
    }

    [Fact(DisplayName =
        "Enforce consistent-button restriction: Buttons change after acceptance should not prevent the next "
        + "long press")]
    public void ButtonsChangeAfterAcceptanceShouldNotPreventTheNextLongPress()
    {
        using var tester = new GestureTester();
        EnforceConsistentButtonRestrictionSetUp();
        AddTearDown(EnforceConsistentButtonRestrictionTearDown);
        // First press
        _enforceConsistentButtonRestrictionGesture.AddPointer(Down);
        tester.CloseArena(Down.Pointer);
        tester.Route(Down);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        tester.Route(_moveR);
        tester.Route(Up);
        _enforceConsistentButtonRestrictionRecognized.Clear();

        // Second press
        _enforceConsistentButtonRestrictionGesture.AddPointer(Down2);
        tester.CloseArena(Down2.Pointer);
        tester.Route(Down2);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        Assert.Equal((string[])["down", "start"], _enforceConsistentButtonRestrictionRecognized);
        _enforceConsistentButtonRestrictionRecognized.Clear();

        tester.Route(Up2);
        Assert.Equal((string[])["end"], _enforceConsistentButtonRestrictionRecognized);
    }

    [Fact(DisplayName = "Can filter long press based on device kind")]
    public void CanFilterLongPressBasedOnDeviceKind()
    {
        using var tester = new GestureTester();
        var mouseLongPress = new LongPressGestureRecognizer() { SupportedDevices = new HashSet<PointerDeviceKind>(
            (PointerDeviceKind[])[PointerDeviceKind.Mouse]) };

        bool mouseLongPressDown = false;
        mouseLongPress.OnLongPress = () => mouseLongPressDown = true;

        var mouseDown = new PointerDownEvent(
            pointer: 5,
            position: new Offset(10.0, 10.0),
            kind: PointerDeviceKind.Mouse);
        var touchDown = new PointerDownEvent(pointer: 5, position: new Offset(10.0, 10.0));

        // Touch events shouldn't be recognized.
        mouseLongPress.AddPointer(touchDown);
        tester.CloseArena(5);
        Assert.False(mouseLongPressDown);
        tester.Route(touchDown);
        Assert.False(mouseLongPressDown);
        tester.Async.Elapse(TimeSpan.FromSeconds(2));
        Assert.False(mouseLongPressDown);

        // Mouse events are still recognized.
        mouseLongPress.AddPointer(mouseDown);
        tester.CloseArena(5);
        Assert.False(mouseLongPressDown);
        tester.Route(mouseDown);
        Assert.False(mouseLongPressDown);
        tester.Async.Elapse(TimeSpan.FromSeconds(2));
        Assert.True(mouseLongPressDown);

        mouseLongPress.Dispose();
    }

    private readonly List<string> _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized = [];

    private TapGestureRecognizer _tapPrimary = null!;

    private TapGestureRecognizer _tapSecondary = null!;

    private LongPressGestureRecognizer _longPress = null!;

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp()
    {
        _tapPrimary = new TapGestureRecognizer() { OnTapDown =
                (TapDownDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
            "tapPrimary") };
        _tapSecondary = new TapGestureRecognizer() { OnSecondaryTapDown =
                (TapDownDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
            "tapSecondary") };
        _longPress = new LongPressGestureRecognizer(
            ) { OnLongPressStart = _ => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
            "longPress") };
    }

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown()
    {
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Clear();
        _tapPrimary.Dispose();
        _tapSecondary.Dispose();
        _longPress.Dispose();
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary long press "
        + "recognizer does not form competition with a secondary tap recognizer")]
    public void APrimaryLongPressRecognizerDoesNotFormCompetitionWithASecondaryTapRecognizer()
    {
        using var tester = new GestureTester();
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        _longPress.AddPointer(Down3);
        _tapSecondary.AddPointer(Down3);
        tester.CloseArena(Down3.Pointer);

        tester.Route(Down3);
        Assert.Equal(
            (string[])["tapSecondary"],
            _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary long press "
        + "recognizer forms competition with a primary tap recognizer")]
    public void APrimaryLongPressRecognizerFormsCompetitionWithAPrimaryTapRecognizer()
    {
        using var tester = new GestureTester();
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        _longPress.AddPointer(Down);
        _tapPrimary.AddPointer(Down);
        tester.CloseArena(Down.Pointer);

        tester.Route(Down);
        Assert.Equal((string[])[], _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);

        tester.Route(Up);
        Assert.Equal((string[])["tapPrimary"], _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);
    }

    [Fact(DisplayName = "A secondary long press should not trigger primary")]
    public void ASecondaryLongPressShouldNotTriggerPrimary()
    {
        using var tester = new GestureTester();
        List<string> recognized = [];
        var longPress = new LongPressGestureRecognizer();
        longPress.OnLongPressStart = details => recognized.Add("primaryStart");
        longPress.OnLongPress = () => recognized.Add("primary");
        longPress.OnLongPressMoveUpdate = details => recognized.Add("primaryUpdate");
        longPress.OnLongPressEnd = details => recognized.Add("primaryEnd");
        longPress.OnLongPressUp = () => recognized.Add("primaryUp");

        var down2 = new PointerDownEvent(
            pointer: 2,
            buttons: PointerButtons.Secondary,
            position: new Offset(30.0, 30.0));

        var move2 = new PointerMoveEvent(
            pointer: 2,
            buttons: PointerButtons.Secondary,
            position: new Offset(100.0, 200.0));

        var up2 = new PointerUpEvent(pointer: 2, position: new Offset(100.0, 201.0));

        longPress.AddPointer(down2);
        tester.CloseArena(2);
        tester.Route(down2);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(700));
        tester.Route(move2);
        tester.Route(up2);
        Assert.Equal((string[])[], recognized);
        longPress.Dispose();
        recognized.Clear();
    }

    [Fact(DisplayName = "A tertiary long press should not trigger primary or secondary")]
    public void ATertiaryLongPressShouldNotTriggerPrimaryOrSecondary()
    {
        using var tester = new GestureTester();
        List<string> recognized = [];
        var longPress = new LongPressGestureRecognizer();
        longPress.OnLongPressStart = details => recognized.Add("primaryStart");
        longPress.OnLongPress = () => recognized.Add("primary");
        longPress.OnLongPressMoveUpdate = details => recognized.Add("primaryUpdate");
        longPress.OnLongPressEnd = details => recognized.Add("primaryEnd");
        longPress.OnLongPressUp = () => recognized.Add("primaryUp");
        longPress.OnSecondaryLongPressStart = details => recognized.Add("secondaryStart");
        longPress.OnSecondaryLongPress = () => recognized.Add("secondary");
        longPress.OnSecondaryLongPressMoveUpdate = details => recognized.Add("secondaryUpdate");
        longPress.OnSecondaryLongPressEnd = details => recognized.Add("secondaryEnd");
        longPress.OnSecondaryLongPressUp = () => recognized.Add("secondaryUp");

        var down2 = new PointerDownEvent(
            pointer: 2,
            buttons: PointerButtons.Tertiary,
            position: new Offset(30.0, 30.0));

        var move2 = new PointerMoveEvent(
            pointer: 2,
            buttons: PointerButtons.Tertiary,
            position: new Offset(100.0, 200.0));

        var up2 = new PointerUpEvent(pointer: 2, position: new Offset(100.0, 201.0));

        longPress.AddPointer(down2);
        tester.CloseArena(2);
        tester.Route(down2);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(700));
        tester.Route(move2);
        tester.Route(up2);
        Assert.Equal((string[])[], recognized);
        longPress.Dispose();
        recognized.Clear();
    }

    [Fact(DisplayName = "Switching buttons mid-stream does not fail to send \"end\" event")]
    public void SwitchingButtonsMidStreamDoesNotFailToSendEndEvent()
    {
        using var tester = new GestureTester();
        List<string> recognized = [];
        var longPress = new LongPressGestureRecognizer();
        longPress.OnLongPressStart = details => recognized.Add("primaryStart");
        longPress.OnLongPressEnd = details => recognized.Add("primaryEnd");

        var down4 = new PointerDownEvent(pointer: 8, position: new Offset(10.0, 10.0));

        var move4 = new PointerMoveEvent(
            pointer: 8,
            position: new Offset(100.0, 200.0),
            buttons: PointerButtons.Primary | PointerButtons.Secondary);

        var up4 = new PointerUpEvent(
            pointer: 8,
            position: new Offset(100.0, 200.0),
            buttons: PointerButtons.Secondary);

        longPress.AddPointer(down4);
        tester.CloseArena(4);
        tester.Route(down4);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        recognized.Add("two seconds later...");
        tester.Route(move4);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        recognized.Add("two more seconds later...");
        tester.Route(up4);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        Assert.Equal(
            (string[])["primaryStart", "two seconds later...", "two more seconds later...", "primaryEnd"],
            recognized);
        longPress.Dispose();
    }

    [Fact(DisplayName = "Switching buttons mid-stream does not fail to send \"end\" event (alternative sequence)")]
    public void SwitchingButtonsMidStreamDoesNotFailToSendEndEventAlternativeSequence()
    {
        using var tester = new GestureTester();
        // This reproduces sequences seen on macOS.
        List<string> recognized = [];
        var longPress = new LongPressGestureRecognizer();
        longPress.OnLongPressStart = details => recognized.Add("primaryStart");
        longPress.OnLongPressEnd = details => recognized.Add("primaryEnd");

        var down5 = new PointerDownEvent(pointer: 9, position: new Offset(10.0, 10.0));

        var move5a = new PointerMoveEvent(pointer: 9, position: new Offset(100.0, 200.0), buttons: (PointerButtons)3);

        var move5b = new PointerMoveEvent(pointer: 9, position: new Offset(100.0, 200.0), buttons: (PointerButtons)2);

        var up5 = new PointerUpEvent(pointer: 9, position: new Offset(100.0, 200.0));

        longPress.AddPointer(down5);
        tester.CloseArena(4);
        tester.Route(down5);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        recognized.Add("two seconds later...");
        tester.Route(move5a);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        recognized.Add("two more seconds later...");
        tester.Route(move5b);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        recognized.Add("two more seconds later still...");
        tester.Route(up5);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        Assert.Equal(
            (string[])
            [
                "primaryStart",
                "two seconds later...",
                "two more seconds later...",
                "two more seconds later still...",
                "primaryEnd",
            ],
            recognized);
        longPress.Dispose();
    }
}
