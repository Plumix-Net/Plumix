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

// Dart parity source: flutter/packages/flutter/test/gestures/tap_and_drag_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TapAndDragUpstreamDartParityTests : UpstreamDartTestBase
{
    private List<string> _events = null!;

    private BaseTapAndDragGestureRecognizer _tapAndDrag = null!;

    private void SetUpTapAndPanGestureRecognizer(bool eagerVictoryOnDrag = true)
    {
        _tapAndDrag = new TapAndPanGestureRecognizer() {
            DragStartBehavior = DragStartBehavior.Down,
            EagerVictoryOnDrag = eagerVictoryOnDrag,
            MaxConsecutiveTap = 3,
            OnTapDown = (TapDragDownDetails details) => _events.Add($"down#{details.ConsecutiveTapCount}"),
            OnTapUp = (TapDragUpDetails details) => _events.Add($"up#{details.ConsecutiveTapCount}"),
            OnDragStart = (TapDragStartDetails details) => _events.Add($"panstart#{details.ConsecutiveTapCount}"),
            OnDragUpdate = (TapDragUpdateDetails details) => _events.Add($"panupdate#{details.ConsecutiveTapCount}"),
            OnDragEnd = (TapDragEndDetails details) => _events.Add($"panend#{details.ConsecutiveTapCount}"),
            OnCancel = () => _events.Add("cancel") };
    }

    private void SetUpTapAndHorizontalDragGestureRecognizer(bool eagerVictoryOnDrag = true)
    {
        _tapAndDrag = new TapAndHorizontalDragGestureRecognizer() {
            DragStartBehavior = DragStartBehavior.Down,
            EagerVictoryOnDrag = eagerVictoryOnDrag,
            MaxConsecutiveTap = 3,
            OnTapDown = (TapDragDownDetails details) => _events.Add($"down#{details.ConsecutiveTapCount}"),
            OnTapUp = (TapDragUpDetails details) => _events.Add($"up#{details.ConsecutiveTapCount}"),
            OnDragStart = (TapDragStartDetails details) => _events.Add(
                $"horizontaldragstart#{details.ConsecutiveTapCount}"),
            OnDragUpdate = (TapDragUpdateDetails details) => _events.Add(
                $"horizontaldragupdate#{details.ConsecutiveTapCount}"),
            OnDragEnd = (TapDragEndDetails details) => _events.Add($"horizontaldragend#{details.ConsecutiveTapCount}"),
            OnCancel = () => _events.Add("cancel") };
    }

    private void SetUp()
    {
        _events = [];
    }

    private PointerDownEvent _down1 = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));

    private PointerUpEvent _up1 = new PointerUpEvent(pointer: 1, position: new Offset(11.0, 9.0));

    private PointerDownEvent _down2 = new PointerDownEvent(pointer: 2, position: new Offset(12.0, 12.0));

    private PointerUpEvent _up2 = new PointerUpEvent(pointer: 2, position: new Offset(13.0, 11.0));

    private PointerDownEvent _down5 = new PointerDownEvent(pointer: 5, position: new Offset(10.0, 10.0));

    private PointerMoveEvent _move5 = new PointerMoveEvent(pointer: 5, position: new Offset(25.0, 25.0));

    private PointerUpEvent _up5 = new PointerUpEvent(pointer: 5, position: new Offset(25.0, 25.0));

    [Fact(DisplayName = "Resets if times out in between taps")]
    public void ResetsIfTimesOutInBetweenTaps()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);

        _events.Clear();
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        _tapAndDrag.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);
        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Should recognize drag")]
    public void ShouldRecognizeDrag()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var pointer = new TestPointer(5);
        PointerDownEvent down = pointer.Down(new Offset(10.0, 10.0));
        _tapAndDrag.AddPointer(down);
        tester.CloseArena(5);
        tester.Route(down);
        tester.Route(pointer.Move(new Offset(40.0, 45.0)));
        tester.Route(pointer.Up());
        GestureBinding.Instance.GestureArena.Sweep(5);
        Assert.Equal((string[])["down#1", "panstart#1", "panupdate#1", "panend#1"], _events);
    }

    [Fact(DisplayName = "Recognizer rejects pointer that is not the primary one (FIFO) - before acceptance")]
    public void RecognizerRejectsPointerThatIsNotThePrimaryOneFIFOBeforeAcceptance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down1);
        _tapAndDrag.AddPointer(_down2);
        tester.CloseArena(1);
        tester.Route(_down1);

        tester.CloseArena(2);
        tester.Route(_down2);

        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Calls tap up when the recognizer accepts before handleEvent is called")]
    public void CallsTapUpWhenTheRecognizerAcceptsBeforeHandleEventIsCalled()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        tester.Route(_down1);
        tester.Route(_up1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Recognizer rejects pointer that is not the primary one (FILO) - before acceptance")]
    public void RecognizerRejectsPointerThatIsNotThePrimaryOneFILOBeforeAcceptance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down1);
        _tapAndDrag.AddPointer(_down2);
        tester.CloseArena(1);
        tester.Route(_down1);

        tester.CloseArena(2);
        tester.Route(_down2);

        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Recognizer rejects pointer that is not the primary one (FIFO) - after acceptance")]
    public void RecognizerRejectsPointerThatIsNotThePrimaryOneFIFOAfterAcceptance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);

        _tapAndDrag.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);

        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Recognizer rejects pointer that is not the primary one (FILO) - after acceptance")]
    public void RecognizerRejectsPointerThatIsNotThePrimaryOneFILOAfterAcceptance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);

        _tapAndDrag.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);

        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Recognizer detects tap gesture when pointer does not move past tap tolerance")]
    public void RecognizerDetectsTapGestureWhenPointerDoesNotMovePastTapTolerance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        // In this test the tap has not travelled past the tap tolerance defined by
        // [kDoubleTapTouchSlop]. It is expected for the recognizer to detect a tap
        // and fire drag cancel.
        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName =
        "Recognizer declares self-victory in a non-empty arena when pointer travels minimum distance to be "
        + "considered a drag")]
    public void RecognizerDeclaresSelfVictoryInANonEmptyArenaWhenPointerTravelsMinimumDistanceTo()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var pans = new PanGestureRecognizer();
        pans.OnStart = details => _events.Add("panstart");
        pans.OnUpdate = details => _events.Add("panupdate");
        pans.OnEnd = details => _events.Add("panend");
        pans.OnCancel = () => _events.Add("pancancel");

        var pointer = new TestPointer(5);
        PointerDownEvent downB = pointer.Down(new Offset(10.0, 10.0));
        // When competing against another [DragGestureRecognizer], the recognizer
        // that first in the arena will win after sweep is called.
        _tapAndDrag.AddPointer(downB);
        pans.AddPointer(downB);
        tester.CloseArena(5);
        tester.Route(downB);
        tester.Route(pointer.Move(new Offset(40.0, 45.0)));
        tester.Route(pointer.Up());
        Assert.Equal((string[])["pancancel", "down#1", "panstart#1", "panupdate#1", "panend#1"], _events);
    }

    [Fact(DisplayName =
        "TapAndHorizontalDragGestureRecognizer accepts drag on a pan when the arena has already been won by "
        + "the primary pointer")]
    public void TapAndHorizontalDragGestureRecognizerAcceptsDragOnAPanWhenTheArenaHasAlreadyBeen()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndHorizontalDragGestureRecognizer();

        var pointer = new TestPointer(5);
        PointerDownEvent downB = pointer.Down(new Offset(10.0, 10.0));

        _tapAndDrag.AddPointer(downB);
        tester.CloseArena(5);
        tester.Route(downB);
        tester.Route(pointer.Move(new Offset(25.0, 45.0)));
        tester.Route(pointer.Up());
        Assert.Equal(
            (string[])["down#1", "horizontaldragstart#1", "horizontaldragupdate#1", "horizontaldragend#1"],
            _events);
    }

    [Fact(DisplayName =
        "TapAndHorizontalDragGestureRecognizer loses to VerticalDragGestureRecognizer on a vertical drag")]
    public void TapAndHorizontalDragGestureRecognizerLosesToVerticalDragGestureRecognizerOnAVert()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndHorizontalDragGestureRecognizer();

        var verticalDrag = new VerticalDragGestureRecognizer();
        verticalDrag.OnStart = details => _events.Add("verticalstart");
        verticalDrag.OnUpdate = details => _events.Add("verticalupdate");
        verticalDrag.OnEnd = details => _events.Add("verticalend");
        verticalDrag.OnCancel = () => _events.Add("verticalcancel");

        var pointer = new TestPointer(5);
        PointerDownEvent downB = pointer.Down(new Offset(10.0, 10.0));

        _tapAndDrag.AddPointer(downB);
        verticalDrag.AddPointer(downB);
        tester.CloseArena(5);
        tester.Route(downB);
        tester.Route(pointer.Move(new Offset(10.0, 45.0)));
        tester.Route(pointer.Move(new Offset(10.0, 100.0)));
        tester.Route(pointer.Up());
        Assert.Equal((string[])["verticalstart", "verticalupdate", "verticalend"], _events);
    }

    [Fact(DisplayName = "TapAndPanGestureRecognizer loses to VerticalDragGestureRecognizer on a vertical drag")]
    public void TapAndPanGestureRecognizerLosesToVerticalDragGestureRecognizerOnAVerticalDrag()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var verticalDrag = new VerticalDragGestureRecognizer();
        verticalDrag.OnStart = details => _events.Add("verticalstart");
        verticalDrag.OnUpdate = details => _events.Add("verticalupdate");
        verticalDrag.OnEnd = details => _events.Add("verticalend");
        verticalDrag.OnCancel = () => _events.Add("verticalcancel");

        var pointer = new TestPointer(5);
        PointerDownEvent downB = pointer.Down(new Offset(10.0, 10.0));

        _tapAndDrag.AddPointer(downB);
        verticalDrag.AddPointer(downB);
        tester.CloseArena(5);
        tester.Route(downB);
        tester.Route(pointer.Move(new Offset(10.0, 45.0)));
        tester.Route(pointer.Move(new Offset(10.0, 100.0)));
        tester.Route(pointer.Up());
        Assert.Equal((string[])["verticalstart", "verticalupdate", "verticalend"], _events);
    }

    [Fact(DisplayName =
        "TapAndHorizontalDragGestureRecognizer beats VerticalDragGestureRecognizer on a horizontal drag")]
    public void TapAndHorizontalDragGestureRecognizerBeatsVerticalDragGestureRecognizerOnAHorizo()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndHorizontalDragGestureRecognizer();

        var verticalDrag = new VerticalDragGestureRecognizer();
        verticalDrag.OnStart = details => _events.Add("verticalstart");
        verticalDrag.OnUpdate = details => _events.Add("verticalupdate");
        verticalDrag.OnEnd = details => _events.Add("verticalend");
        verticalDrag.OnCancel = () => _events.Add("verticalcancel");

        var pointer = new TestPointer(5);
        PointerDownEvent downB = pointer.Down(new Offset(10.0, 10.0));

        _tapAndDrag.AddPointer(downB);
        verticalDrag.AddPointer(downB);
        tester.CloseArena(5);
        tester.Route(downB);
        tester.Route(pointer.Move(new Offset(45.0, 10.0)));
        tester.Route(pointer.Up());
        Assert.Equal(
            (string[])
            [
                "verticalcancel",
                "down#1",
                "horizontaldragstart#1",
                "horizontaldragupdate#1",
                "horizontaldragend#1",
            ],
            _events);
    }

    [DebugOnlyFact(DisplayName = "Drag state is properly reset after losing GestureArena")]
    public void DragStateIsProperlyResetAfterLosingGestureArena()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndHorizontalDragGestureRecognizer(eagerVictoryOnDrag: false);
        var horizontalDrag = new HorizontalDragGestureRecognizer();
        horizontalDrag.OnStart = details => _events.Add("basichorizontalstart");
        horizontalDrag.OnUpdate = details => _events.Add("basichorizontalupdate");
        horizontalDrag.OnEnd = details => _events.Add("basichorizontalend");
        horizontalDrag.OnCancel = () => _events.Add("basichorizontalcancel");

        var longpress = new LongPressGestureRecognizer();
        longpress.OnLongPressStart = details => _events.Add("longpressstart");
        longpress.OnLongPressMoveUpdate = details => _events.Add("longpressmoveupdate");
        longpress.OnLongPressEnd = details => _events.Add("longpressend");
        longpress.OnLongPressCancel = () => _events.Add("longpresscancel");

        FlutterErrorDetails? errorDetails = null;
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails = details;

        var pointer = new TestPointer(5);
        PointerDownEvent downB = pointer.Down(new Offset(10.0, 10.0));
        // When competing against another [DragGestureRecognizer], the [TapAndPanGestureRecognizer]
        // will only win when it is the last recognizer in the arena.
        _tapAndDrag.AddPointer(downB);
        horizontalDrag.AddPointer(downB);
        longpress.AddPointer(downB);
        tester.CloseArena(5);
        tester.Route(downB);
        tester.Route(pointer.Move(new Offset(28.1, 10.0)));
        tester.Route(pointer.Up());
        Assert.Equal((string[])["basichorizontalstart", "basichorizontalend"], _events);

        PointerDownEvent downC = pointer.Down(new Offset(10.0, 10.0));
        _tapAndDrag.AddPointer(downC);
        horizontalDrag.AddPointer(downC);
        longpress.AddPointer(downC);
        tester.CloseArena(5);
        tester.Route(downC);
        tester.Route(pointer.Up());
        FlutterError.OnError = oldHandler;
        Assert.Null(errorDetails);
    }

    [Fact(DisplayName =
        "Beats TapGestureRecognizer and DoubleTapGestureRecognizer when the pointer has not moved and this "
        + "recognizer is the first in the arena")]
    public void BeatsTapGestureRecognizerAndDoubleTapGestureRecognizerWhenThePointerHasNotMovedA()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var taps = new TapGestureRecognizer();
        taps.OnTapDown = details => _events.Add("tapdown");
        taps.OnTapUp = details => _events.Add("tapup");
        taps.OnTapCancel = () => _events.Add("tapscancel");

        var doubleTaps = new DoubleTapGestureRecognizer();
        doubleTaps.OnDoubleTapDown = details => _events.Add("doubletapdown");
        doubleTaps.OnDoubleTap = () => _events.Add("doubletapup");
        doubleTaps.OnDoubleTapCancel = () => _events.Add("doubletapcancel");

        _tapAndDrag.AddPointer(_down1);
        taps.AddPointer(_down1);
        doubleTaps.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        // Wait for GestureArena to resolve itself.
        tester.Async.Elapse(GestureConstants.DoubleTapTimeout);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName =
        "Beats TapGestureRecognizer when the pointer has not moved and this recognizer is the first in the arena")]
    public void BeatsTapGestureRecognizerWhenThePointerHasNotMovedAndThisRecognizerIsTheFirstInT()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var taps = new TapGestureRecognizer();
        taps.OnTapDown = details => _events.Add("tapdown");
        taps.OnTapUp = details => _events.Add("tapup");
        taps.OnTapCancel = () => _events.Add("tapscancel");
        _tapAndDrag.AddPointer(_down1);
        taps.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [Fact(DisplayName = "Beats TapGestureRecognizer when the pointer has exceeded the slop tolerance")]
    public void BeatsTapGestureRecognizerWhenThePointerHasExceededTheSlopTolerance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var taps = new TapGestureRecognizer();
        taps.OnTapDown = details => _events.Add("tapdown");
        taps.OnTapUp = details => _events.Add("tapup");
        taps.OnTapCancel = () => _events.Add("tapscancel");

        _tapAndDrag.AddPointer(_down5);
        taps.AddPointer(_down5);
        tester.CloseArena(5);
        tester.Route(_down5);
        tester.Route(_move5);
        tester.Route(_up5);
        GestureBinding.Instance.GestureArena.Sweep(5);
        Assert.Equal((string[])["down#1", "panstart#1", "panend#1"], _events);

        _events.Clear();
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        taps.AddPointer(_down1);
        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["tapdown", "tapup"], _events);
    }

    [Fact(DisplayName =
        "Ties with PanGestureRecognizer when pointer has not met sufficient global distance to be a drag")]
    public void TiesWithPanGestureRecognizerWhenPointerHasNotMetSufficientGlobalDistanceToBeADra()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        var pans = new PanGestureRecognizer();
        pans.OnStart = details => _events.Add("panstart");
        pans.OnUpdate = details => _events.Add("panupdate");
        pans.OnEnd = details => _events.Add("panend");
        pans.OnCancel = () => _events.Add("pancancel");

        _tapAndDrag.AddPointer(_down5);
        pans.AddPointer(_down5);
        tester.CloseArena(5);
        tester.Route(_down5);
        tester.Route(_move5);
        tester.Route(_up5);
        GestureBinding.Instance.GestureArena.Sweep(5);
        Assert.Equal((string[])["pancancel"], _events);
    }

    [Fact(DisplayName = "Defaults to drag when pointer dragged past slop tolerance")]
    public void DefaultsToDragWhenPointerDraggedPastSlopTolerance()
    {
        using var tester = new GestureTester();
        SetUp();
        SetUpTapAndPanGestureRecognizer();

        _tapAndDrag.AddPointer(_down5);
        tester.CloseArena(5);
        tester.Route(_down5);
        tester.Route(_move5);
        tester.Route(_up5);
        GestureBinding.Instance.GestureArena.Sweep(5);
        Assert.Equal((string[])["down#1", "panstart#1", "panend#1"], _events);

        _events.Clear();
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1", "up#1"], _events);
    }

    [DebugOnlyFact(DisplayName = "Does not call onDragEnd if not provided")]
    public void DoesNotCallOnDragEndIfNotProvided()
    {
        using var tester = new GestureTester();
        SetUp();
        _tapAndDrag = new TapAndDragGestureRecognizer() {
            DragStartBehavior = DragStartBehavior.Down,
            MaxConsecutiveTap = 3,
            OnTapDown = (TapDragDownDetails details) => _events.Add($"down#{details.ConsecutiveTapCount}") };

        FlutterErrorDetails? errorDetails = null;
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails = details;
        AddTearDown(() => FlutterError.OnError = oldHandler);

        _tapAndDrag.AddPointer(_down5);
        tester.CloseArena(5);
        tester.Route(_down5);
        tester.Route(_move5);
        tester.Route(_up5);
        GestureBinding.Instance.GestureArena.Sweep(5);
        Assert.Equal((string[])["down#1"], _events);

        Assert.Null(errorDetails);

        _events.Clear();
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        _tapAndDrag.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal((string[])["down#1"], _events);
    }

    [Fact(DisplayName = "Contains correct positions in the drag end details")]
    public void ContainsCorrectPositionsInTheDragEndDetails()
    {
        using var tester = new GestureTester();
        SetUp();
        TapDragEndDetails tapDragEndDetails = null!;
        _tapAndDrag = new TapAndHorizontalDragGestureRecognizer() {
            DragStartBehavior = DragStartBehavior.Down,
            EagerVictoryOnDrag = true,
            MaxConsecutiveTap = 3,
            OnDragEnd = (TapDragEndDetails details) => tapDragEndDetails = details };

        var pointer = new TestPointer(5);
        PointerDownEvent pointerDown = pointer.Down(new Offset(10.0, 10.0));

        _tapAndDrag.AddPointer(pointerDown);
        tester.CloseArena(pointer.Pointer);
        tester.Route(pointerDown);
        tester.Route(pointer.Move(new Offset(50.0, 20.0)));
        tester.Route(pointer.Move(new Offset(90.0, 30.0)));
        tester.Route(pointer.Move(new Offset(120.0, 45.0)));
        tester.Route(pointer.Up());

        Assert.Equal(new Offset(120.0, 45.0), tapDragEndDetails.GlobalPosition);
    }
}
