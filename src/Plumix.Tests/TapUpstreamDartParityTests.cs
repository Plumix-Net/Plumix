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

// Dart parity source: flutter/packages/flutter/test/gestures/tap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TapUpstreamDartParityTests : UpstreamDartTestBase
{
    private PointerDownEvent _down1 = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));

    private PointerUpEvent _up1 = new PointerUpEvent(pointer: 1, position: new Offset(11.0, 9.0));

    private PointerDownEvent _down2 = new PointerDownEvent(pointer: 2, position: new Offset(30.0, 30.0));

    private PointerUpEvent _up2 = new PointerUpEvent(pointer: 2, position: new Offset(31.0, 29.0));

    [Fact(DisplayName = "Should recognize tap")]
    public void ShouldRecognizeTap()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        bool tapRecognized = false;
        tap.OnTap = () => tapRecognized = true;

        tap.AddPointer(_down1);
        tester.CloseArena(1);
        Assert.False(tapRecognized);
        tester.Route(_down1);
        Assert.False(tapRecognized);

        tester.Route(_up1);
        Assert.True(tapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.True(tapRecognized);

        tap.Dispose();
    }

    [Fact(DisplayName = "Should recognize tap for supported devices only")]
    public void ShouldRecognizeTapForSupportedDevicesOnly()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer() { SupportedDevices = new HashSet<PointerDeviceKind>(
            (PointerDeviceKind[])[PointerDeviceKind.Mouse, PointerDeviceKind.Stylus]) };

        bool tapRecognized = false;
        tap.OnTap = () => tapRecognized = true;
        var touchDown = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));
        var touchUp = new PointerUpEvent(pointer: 1, position: new Offset(11.0, 9.0));

        tap.AddPointer(touchDown);
        tester.CloseArena(1);
        Assert.False(tapRecognized);
        tester.Route(touchDown);
        Assert.False(tapRecognized);

        tester.Route(touchUp);
        Assert.False(tapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.False(tapRecognized);

        var mouseDown = new PointerDownEvent(
            kind: PointerDeviceKind.Mouse,
            pointer: 1,
            position: new Offset(10.0, 10.0));
        var mouseUp = new PointerUpEvent(kind: PointerDeviceKind.Mouse, pointer: 1, position: new Offset(11.0, 9.0));

        tap.AddPointer(mouseDown);
        tester.CloseArena(1);
        Assert.False(tapRecognized);
        tester.Route(mouseDown);
        Assert.False(tapRecognized);

        tester.Route(mouseUp);
        Assert.True(tapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.True(tapRecognized);

        tapRecognized = false;

        var stylusDown = new PointerDownEvent(
            kind: PointerDeviceKind.Stylus,
            pointer: 1,
            position: new Offset(10.0, 10.0));
        var stylusUp = new PointerUpEvent(kind: PointerDeviceKind.Stylus, pointer: 1, position: new Offset(11.0, 9.0));

        tap.AddPointer(stylusDown);
        tester.CloseArena(1);
        Assert.False(tapRecognized);
        tester.Route(stylusDown);
        Assert.False(tapRecognized);

        tester.Route(stylusUp);
        Assert.True(tapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.True(tapRecognized);

        tap.Dispose();
    }

    [Fact(DisplayName = "Details contain the correct device kind")]
    public void DetailsContainTheCorrectDeviceKind()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        TapDownDetails? lastDownDetails = null;
        TapUpDetails? lastUpDetails = null;

        tap.OnTapDown = details => lastDownDetails = details;
        tap.OnTapUp = details => lastUpDetails = details;

        var mouseDown = new PointerDownEvent(pointer: 1, kind: PointerDeviceKind.Mouse);
        var mouseUp = new PointerUpEvent(pointer: 1, kind: PointerDeviceKind.Mouse);

        tap.AddPointer(mouseDown);
        tester.CloseArena(1);
        tester.Route(mouseDown);
        Assert.Equal(PointerDeviceKind.Mouse, lastDownDetails?.Kind);

        tester.Route(mouseUp);
        Assert.Equal(PointerDeviceKind.Mouse, lastUpDetails?.Kind);

        tap.Dispose();
    }

    [Fact(DisplayName = "No duplicate tap events")]
    public void NoDuplicateTapEvents()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        int tapsRecognized = 0;
        tap.OnTap = () => tapsRecognized++;

        tap.AddPointer(_down1);
        tester.CloseArena(1);
        Assert.Equal(0, tapsRecognized);
        tester.Route(_down1);
        Assert.Equal(0, tapsRecognized);

        tester.Route(_up1);
        Assert.Equal(1, tapsRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(1, tapsRecognized);

        tap.AddPointer(_down1);
        tester.CloseArena(1);
        Assert.Equal(1, tapsRecognized);
        tester.Route(_down1);
        Assert.Equal(1, tapsRecognized);

        tester.Route(_up1);
        Assert.Equal(2, tapsRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(2, tapsRecognized);

        tap.Dispose();
    }

    [Fact(DisplayName = "Should not recognize two overlapping taps (FIFO)")]
    public void ShouldNotRecognizeTwoOverlappingTapsFIFO()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        int tapsRecognized = 0;
        tap.OnTap = () => tapsRecognized++;

        tap.AddPointer(_down1);
        tester.CloseArena(1);
        Assert.Equal(0, tapsRecognized);
        tester.Route(_down1);
        Assert.Equal(0, tapsRecognized);

        tap.AddPointer(_down2);
        tester.CloseArena(2);
        Assert.Equal(0, tapsRecognized);
        tester.Route(_down1);
        Assert.Equal(0, tapsRecognized);

        tester.Route(_up1);
        Assert.Equal(1, tapsRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(1, tapsRecognized);

        tester.Route(_up2);
        Assert.Equal(1, tapsRecognized);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.Equal(1, tapsRecognized);

        tap.Dispose();
    }

    [Fact(DisplayName = "Should not recognize two overlapping taps (FILO)")]
    public void ShouldNotRecognizeTwoOverlappingTapsFILO()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        int tapsRecognized = 0;
        tap.OnTap = () => tapsRecognized++;

        tap.AddPointer(_down1);
        tester.CloseArena(1);
        Assert.Equal(0, tapsRecognized);
        tester.Route(_down1);
        Assert.Equal(0, tapsRecognized);

        tap.AddPointer(_down2);
        tester.CloseArena(2);
        Assert.Equal(0, tapsRecognized);
        tester.Route(_down1);
        Assert.Equal(0, tapsRecognized);

        tester.Route(_up2);
        Assert.Equal(0, tapsRecognized);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.Equal(0, tapsRecognized);

        tester.Route(_up1);
        Assert.Equal(1, tapsRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Equal(1, tapsRecognized);

        tap.Dispose();
    }

    [Fact(DisplayName = "Should yield to other arena members")]
    public void ShouldYieldToOtherArenaMembers()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        bool tapRecognized = false;
        tap.OnTap = () => tapRecognized = true;

        tap.AddPointer(_down1);
        var member = new TestGestureArenaMember();
        GestureArenaEntry entry = GestureBinding.Instance.GestureArena.Add(1, member);
        GestureBinding.Instance.GestureArena.Hold(1);
        tester.CloseArena(1);
        Assert.False(tapRecognized);
        tester.Route(_down1);
        Assert.False(tapRecognized);

        tester.Route(_up1);
        Assert.False(tapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.False(tapRecognized);

        entry.Resolve(GestureDisposition.Accepted);
        Assert.False(tapRecognized);

        tap.Dispose();
    }

    [Fact(DisplayName = "Should trigger on release of held arena")]
    public void ShouldTriggerOnReleaseOfHeldArena()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        bool tapRecognized = false;
        tap.OnTap = () => tapRecognized = true;

        tap.AddPointer(_down1);
        var member = new TestGestureArenaMember();
        GestureArenaEntry entry = GestureBinding.Instance.GestureArena.Add(1, member);
        GestureBinding.Instance.GestureArena.Hold(1);
        tester.CloseArena(1);
        Assert.False(tapRecognized);
        tester.Route(_down1);
        Assert.False(tapRecognized);

        tester.Route(_up1);
        Assert.False(tapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.False(tapRecognized);

        entry.Resolve(GestureDisposition.Rejected);
        tester.Async.FlushMicrotasks();
        Assert.True(tapRecognized);

        tap.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Should log exceptions from callbacks")]
    public void ShouldLogExceptionsFromCallbacks()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        tap.OnTap = () => throw new Exception("test");

        FlutterExceptionHandler? previousErrorHandler = FlutterError.OnError;
        bool gotError = false;
        FlutterError.OnError = details => gotError = true;

        tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        Assert.False(gotError);

        tester.Route(_up1);
        Assert.True(gotError);

        FlutterError.OnError = previousErrorHandler;
        tap.Dispose();
    }

    [DebugOnlyFact(DisplayName = "onTapCancel should show reason in the proper format")]
    public void OnTapCancelShouldShowReasonInTheProperFormat()
    {
        using var tester = new GestureTester();
        var tap = new TapGestureRecognizer();

        tap.OnTapCancel = () => throw new Exception("test");

        FlutterExceptionHandler? previousErrorHandler = FlutterError.OnError;
        bool gotError = false;
        FlutterError.OnError = details =>
        {
            Assert.True(details.ToString().Contains("\"spontaneous onTapCancel\""));
            gotError = true;
        };

        const int pointer = 1;
        tap.AddPointer(new PointerDownEvent(pointer: pointer));
        tester.CloseArena(pointer);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(500));
        tester.Route(new PointerCancelEvent(pointer: pointer));

        Assert.True(gotError);

        FlutterError.OnError = previousErrorHandler;
        tap.Dispose();
    }

    [Fact(DisplayName = "No duplicate tap events")]
    public void NoDuplicateTapEvents2()
    {
        using var tester = new GestureTester();
        var tapA = new TapGestureRecognizer();
        var tapB = new TapGestureRecognizer();

        List<string> log = [];
        tapA.OnTapDown = details => log.Add("tapA onTapDown");
        tapA.OnTapUp = details => log.Add("tapA onTapUp");
        tapA.OnTap = () => log.Add("tapA onTap");
        tapA.OnTapCancel = () => log.Add("tapA onTapCancel");
        tapB.OnTapDown = details => log.Add("tapB onTapDown");
        tapB.OnTapUp = details => log.Add("tapB onTapUp");
        tapB.OnTap = () => log.Add("tapB onTap");
        tapB.OnTapCancel = () => log.Add("tapB onTapCancel");

        log.Add("start");
        tapA.AddPointer(_down1);
        log.Add("added 1 to A");
        tapB.AddPointer(_down1);
        log.Add("added 1 to B");
        tester.CloseArena(1);
        log.Add("closed 1");
        tester.Route(_down1);
        log.Add("routed 1 down");
        tester.Route(_up1);
        log.Add("routed 1 up");
        GestureBinding.Instance.GestureArena.Sweep(1);
        log.Add("swept 1");
        tapA.AddPointer(_down2);
        log.Add("down 2 to A");
        tapB.AddPointer(_down2);
        log.Add("down 2 to B");
        tester.CloseArena(2);
        log.Add("closed 2");
        tester.Route(_down2);
        log.Add("routed 2 down");
        tester.Route(_up2);
        log.Add("routed 2 up");
        GestureBinding.Instance.GestureArena.Sweep(2);
        log.Add("swept 2");
        tapA.Dispose();
        log.Add("disposed A");
        tapB.Dispose();
        log.Add("disposed B");

        Assert.Equal(
            (string[])
            [
                "start",
                "added 1 to A",
                "added 1 to B",
                "closed 1",
                "routed 1 down",
                "routed 1 up",
                "tapA onTapDown",
                "tapA onTapUp",
                "tapA onTap",
                "swept 1",
                "down 2 to A",
                "down 2 to B",
                "closed 2",
                "routed 2 down",
                "routed 2 up",
                "tapA onTapDown",
                "tapA onTapUp",
                "tapA onTap",
                "swept 2",
                "disposed A",
                "disposed B",
            ],
            log);
    }

    [Fact(DisplayName = "PointerCancelEvent after exceeding deadline cancels tap")]
    public void PointerCancelEventAfterExceedingDeadlineCancelsTap()
    {
        using var tester = new GestureTester();
        var down = new PointerDownEvent(pointer: 5, position: new Offset(10.0, 10.0));
        var cancel = new PointerCancelEvent(pointer: 5, position: new Offset(10.0, 10.0));

        var tap = new TapGestureRecognizer();
        var drag = new HorizontalDragGestureRecognizer();
        drag.OnStart = _ => { };

        List<string> recognized = [];
        tap.OnTapDown = _ => recognized.Add("down");
        tap.OnTapUp = _ => recognized.Add("up");
        tap.OnTap = () => recognized.Add("tap");
        tap.OnTapCancel = () => recognized.Add("cancel");

        tap.AddPointer(down);
        drag.AddPointer(down);
        tester.CloseArena(5);
        tester.Route(down);
        Assert.Equal((string[])[], recognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(1000));
        Assert.Equal((string[])["down"], recognized);
        tester.Route(cancel);
        Assert.Equal((string[])["down", "cancel"], recognized);

        tap.Dispose();
        drag.Dispose();
    }

    private PointerMoveEvent _move1lr = new PointerMoveEvent(
        pointer: 1,
        position: new Offset(10.0, 10.0),
        buttons: PointerButtons.Primary | PointerButtons.Secondary);

    private PointerMoveEvent _move1r = new PointerMoveEvent(
        pointer: 1,
        position: new Offset(10.0, 10.0),
        buttons: PointerButtons.Secondary);

    private readonly List<string> _recognized = [];

    private TapGestureRecognizer _tap = null!;

    private void EnforceConsistentButtonRestrictionSetUp()
    {
        _tap = new TapGestureRecognizer() {
            OnTapDown = (TapDownDetails details) => _recognized.Add("down"),
            OnTapUp = (TapUpDetails details) => _recognized.Add("up"),
            OnTapCancel = () => _recognized.Add("cancel") };
    }

    private void EnforceConsistentButtonRestrictionTearDown()
    {
        _tap.Dispose();
        _recognized.Clear();
    }

    [Fact(DisplayName =
        "Enforce consistent-button restriction: changing buttons before TapDown should cancel gesture "
        + "without sending cancel")]
    public void ChangingButtonsBeforeTapDownShouldCancelGestureWithoutSendingCancel()
    {
        using var tester = new GestureTester();
        EnforceConsistentButtonRestrictionSetUp();
        AddTearDown(EnforceConsistentButtonRestrictionTearDown);
        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        Assert.Equal((string[])[], _recognized);

        tester.Route(_move1lr);
        Assert.Equal((string[])[], _recognized);

        tester.Route(_move1r);
        Assert.Equal((string[])[], _recognized);

        tester.Route(_up1);
        Assert.Equal((string[])[], _recognized);

        _tap.Dispose();
    }

    private readonly List<string> _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized = [];

    private TapGestureRecognizer _primary = null!;

    private TapGestureRecognizer _primary2 = null!;

    private TapGestureRecognizer _secondary = null!;

    private TapGestureRecognizer _tertiary = null!;

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp()
    {
        _primary = new TapGestureRecognizer() {
            OnTapDown =
                (TapDownDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "primaryDown"),
            OnTapUp =
                (TapUpDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "primaryUp"),
            OnTapCancel = () => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "primaryCancel") };
        _primary2 = new TapGestureRecognizer() {
            OnTapDown =
                (TapDownDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "primary2Down"),
            OnTapUp =
                (TapUpDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "primary2Up"),
            OnTapCancel = () => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "primary2Cancel") };
        _secondary = new TapGestureRecognizer() {
            OnSecondaryTapDown =
                (TapDownDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "secondaryDown"),
            OnSecondaryTapUp =
                (TapUpDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "secondaryUp"),
            OnSecondaryTapCancel = () => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "secondaryCancel") };
        _tertiary = new TapGestureRecognizer() {
            OnTertiaryTapDown =
                (TapDownDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "tertiaryDown"),
            OnTertiaryTapUp =
                (TapUpDetails details) => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "tertiaryUp"),
            OnTertiaryTapCancel = () => _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Add(
                "tertiaryCancel") };
    }

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown()
    {
        _primary.Dispose();
        _primary2.Dispose();
        _secondary.Dispose();
        _tertiary.Dispose();
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Clear();
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary tap recognizer does "
        + "not form competition with a tertiary tap recognizer")]
    public void APrimaryTapRecognizerDoesNotFormCompetitionWithATertiaryTapRecognizer()
    {
        using var tester = new GestureTester();
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        _primary.AddPointer(_down1);
        _tertiary.AddPointer(_down1);
        tester.CloseArena(1);

        tester.Route(_down1);
        Assert.Equal((string[])["primaryDown"], _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);
        _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized.Clear();

        tester.Route(_up1);
        Assert.Equal((string[])["primaryUp"], _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary tap recognizer forms "
        + "competition with another primary tap recognizer")]
    public void APrimaryTapRecognizerFormsCompetitionWithAnotherPrimaryTapRecognizer()
    {
        using var tester = new GestureTester();
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        _primary.AddPointer(_down1);
        _primary2.AddPointer(_down1);
        tester.CloseArena(1);

        tester.Route(_down1);
        Assert.Equal((string[])[], _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(500));
        Assert.Equal(
            (string[])["primaryDown", "primary2Down"],
            _recognizersListeningOnDifferentButtonsDoNotFormCompetitionRecognized);
    }

    private readonly List<string> _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized = [];

    private TapGestureRecognizer _gesturesOfDifferentButtonsTriggerCorrectCallbacksTap = null!;

    private PointerCancelEvent _cancel1 = new PointerCancelEvent(pointer: 1);

    private void GesturesOfDifferentButtonsTriggerCorrectCallbacksSetUp()
    {
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksTap = new TapGestureRecognizer() {
            OnTapDown = (TapDownDetails details) => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "primaryDown"),
            OnTap = () => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add("primary"),
            OnTapUp = (TapUpDetails details) => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "primaryUp"),
            OnTapCancel = () => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add("primaryCancel"),
            OnSecondaryTapDown =
                (TapDownDetails details) => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "secondaryDown"),
            OnSecondaryTapUp =
                (TapUpDetails details) => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "secondaryUp"),
            OnSecondaryTapCancel = () => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "secondaryCancel"),
            OnTertiaryTapDown =
                (TapDownDetails details) => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "tertiaryDown"),
            OnTertiaryTapUp =
                (TapUpDetails details) => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "tertiaryUp"),
            OnTertiaryTapCancel = () => _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Add(
                "tertiaryCancel") };
    }

    private void GesturesOfDifferentButtonsTriggerCorrectCallbacksTearDown()
    {
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Clear();
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksTap.Dispose();
    }

    [Fact(DisplayName =
        "Gestures of different buttons trigger correct callbacks: A primary tap should trigger primary callbacks")]
    public void APrimaryTapShouldTriggerPrimaryCallbacks()
    {
        using var tester = new GestureTester();
        GesturesOfDifferentButtonsTriggerCorrectCallbacksSetUp();
        AddTearDown(GesturesOfDifferentButtonsTriggerCorrectCallbacksTearDown);
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksTap.AddPointer(_down1);
        tester.CloseArena(_down1.Pointer);
        Assert.Equal((string[])[], _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(500));
        Assert.Equal((string[])["primaryDown"], _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized);
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Clear();

        tester.Route(_up1);
        Assert.Equal((string[])["primaryUp", "primary"], _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized);
        GestureBinding.Instance.GestureArena.Sweep(_down1.Pointer);
    }

    [Fact(DisplayName =
        "Gestures of different buttons trigger correct callbacks: A primary tap cancel trigger primary callbacks")]
    public void APrimaryTapCancelTriggerPrimaryCallbacks()
    {
        using var tester = new GestureTester();
        GesturesOfDifferentButtonsTriggerCorrectCallbacksSetUp();
        AddTearDown(GesturesOfDifferentButtonsTriggerCorrectCallbacksTearDown);
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksTap.AddPointer(_down1);
        tester.CloseArena(_down1.Pointer);
        Assert.Equal((string[])[], _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized);
        tester.Async.Elapse(TimeSpan.FromMilliseconds(500));
        Assert.Equal((string[])["primaryDown"], _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized);
        _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized.Clear();

        tester.Route(_cancel1);
        Assert.Equal((string[])["primaryCancel"], _gesturesOfDifferentButtonsTriggerCorrectCallbacksRecognized);
        GestureBinding.Instance.GestureArena.Sweep(_down1.Pointer);
    }

    [Fact(DisplayName = "A second tap after rejection is ignored")]
    public void ASecondTapAfterRejectionIsIgnored()
    {
        using var tester = new GestureTester();
        bool didTap = false;

        var tap = new TapGestureRecognizer();
        tap.OnTap = () => didTap = true;

        // Add drag recognizer for competition
        var drag = new HorizontalDragGestureRecognizer();
        drag.OnStart = _ => { };

        var pointer1 = new TestPointer();

        PointerDownEvent down = pointer1.Down(Offset.Zero);
        drag.AddPointer(down);
        tap.AddPointer(down);

        tester.CloseArena(1);

        // One-finger moves, canceling the tap
        tester.Route(down);
        tester.Route(pointer1.Move(new Offset(50.0, 0.0)));

        // Add another finger
        var pointer2 = new TestPointer(2);
        PointerDownEvent down2 = pointer2.Down(new Offset(10.0, 20.0));
        drag.AddPointer(down2);
        tap.AddPointer(down2);
        tester.CloseArena(2);
        tester.Route(down2);

        Assert.False(didTap);
    }

    private sealed class TestGestureArenaMember : IGestureArenaMember
    {
        public void AcceptGesture(int key)
        {
        }

        public void RejectGesture(int key)
        {
        }
    }
}
