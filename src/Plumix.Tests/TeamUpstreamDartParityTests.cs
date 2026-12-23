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

// Dart parity source: flutter/packages/flutter/test/gestures/team_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TeamUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "GestureArenaTeam rejection test")]
    public void GestureArenaTeamRejectionTest()
    {
        using var tester = new GestureTester();
        var team = new GestureArenaTeam();
        var horizontalDrag = new HorizontalDragGestureRecognizer();
        horizontalDrag.Team = team;
        var verticalDrag = new VerticalDragGestureRecognizer();
        verticalDrag.Team = team;
        var tap = new TapGestureRecognizer();

        Assert.Equal(team, horizontalDrag.Team);
        Assert.Equal(team, verticalDrag.Team);
        Assert.Null(tap.Team);

        List<string> log = [];

        horizontalDrag.OnStart = details => log.Add("horizontal-drag-start");
        verticalDrag.OnStart = details => log.Add("vertical-drag-start");
        tap.OnTap = () => log.Add("tap");

        void Test(Offset delta)
        {
            var origin = new Offset(10.0, 10.0);
            var pointer = new TestPointer(5);
            PointerDownEvent down = pointer.Down(origin);
            horizontalDrag.AddPointer(down);
            verticalDrag.AddPointer(down);
            tap.AddPointer(down);
            Assert.Empty(log);
            tester.CloseArena(5);
            Assert.Empty(log);
            tester.Route(down);
            Assert.Empty(log);
            tester.Route(pointer.Move(origin + delta));
            tester.Route(pointer.Up());
        }

        Test(Offset.Zero);
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        Test(new Offset(0.0, 30.0));
        Assert.Equal((string[])["vertical-drag-start"], log);
        log.Clear();

        horizontalDrag.Dispose();
        verticalDrag.Dispose();
        tap.Dispose();
    }

    [Fact(DisplayName = "GestureArenaTeam captain")]
    public void GestureArenaTeamCaptain()
    {
        using var tester = new GestureTester();
        var team = new GestureArenaTeam();
        var captain = new PassiveGestureRecognizer();
        captain.Team = team;
        var horizontalDrag = new HorizontalDragGestureRecognizer();
        horizontalDrag.Team = team;
        var verticalDrag = new VerticalDragGestureRecognizer();
        verticalDrag.Team = team;
        var tap = new TapGestureRecognizer();

        team.Captain = captain;

        List<string> log = [];

        captain.OnGestureAccepted = () => log.Add("captain accepted gesture");
        horizontalDrag.OnStart = details => log.Add("horizontal-drag-start");
        verticalDrag.OnStart = details => log.Add("vertical-drag-start");
        tap.OnTap = () => log.Add("tap");

        void Test(Offset delta)
        {
            var origin = new Offset(10.0, 10.0);
            var pointer = new TestPointer(5);
            PointerDownEvent down = pointer.Down(origin);
            captain.AddPointer(down);
            horizontalDrag.AddPointer(down);
            verticalDrag.AddPointer(down);
            tap.AddPointer(down);
            Assert.Empty(log);
            tester.CloseArena(5);
            Assert.Empty(log);
            tester.Route(down);
            Assert.Empty(log);
            tester.Route(pointer.Move(origin + delta));
            tester.Route(pointer.Up());
        }

        Test(Offset.Zero);
        Assert.Equal((string[])["tap"], log);
        log.Clear();

        Test(new Offset(0.0, 30.0));
        Assert.Equal((string[])["captain accepted gesture"], log);
        log.Clear();

        horizontalDrag.Dispose();
        verticalDrag.Dispose();
        tap.Dispose();
        captain.Dispose();
    }

    private sealed class PassiveGestureRecognizer : OneSequenceGestureRecognizer
    {
        public Action? OnGestureAccepted { get; set; }

        public override void AddPointer(PointerDownEvent @event)
        {
            StartTrackingPointer(@event.Pointer);
        }

        public override string DebugDescription => "passive";

        protected override void DidStopTrackingLastPointer(int pointer)
        {
            Resolve(GestureDisposition.Rejected);
        }

        protected override void HandleEvent(PointerEvent @event)
        {
            if (@event is PointerUpEvent || @event is PointerCancelEvent)
            {
                StopTrackingPointer(@event.Pointer);
            }
        }

        public override void AcceptGesture(int pointer)
        {
            OnGestureAccepted?.Invoke();
        }

        public override void RejectGesture(int pointer)
        {
        }
    }
}
