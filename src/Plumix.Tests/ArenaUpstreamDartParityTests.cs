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

// Dart parity source: flutter/packages/flutter/test/gestures/arena_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ArenaUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Eager winner should be cleared when it rejects while the arena is still open")]
    public void EagerWinnerIsClearedWhenItRejectsWhileTheArenaIsOpen()
    {
        var arena = new GestureArenaManager();
        var memberA = new TestGestureArenaMember();
        var memberB = new TestGestureArenaMember();
        var memberC = new TestGestureArenaMember();

        GestureArenaEntry entryA = arena.Add(PrimaryKey, memberA);
        arena.Add(PrimaryKey, memberB);
        arena.Add(PrimaryKey, memberC);

        // A becomes the eager winner of the open arena, then withdraws.
        entryA.Resolve(GestureDisposition.Accepted);
        Assert.False(memberA.AcceptRan);
        entryA.Resolve(GestureDisposition.Rejected);
        Assert.True(memberA.RejectRan);

        arena.Close(PrimaryKey);
        Assert.False(memberA.AcceptRan);
        Assert.False(memberB.RejectRan);
        Assert.False(memberC.RejectRan);

        arena.Sweep(PrimaryKey);
        Assert.True(memberB.AcceptRan);
        Assert.False(memberB.RejectRan);
        Assert.True(memberC.RejectRan);
        Assert.False(memberC.AcceptRan);
    }

    private const int PrimaryKey = 4;

    [Fact(DisplayName = "Should win on release after hold sweep release")]
    public void ShouldWinOnReleaseAfterHoldSweepRelease()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectNothing();
        tester.Arena.Hold(PrimaryKey);
        tester.ExpectNothing();
        tester.Arena.Sweep(PrimaryKey);
        tester.ExpectNothing();
        tester.Arena.Release(PrimaryKey);
        tester.ExpectFirstWin();
    }

    [Fact(DisplayName = "Should win on sweep after hold release sweep")]
    public void ShouldWinOnSweepAfterHoldReleaseSweep()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectNothing();
        tester.Arena.Hold(PrimaryKey);
        tester.ExpectNothing();
        tester.Arena.Release(PrimaryKey);
        tester.ExpectNothing();
        tester.Arena.Sweep(PrimaryKey);
        tester.ExpectFirstWin();
    }

    [Fact(DisplayName = "Only first winner should win")]
    public void OnlyFirstWinnerShouldWin()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectNothing();
        tester.FirstEntry.Resolve(GestureDisposition.Accepted);
        tester.SecondEntry.Resolve(GestureDisposition.Accepted);
        tester.ExpectFirstWin();
    }

    [Fact(DisplayName = "Only first winner should win, regardless of order")]
    public void OnlyFirstWinnerShouldWinRegardlessOfOrder()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectNothing();
        tester.SecondEntry.Resolve(GestureDisposition.Accepted);
        tester.FirstEntry.Resolve(GestureDisposition.Accepted);
        tester.ExpectSecondWin();
    }

    [Fact(DisplayName = "Win before close is delayed to close")]
    public void WinBeforeCloseIsDelayedToClose()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.ExpectNothing();
        tester.FirstEntry.Resolve(GestureDisposition.Accepted);
        tester.ExpectNothing();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectFirstWin();
    }

    [Fact(DisplayName = "Win before close is delayed to close, and only first winner should win")]
    public void WinBeforeCloseIsDelayedToCloseAndOnlyFirstWinnerShouldWin()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.ExpectNothing();
        tester.FirstEntry.Resolve(GestureDisposition.Accepted);
        tester.SecondEntry.Resolve(GestureDisposition.Accepted);
        tester.ExpectNothing();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectFirstWin();
    }

    [Fact(DisplayName = "Win before close is delayed to close, and only first winner should win, regardless of order")]
    public void WinBeforeCloseIsDelayedToCloseAndOnlyFirstWinnerShouldWinRegardlessOfOrder()
    {
        var tester = new GestureTester();
        tester.AddFirst();
        tester.AddSecond();
        tester.ExpectNothing();
        tester.SecondEntry.Resolve(GestureDisposition.Accepted);
        tester.FirstEntry.Resolve(GestureDisposition.Accepted);
        tester.ExpectNothing();
        tester.Arena.Close(PrimaryKey);
        tester.ExpectSecondWin();
    }

    private sealed class TestGestureArenaMember : IGestureArenaMember
    {
        public bool AcceptRan { get; set; } = false;

        public bool RejectRan { get; set; } = false;

        public void AcceptGesture(int key)
        {
            Assert.Equal(PrimaryKey, key);
            AcceptRan = true;
        }

        public void RejectGesture(int key)
        {
            Assert.Equal(PrimaryKey, key);
            RejectRan = true;
        }
    }

    private sealed class GestureTester
    {
        public GestureArenaManager Arena { get; set; } = new GestureArenaManager();

        public TestGestureArenaMember First { get; set; } = new TestGestureArenaMember();

        public TestGestureArenaMember Second { get; set; } = new TestGestureArenaMember();

        public GestureArenaEntry FirstEntry { get; set; }

        public GestureArenaEntry SecondEntry { get; set; }

        public void AddFirst()
        {
            FirstEntry = Arena.Add(PrimaryKey, First);
        }

        public void AddSecond()
        {
            SecondEntry = Arena.Add(PrimaryKey, Second);
        }

        public void ExpectNothing()
        {
            Assert.False(First.AcceptRan);
            Assert.False(First.RejectRan);
            Assert.False(Second.AcceptRan);
            Assert.False(Second.RejectRan);
        }

        public void ExpectFirstWin()
        {
            Assert.True(First.AcceptRan);
            Assert.False(First.RejectRan);
            Assert.False(Second.AcceptRan);
            Assert.True(Second.RejectRan);
        }

        public void ExpectSecondWin()
        {
            Assert.False(First.AcceptRan);
            Assert.True(First.RejectRan);
            Assert.True(Second.AcceptRan);
            Assert.False(Second.RejectRan);
        }
    }
}
