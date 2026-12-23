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

// Dart parity source: flutter/packages/flutter/test/gestures/double_tap_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DoubleTapUpstreamDartParityTests : UpstreamDartTestBase
{
    private DoubleTapGestureRecognizer _tap = null!;

    private bool _doubleTapRecognized = false;

    private TapDownDetails? _doubleTapDownDetails;

    private bool _doubleTapCanceled = false;

    private void SetUp()
    {
        _tap = new DoubleTapGestureRecognizer();

        _doubleTapRecognized = false;
        _tap.OnDoubleTap = () =>
        {
            Assert.False(_doubleTapRecognized);
            _doubleTapRecognized = true;
        };

        _doubleTapDownDetails = null;
        _tap.OnDoubleTapDown = details =>
        {
            Assert.Null(_doubleTapDownDetails);
            _doubleTapDownDetails = details;
        };

        _doubleTapCanceled = false;
        _tap.OnDoubleTapCancel = () =>
        {
            Assert.False(_doubleTapCanceled);
            _doubleTapCanceled = true;
        };
    }

    private void TearDown()
    {
        _tap.Dispose();
    }

    private PointerDownEvent _down1 = new PointerDownEvent(pointer: 1, position: new Offset(10.0, 10.0));

    private PointerUpEvent _up1 = new PointerUpEvent(pointer: 1, position: new Offset(11.0, 9.0));

    private PointerDownEvent _down2 = new PointerDownEvent(pointer: 2, position: new Offset(12.0, 12.0));

    private PointerUpEvent _up2 = new PointerUpEvent(pointer: 2, position: new Offset(13.0, 11.0));

    private PointerDownEvent _down5 = new PointerDownEvent(pointer: 5, position: new Offset(10.0, 10.0));

    private PointerUpEvent _up5 = new PointerUpEvent(pointer: 5, position: new Offset(11.0, 9.0));

    private PointerDownEvent _down6 = new PointerDownEvent(
        pointer: 6,
        position: new Offset(10.0, 10.0),
        buttons: PointerButtons.Secondary);

    private PointerUpEvent _up6 = new PointerUpEvent(pointer: 6, position: new Offset(11.0, 9.0));

    [Fact(DisplayName = "Should recognize double tap")]
    public void ShouldRecognizeDoubleTap()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.Null(_doubleTapDownDetails);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        _tap.AddPointer(_down2);
        tester.CloseArena(2);
        Assert.NotNull(_doubleTapDownDetails);
        Assert.Equal(_down2.Position, _doubleTapDownDetails!.GlobalPosition);
        Assert.Equal(_down2.LocalPosition, _doubleTapDownDetails!.LocalPosition);
        tester.Route(_down2);
        Assert.False(_doubleTapRecognized);

        tester.Route(_up2);
        Assert.True(_doubleTapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName = "Should recognize double tap with secondaryButton")]
    public void ShouldRecognizeDoubleTapWithSecondaryButton()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        var tapSecondary =
            new DoubleTapGestureRecognizer() { AllowedButtonsFilter = buttons => buttons == PointerButtons.Secondary };
        tapSecondary.OnDoubleTap = () => _doubleTapRecognized = true;
        tapSecondary.OnDoubleTapDown = details => _doubleTapDownDetails = details;
        tapSecondary.OnDoubleTapCancel = () => _doubleTapCanceled = true;

        // Down/up pair 7: normal tap sequence close to pair 6
        var down7 = new PointerDownEvent(
            pointer: 7,
            position: new Offset(10.0, 10.0),
            buttons: PointerButtons.Secondary);

        var up7 = new PointerUpEvent(pointer: 7, position: new Offset(11.0, 9.0));

        tapSecondary.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);
        GestureBinding.Instance.GestureArena.Sweep(6);
        Assert.Null(_doubleTapDownDetails);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        tapSecondary.AddPointer(down7);
        tester.CloseArena(7);
        Assert.NotNull(_doubleTapDownDetails);
        Assert.Equal(down7.Position, _doubleTapDownDetails!.GlobalPosition);
        Assert.Equal(down7.LocalPosition, _doubleTapDownDetails!.LocalPosition);
        tester.Route(down7);
        Assert.False(_doubleTapRecognized);

        tester.Route(up7);
        Assert.True(_doubleTapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName = "Inter-tap delay resets double tap, allowing third tap to be a double-tap")]
    public void InterTapDelayResetsDoubleTapAllowingThirdTapToBeADoubleTap()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(5000));
        _tap.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);
        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.Null(_doubleTapDownDetails);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        _tap.AddPointer(_down5);
        tester.CloseArena(5);
        tester.Route(_down5);
        Assert.False(_doubleTapRecognized);
        Assert.NotNull(_doubleTapDownDetails);
        Assert.Equal(_down5.Position, _doubleTapDownDetails!.GlobalPosition);
        Assert.Equal(_down5.LocalPosition, _doubleTapDownDetails!.LocalPosition);

        tester.Route(_up5);
        Assert.True(_doubleTapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(5);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName = "Should not recognize two overlapping taps")]
    public void ShouldNotRecognizeTwoOverlappingTaps()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);

        _tap.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down1);

        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        Assert.False(_doubleTapRecognized);
        Assert.Null(_doubleTapDownDetails);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName = "Should recognize one tap of group followed by second tap")]
    public void ShouldRecognizeOneTapOfGroupFollowedBySecondTap()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);

        _tap.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down1);

        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);
        Assert.Null(_doubleTapDownDetails);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        Assert.False(_doubleTapRecognized);
        Assert.NotNull(_doubleTapDownDetails);
        Assert.Equal(_down1.Position, _doubleTapDownDetails!.GlobalPosition);
        Assert.Equal(_down1.LocalPosition, _doubleTapDownDetails!.LocalPosition);

        tester.Route(_up1);
        Assert.True(_doubleTapRecognized);
        GestureBinding.Instance.GestureArena.Sweep(1);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName = "Passive gesture should trigger on double tap cancel")]
    public void PassiveGestureShouldTriggerOnDoubleTapCancel()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        tester.Async.Run(async =>
        {
            _tap.AddPointer(_down1);
            var member = new TestGestureArenaMember();
            GestureBinding.Instance.GestureArena.Add(1, member);
            tester.CloseArena(1);
            tester.Route(_down1);
            tester.Route(_up1);
            GestureBinding.Instance.GestureArena.Sweep(1);

            Assert.False(member.Accepted);
            async.Elapse(TimeSpan.FromMilliseconds(5000));
            Assert.True(member.Accepted);

            Assert.False(_doubleTapRecognized);
            Assert.Null(_doubleTapDownDetails);
            Assert.False(_doubleTapCanceled);
        });
    }

    [Fact(DisplayName = "Enforce consistent-button restriction: Button change should interrupt existing sequence")]
    public void ButtonChangeShouldInterruptExistingSequence()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        // Down1 -> down6 (different button from 1) -> down2 (same button as 1)
        // Down1 and down2 could've been a double tap, but is interrupted by down 6.
        var interval = TimeSpan.FromMilliseconds(100);
        Assert.True(interval * 2 < GestureConstants.DoubleTapTimeout);
        Assert.True(interval > GestureConstants.DoubleTapMinTime);

        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Async.Elapse(interval);

        _tap.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);
        GestureBinding.Instance.GestureArena.Sweep(6);

        tester.Async.Elapse(interval);
        Assert.False(_doubleTapRecognized);

        _tap.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);
        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        Assert.False(_doubleTapRecognized);
        Assert.Null(_doubleTapDownDetails);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName =
        "Enforce consistent-button restriction: Button change with allowedButtonsFilter should interrupt "
        + "existing sequence")]
    public void ButtonChangeWithAllowedButtonsFilterShouldInterruptExistingSequence()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        var tapPrimary =
            new DoubleTapGestureRecognizer() { AllowedButtonsFilter = buttons => buttons == PointerButtons.Primary };
        tapPrimary.OnDoubleTap = () => _doubleTapRecognized = true;
        tapPrimary.OnDoubleTapDown = details => _doubleTapDownDetails = details;
        tapPrimary.OnDoubleTapCancel = () => _doubleTapCanceled = true;

        // Down1 -> down6 (different button from 1) -> down2 (same button as 1)
        // Down1 and down2 could've been a double tap, but is interrupted by down 6.
        // Down6 gets ignored because it's not a primary button. Regardless, the state
        // is reset.
        var interval = TimeSpan.FromMilliseconds(100);
        Assert.True(interval * 2 < GestureConstants.DoubleTapTimeout);
        Assert.True(interval > GestureConstants.DoubleTapMinTime);

        tapPrimary.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        tester.Async.Elapse(interval);

        tapPrimary.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);
        GestureBinding.Instance.GestureArena.Sweep(6);

        tester.Async.Elapse(interval);
        Assert.False(_doubleTapRecognized);

        tapPrimary.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);
        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        Assert.False(_doubleTapRecognized);
        Assert.Null(_doubleTapDownDetails);
        Assert.False(_doubleTapCanceled);
    }

    [Fact(DisplayName = "Enforce consistent-button restriction: Button change should start a valid sequence")]
    public void ButtonChangeShouldStartAValidSequence()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        // Down6 -> down1 (different button from 6) -> down2 (same button as 1)
        var interval = TimeSpan.FromMilliseconds(100);
        Assert.True(interval * 2 < GestureConstants.DoubleTapTimeout);
        Assert.True(interval > GestureConstants.DoubleTapMinTime);

        _tap.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);
        GestureBinding.Instance.GestureArena.Sweep(6);

        tester.Async.Elapse(interval);

        _tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        Assert.False(_doubleTapRecognized);
        Assert.Null(_doubleTapDownDetails);
        tester.Async.Elapse(interval);

        _tap.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);
        Assert.NotNull(_doubleTapDownDetails);
        Assert.Equal(_down2.Position, _doubleTapDownDetails!.GlobalPosition);
        Assert.Equal(_down2.LocalPosition, _doubleTapDownDetails!.LocalPosition);
        tester.Route(_up2);
        GestureBinding.Instance.GestureArena.Sweep(2);

        Assert.True(_doubleTapRecognized);
        Assert.False(_doubleTapCanceled);
    }

    private readonly List<string> _recognized = [];

    private TapGestureRecognizer _tapPrimary = null!;

    private TapGestureRecognizer _tapSecondary = null!;

    private DoubleTapGestureRecognizer _doubleTap = null!;

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp()
    {
        _tapPrimary = new TapGestureRecognizer() { OnTapDown = (TapDownDetails details) => _recognized.Add(
            "tapPrimary") };
        _tapSecondary = new TapGestureRecognizer() { OnSecondaryTapDown = (TapDownDetails details) => _recognized.Add(
            "tapSecondary") };
        _doubleTap = new DoubleTapGestureRecognizer() { OnDoubleTap = () => _recognized.Add("doubleTap") };
    }

    private void RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown()
    {
        _recognized.Clear();
        _tapPrimary.Dispose();
        _tapSecondary.Dispose();
        _doubleTap.Dispose();
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary double tap "
        + "recognizer does not form competition with a secondary tap recognizer")]
    public void APrimaryDoubleTapRecognizerDoesNotFormCompetitionWithASecondaryTapRecognizer()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        _doubleTap.AddPointer(_down6);
        _tapSecondary.AddPointer(_down6);
        tester.CloseArena(_down6.Pointer);

        tester.Route(_down6);
        Assert.Equal((string[])["tapSecondary"], _recognized);
    }

    [Fact(DisplayName =
        "Recognizers listening on different buttons do not form competition: A primary double tap "
        + "recognizer forms competition with a primary tap recognizer")]
    public void APrimaryDoubleTapRecognizerFormsCompetitionWithAPrimaryTapRecognizer()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        RecognizersListeningOnDifferentButtonsDoNotFormCompetitionSetUp();
        AddTearDown(RecognizersListeningOnDifferentButtonsDoNotFormCompetitionTearDown);
        _doubleTap.AddPointer(_down1);
        _tapPrimary.AddPointer(_down1);
        tester.CloseArena(_down1.Pointer);

        tester.Route(_down1);
        Assert.Equal((string[])[], _recognized);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal((string[])["tapPrimary"], _recognized);
    }

    [Fact(DisplayName = "A secondary double tap should not trigger primary")]
    public void ASecondaryDoubleTapShouldNotTriggerPrimary()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        List<string> recognized = [];
        var doubleTap = new DoubleTapGestureRecognizer();
        doubleTap.OnDoubleTap = () => recognized.Add("primary");

        // Down/up pair 7: normal tap sequence close to pair 6
        var down7 = new PointerDownEvent(
            pointer: 7,
            position: new Offset(10.0, 10.0),
            buttons: PointerButtons.Secondary);

        var up7 = new PointerUpEvent(pointer: 7, position: new Offset(11.0, 9.0));

        doubleTap.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);
        GestureBinding.Instance.GestureArena.Sweep(6);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        doubleTap.AddPointer(down7);
        tester.CloseArena(7);
        tester.Route(down7);
        tester.Route(up7);
        Assert.Equal((string[])[], recognized);

        recognized.Clear();
        doubleTap.Dispose();
    }

    [Fact(DisplayName = "Buttons filter should cancel invalid taps")]
    public void ButtonsFilterShouldCancelInvalidTaps()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        List<string> recognized = [];
        var doubleTap = new DoubleTapGestureRecognizer() { AllowedButtonsFilter = buttons => false };
        doubleTap.OnDoubleTap = () => recognized.Add("primary");

        // Down/up pair 7: normal tap sequence close to pair 6
        var down7 = new PointerDownEvent(pointer: 7, position: new Offset(10.0, 10.0));

        var up7 = new PointerUpEvent(pointer: 7, position: new Offset(11.0, 9.0));

        doubleTap.AddPointer(down7);
        tester.CloseArena(7);
        tester.Route(down7);
        tester.Route(up7);
        GestureBinding.Instance.GestureArena.Sweep(7);

        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        doubleTap.AddPointer(_down6);
        tester.CloseArena(6);
        tester.Route(_down6);
        tester.Route(_up6);

        Assert.Equal((string[])[], recognized);

        recognized.Clear();
        doubleTap.Dispose();
    }

    [Fact(DisplayName = "Unfinished DoubleTap does not prevent competing Tap")]
    public void UnfinishedDoubleTapDoesNotPreventCompetingTap()
    {
        using var tester = new GestureTester();
        SetUp();
        AddTearDown(TearDown);
        int tapCount = 0;
        var doubleTap = new DoubleTapGestureRecognizer();
        doubleTap.OnDoubleTap = () => { };
        var tap = new TapGestureRecognizer();
        tap.OnTap = () => tapCount++;

        // Open a arena with 2 members and holding.
        doubleTap.AddPointer(_down1);
        tap.AddPointer(_down1);
        tester.CloseArena(1);
        tester.Route(_down1);
        tester.Route(_up1);
        GestureBinding.Instance.GestureArena.Sweep(1);

        // Open a new arena with only one TapGestureRecognizer.
        tester.Async.Elapse(TimeSpan.FromMilliseconds(100));
        tap.AddPointer(_down2);
        tester.CloseArena(2);
        tester.Route(_down2);
        var move2 = new PointerMoveEvent(pointer: 2, position: _down2.Position);
        tester.Route(move2);
        tester.Route(_up2);
        Assert.Equal(1, tapCount);
        // The second tap will win immediately.
        GestureBinding.Instance.GestureArena.Sweep(2);

        // Finish the previous gesture arena.
        tester.Async.Elapse(TimeSpan.FromMilliseconds(300));
        Assert.Equal(1, tapCount);
        // The first tap should not trigger onTap callback though it wins the arena.
        tap.Dispose();
        doubleTap.Dispose();
    }

    private sealed class TestGestureArenaMember : IGestureArenaMember
    {
        public bool Accepted { get; set; } = false;

        public bool Rejected { get; set; } = false;

        public void AcceptGesture(int key)
        {
            Accepted = true;
        }

        public void RejectGesture(int key)
        {
            Rejected = true;
        }
    }
}
