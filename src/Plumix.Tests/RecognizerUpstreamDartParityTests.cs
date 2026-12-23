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

// Dart parity source: flutter/packages/flutter/test/gestures/recognizer_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RecognizerUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly PointerDownEvent Down = new PointerDownEvent(pointer: 5, position: new Offset(10.0, 10.0));

    private static readonly PointerMoveEvent Move = new PointerMoveEvent(pointer: 5, position: new Offset(15.0, 15.0));

    private static readonly PointerUpEvent Up = new PointerUpEvent(pointer: 5, position: new Offset(15.0, 15.0));

    private static readonly PointerDownEvent Down2 = new PointerDownEvent(
        pointer: 6,
        position: new Offset(10.0, 10.0));

    private static readonly PointerMoveEvent Move2 = new PointerMoveEvent(
        pointer: 6,
        position: new Offset(100.0, 200.0));

    private static readonly PointerUpEvent Up2 = new PointerUpEvent(pointer: 6, position: new Offset(100.0, 200.0));

    [Fact(DisplayName = "GestureRecognizer smoketest")]
    public void GestureRecognizerSmoketest()
    {
        var recognizer = new TestGestureRecognizer() { DebugOwner = 0 };
    }

    [DebugOnlyFact(DisplayName = "GestureRecognizer dispatches memory events")]
    public void GestureRecognizerDispatchesMemoryEvents()
    {
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<TestGestureRecognizer>(() => new TestGestureRecognizer().Dispose()));
    }

    [Fact(DisplayName = "PrimaryPointerGestureRecognizer cleans up state after winning arena")]
    public void CleansUpStateAfterWinningArena()
    {
        using var tester = new GestureTester();
        List<string> resolutions = [];
        var indefinite = new IndefiniteGestureRecognizer();
        var accepting = new TestPrimaryPointerGestureRecognizer<PointerUpEvent>(GestureDisposition.Accepted,
            onAcceptGesture: () => resolutions.Add("accepted"),
            onRejectGesture: () => resolutions.Add("rejected"));
        Assert.Equal(GestureRecognizerState.Ready, accepting.State);
        Assert.Null(accepting.PrimaryPointer);
        Assert.Null(accepting.InitialPosition);
        Assert.Equal((string[])[], resolutions);

        indefinite.AddPointer(Down);
        accepting.AddPointer(Down);
        Assert.Equal(GestureRecognizerState.Possible, accepting.State);
        Assert.Equal(5, accepting.PrimaryPointer);
        Assert.Equal(Down.Position, accepting.InitialPosition!.Value.Global);
        Assert.Equal(Down.LocalPosition, accepting.InitialPosition!.Value.Local);
        Assert.Equal((string[])[], resolutions);

        tester.CloseArena(5);
        tester.Async.FlushMicrotasks();
        tester.Route(Down);
        tester.Route(Up);
        Assert.Equal(GestureRecognizerState.Ready, accepting.State);
        Assert.Equal(5, accepting.PrimaryPointer);
        Assert.Null(accepting.InitialPosition);
        Assert.Equal((string[])["accepted"], resolutions);
    }

    [Fact(DisplayName = "PrimaryPointerGestureRecognizer cleans up state after losing arena")]
    public void CleansUpStateAfterLosingArena()
    {
        using var tester = new GestureTester();
        List<string> resolutions = [];
        var indefinite = new IndefiniteGestureRecognizer();
        var rejecting = new TestPrimaryPointerGestureRecognizer<PointerMoveEvent>(GestureDisposition.Rejected,
            onAcceptGesture: () => resolutions.Add("accepted"),
            onRejectGesture: () => resolutions.Add("rejected"));
        Assert.Equal(GestureRecognizerState.Ready, rejecting.State);
        Assert.Null(rejecting.PrimaryPointer);
        Assert.Null(rejecting.InitialPosition);
        Assert.Equal((string[])[], resolutions);

        indefinite.AddPointer(Down);
        rejecting.AddPointer(Down);
        Assert.Equal(GestureRecognizerState.Possible, rejecting.State);
        Assert.Equal(5, rejecting.PrimaryPointer);
        Assert.Equal(Down.Position, rejecting.InitialPosition!.Value.Global);
        Assert.Equal(Down.LocalPosition, rejecting.InitialPosition!.Value.Local);
        Assert.Equal((string[])[], resolutions);

        tester.CloseArena(5);
        tester.Async.FlushMicrotasks();
        tester.Route(Down);
        tester.Route(Move);
        Assert.Equal(GestureRecognizerState.Defunct, rejecting.State);
        Assert.Equal(5, rejecting.PrimaryPointer);
        Assert.Equal(Down.Position, rejecting.InitialPosition!.Value.Global);
        Assert.Equal(Down.LocalPosition, rejecting.InitialPosition!.Value.Local);
        Assert.Equal((string[])["rejected"], resolutions);

        tester.Route(Up);
        Assert.Equal(GestureRecognizerState.Ready, rejecting.State);
        Assert.Equal(5, rejecting.PrimaryPointer);
        Assert.Null(rejecting.InitialPosition);
        Assert.Equal((string[])["rejected"], resolutions);
    }

    [Fact(DisplayName = "PrimaryPointerGestureRecognizer works properly when recycled")]
    public void WorksProperlyWhenRecycled()
    {
        using var tester = new GestureTester();
        List<string> resolutions = [];
        var indefinite = new IndefiniteGestureRecognizer();
        var accepting = new TestPrimaryPointerGestureRecognizer<PointerUpEvent>(GestureDisposition.Accepted,
            preAcceptSlopTolerance: 15.0, postAcceptSlopTolerance: 1000.0, onAcceptGesture: () =>
                resolutions.Add("accepted"),
            onRejectGesture: () => resolutions.Add("rejected"));

        // Send one complete pointer sequence
        indefinite.AddPointer(Down);
        accepting.AddPointer(Down);
        tester.CloseArena(5);
        tester.Async.FlushMicrotasks();
        tester.Route(Down);
        tester.Route(Up);
        Assert.Equal((string[])["accepted"], resolutions);
        resolutions.Clear();

        // Send a follow-on sequence that breaks preAcceptSlopTolerance
        indefinite.AddPointer(Down2);
        accepting.AddPointer(Down2);
        tester.CloseArena(6);
        tester.Async.FlushMicrotasks();
        tester.Route(Down2);
        tester.Route(Move2);
        Assert.Equal((string[])["rejected"], resolutions);
        tester.Route(Up2);
        Assert.Equal((string[])["rejected"], resolutions);
    }

    [Fact(DisplayName = "PrimaryPointerGestureRecognizer uses expected pre-accept slop tolerance")]
    public void UsesExpectedPreAcceptSlopTolerance()
    {
        using var tester = new GestureTester();
        List<string> resolutions = [];
        var indefinite = new IndefiniteGestureRecognizer();
        var defaultSlop = new TestPrimaryPointerGestureRecognizer<PointerUpEvent>(GestureDisposition.Accepted,
            postAcceptSlopTolerance: null, onAcceptGesture: () => resolutions.Add("accepted"),
            onRejectGesture: () => resolutions.Add("rejected"));
        var setSlop = new TestPrimaryPointerGestureRecognizer<PointerUpEvent>(GestureDisposition.Accepted,
            preAcceptSlopTolerance: 5.0, postAcceptSlopTolerance: null, onAcceptGesture: () =>
                resolutions.Add("accepted"),
            onRejectGesture: () => resolutions.Add("rejected"));
        var nullSlop = new TestPrimaryPointerGestureRecognizer<PointerUpEvent>(GestureDisposition.Accepted,
            preAcceptSlopTolerance: null, postAcceptSlopTolerance: null, onAcceptGesture: () =>
                resolutions.Add("accepted"),
            onRejectGesture: () => resolutions.Add("rejected"));

        // Test getters
        Assert.Equal(GestureConstants.TouchSlop, defaultSlop.PreAcceptSlopTolerance);
        Assert.Equal(5.0, setSlop.PreAcceptSlopTolerance);
        Assert.Null(nullSlop.PreAcceptSlopTolerance);

        indefinite.AddPointer(Down);
        defaultSlop.AddPointer(Down);
        tester.CloseArena(5);
        tester.Async.FlushMicrotasks();
        tester.Route(Down);
        tester.Route(Move);
        tester.Route(Up);
        Assert.Equal((string[])["accepted"], resolutions);
        resolutions.Clear();

        defaultSlop.GestureSettings = new DeviceGestureSettings(TouchSlop: 5.0);
        indefinite.AddPointer(Down);
        defaultSlop.AddPointer(Down);
        tester.CloseArena(5);
        tester.Async.FlushMicrotasks();
        tester.Route(Down);
        tester.Route(Move);
        tester.Route(Up);
        Assert.Equal((string[])["rejected"], resolutions);
        resolutions.Clear();

        indefinite.AddPointer(Down);
        setSlop.AddPointer(Down);
        tester.CloseArena(5);
        tester.Async.FlushMicrotasks();
        tester.Route(Down);
        tester.Route(Move);
        tester.Route(Up);
        Assert.Equal((string[])["rejected"], resolutions);
        resolutions.Clear();

        indefinite.AddPointer(Down2);
        nullSlop.AddPointer(Down2);
        tester.CloseArena(6);
        tester.Async.FlushMicrotasks();
        tester.Route(Down2);
        tester.Route(Move2);
        tester.Route(Up2);
        Assert.Equal((string[])["accepted"], resolutions);
    }

    private sealed class TestGestureRecognizer : GestureRecognizer
    {
        public TestGestureRecognizer(object? debugOwner = null) : base(debugOwner: debugOwner)
        {
        }

        public override string DebugDescription => "debugDescription content";

        public override void AddPointer(PointerDownEvent @event)
        {
        }

        public override void AcceptGesture(int pointer)
        {
        }

        public override void RejectGesture(int pointer)
        {
        }
    }

    private sealed class IndefiniteGestureRecognizer : GestureRecognizer
    {
        protected override void AddAllowedPointer(PointerDownEvent @event)
        {
            GestureBinding.Instance.GestureArena.Add(@event.Pointer, this);
        }

        public override void AcceptGesture(int pointer)
        {
        }

        public override void RejectGesture(int pointer)
        {
        }

        public override string DebugDescription => "Unresolving";
    }

    private sealed class TestPrimaryPointerGestureRecognizer<T> : PrimaryPointerGestureRecognizer
    {
        public GestureDisposition Resolution { get; }

        public Action? OnAcceptGesture { get; }

        public Action? OnRejectGesture { get; }

        public TestPrimaryPointerGestureRecognizer(
            GestureDisposition resolution,
            Action? onAcceptGesture = null,
            Action? onRejectGesture = null,
            double? preAcceptSlopTolerance = -1.0,
            double? postAcceptSlopTolerance = -1.0) : base(preAcceptSlopTolerance: preAcceptSlopTolerance,
                postAcceptSlopTolerance: postAcceptSlopTolerance)
        {
            Resolution = resolution;
            OnAcceptGesture = onAcceptGesture;
            OnRejectGesture = onRejectGesture;
        }

        public override void AcceptGesture(int pointer)
        {
            base.AcceptGesture(pointer);
            OnAcceptGesture?.Invoke();
        }

        public override void RejectGesture(int pointer)
        {
            base.RejectGesture(pointer);
            OnRejectGesture?.Invoke();
        }

        protected override void HandlePrimaryPointer(PointerEvent @event)
        {
            if (@event is T)
            {
                Resolve(Resolution);
            }
        }

        public override string DebugDescription => "TestPrimaryPointer";
    }
}
