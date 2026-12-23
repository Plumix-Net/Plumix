using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/dismissible_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DismissibleDartParityTests
{
    private const DismissDirection DefaultDismissDirection = DismissDirection.Horizontal;

    private const double CrossAxisEndOffset = 0.5;

    private static bool ReportedDismissUpdateReached = false;

    private static bool ReportedDismissUpdatePreviousReached = false;

    private static double ReportedDismissUpdateProgress = 0.0;

    private static DismissDirection ReportedDismissUpdateReachedDirection;

    private static DismissDirection ReportedDismissDirection = DismissDirection.Horizontal;

    private static List<int> DismissedItems = [];

    private void SetUp()
    {
        // Reset "results" variables.
        ReportedDismissDirection = DefaultDismissDirection;
        DismissedItems = [];
    }

    [Fact(DisplayName = "Horizontal drag triggers dismiss scrollDirection=vertical")]
    public void HorizontalDragTriggersDismissScrollDirectionVertical()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest());
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("1"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, ReportedDismissDirection);
    }

    [Fact(DisplayName = "Horizontal fling triggers dismiss scrollDirection=vertical")]
    public void HorizontalFlingTriggersDismissScrollDirectionVertical()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest());
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.Nothing(Find.Text("1"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, ReportedDismissDirection);
    }

    [Fact(DisplayName = "Horizontal fling does not trigger at zero offset, but does otherwise")]
    public void HorizontalFlingDoesNotTriggerAtZeroOffsetButDoesOtherwise()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(startToEndThreshold: 0.95));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElementFromZero);
        Finds.OneWidget(Find.Text("0"));
        Assert.Equal((int[])[], DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left, mechanism: FlingElementFromZero);
        Finds.OneWidget(Find.Text("0"));
        Assert.Equal((int[])[], DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.Nothing(Find.Text("1"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, ReportedDismissDirection);
    }

    [Fact(DisplayName = "Vertical drag triggers dismiss scrollDirection=horizontal")]
    public void VerticalDragTriggersDismissScrollDirectionHorizontal()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal, dismissDirection: DismissDirection.Vertical));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Up);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.Up, ReportedDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Down);
        Finds.Nothing(Find.Text("1"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.Down, ReportedDismissDirection);
    }

    [Fact(DisplayName = "drag-left with DismissDirection.endToStart triggers dismiss (LTR)")]
    public void DragLeftWithDismissDirectionEndToStartTriggersDismissLTR()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(dismissDirection: DismissDirection.EndToStart));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Right);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Left);
    }

    [Fact(DisplayName = "drag-right with DismissDirection.startToEnd triggers dismiss (LTR)")]
    public void DragRightWithDismissDirectionStartToEndTriggersDismissLTR()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(dismissDirection: DismissDirection.StartToEnd));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "drag-right with DismissDirection.endToStart triggers dismiss (RTL)")]
    public void DragRightWithDismissDirectionEndToStartTriggersDismissRTL()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(textDirection: TextDirection.Rtl, dismissDirection: DismissDirection.EndToStart));

        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "drag-left with DismissDirection.startToEnd triggers dismiss (RTL)")]
    public void DragLeftWithDismissDirectionStartToEndTriggersDismissRTL()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(textDirection: TextDirection.Rtl, dismissDirection: DismissDirection.StartToEnd));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Right);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Left);
    }

    [Fact(DisplayName = "fling-left with DismissDirection.endToStart triggers dismiss (LTR)")]
    public void FlingLeftWithDismissDirectionEndToStartTriggersDismissLTR()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(dismissDirection: DismissDirection.EndToStart));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Right);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Left);
    }

    [Fact(DisplayName = "fling-right with DismissDirection.startToEnd triggers dismiss (LTR)")]
    public void FlingRightWithDismissDirectionStartToEndTriggersDismissLTR()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(dismissDirection: DismissDirection.StartToEnd));

        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Left);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Right);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "fling-right with DismissDirection.endToStart triggers dismiss (RTL)")]
    public void FlingRightWithDismissDirectionEndToStartTriggersDismissRTL()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(textDirection: TextDirection.Rtl, dismissDirection: DismissDirection.EndToStart));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Left);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Right);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "fling-left with DismissDirection.startToEnd triggers dismiss (RTL)")]
    public void FlingLeftWithDismissDirectionStartToEndTriggersDismissRTL()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(textDirection: TextDirection.Rtl, dismissDirection: DismissDirection.StartToEnd));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);
        DismissItem(tester, 1, mechanism: FlingElement, gestureDirection: AxisDirection.Right);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        DismissItem(tester, 1, mechanism: FlingElement, gestureDirection: AxisDirection.Left);
    }

    [Fact(DisplayName = "drag-up with DismissDirection.up triggers dismiss")]
    public void DragUpWithDismissDirectionUpTriggersDismiss()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal, dismissDirection: DismissDirection.Up));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Down);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Up);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "drag-down with DismissDirection.down triggers dismiss")]
    public void DragDownWithDismissDirectionDownTriggersDismiss()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal, dismissDirection: DismissDirection.Down));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Up);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Down);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "fling-up with DismissDirection.up triggers dismiss")]
    public void FlingUpWithDismissDirectionUpTriggersDismiss()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal, dismissDirection: DismissDirection.Up));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Down);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Up);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "fling-down with DismissDirection.down triggers dismiss")]
    public void FlingDownWithDismissDirectionDownTriggersDismiss()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal, dismissDirection: DismissDirection.Down));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Up);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Down);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "drag-left has no effect on dismissible with a high dismiss threshold")]
    public void DragLeftHasNoEffectOnDismissibleWithAHighDismissThreshold()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(startToEndThreshold: 1.0));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "fling-left has no effect on dismissible with a high dismiss threshold")]
    public void FlingLeftHasNoEffectOnDismissibleWithAHighDismissThreshold()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(startToEndThreshold: 1.0));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
    }

    [Fact(DisplayName = "Verify that drag-move events do not assert")]
    public void VerifyThatDragMoveEventsDoNotAssert()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal, dismissDirection: DismissDirection.Down));
        Offset location = tester.GetTopLeft(Find.Text("0"));
        var offset = new Offset(0.0, 5.0);
        TestGesture gesture = tester.StartGesture(location, pointer: 5, kind: PointerDeviceKind.Touch);
        gesture.MoveBy(offset);
        tester.PumpWidget(BuildTest());
        gesture.MoveBy(offset);
        tester.PumpWidget(BuildTest());
        gesture.MoveBy(offset);
        tester.PumpWidget(BuildTest());
        gesture.MoveBy(offset);
        tester.PumpWidget(BuildTest());
        gesture.Up();
    }

    [Fact(DisplayName = "dismissing bottom then top (smoketest)")]
    public void DismissingBottomThenTopSmoketest()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: 100.0,
                height: 1000.0,
                child: new Column(
                    children: [new Test1215DismissibleWidget("1"), new Test1215DismissibleWidget("2")])))));
        Finds.OneWidget(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
        DismissElement(tester, Find.Text("2"), gestureDirection: AxisDirection.Right);
        tester.Pump();
        // start the slide away
        tester.Pump(TimeSpan.FromSeconds(1));
        // finish the slide away
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        DismissElement(tester, Find.Text("1"), gestureDirection: AxisDirection.Right);
        tester.Pump();
        // start the slide away
        tester.Pump(TimeSpan.FromSeconds(1));
        // finish the slide away (at which point the child is no longer included in the tree)
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
    }

    [Fact(DisplayName = "Dismissible starts from the full size when collapsing")]
    public void DismissibleStartsFromTheFullSizeWhenCollapsing()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(background: new Text("background")));
        Assert.Empty(DismissedItems);

        Finder itemFinder = Find.Text("0");
        Finds.OneWidget(itemFinder);
        DismissElement(tester, itemFinder, gestureDirection: AxisDirection.Right);
        tester.Pump();

        Finds.OneWidget(Find.Text("background"));
        // The other four have been culled.
        RenderBox backgroundBox = tester.FirstRenderObject<RenderBox>(Find.Text("background"));
        Assert.Equal(100.0, backgroundBox.Size.Height);
    }

    [Fact(DisplayName = "Checking fling item before movementDuration completes")]
    public void CheckingFlingItemBeforeMovementDurationCompletes()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest());
        Assert.Empty(DismissedItems);

        CheckFlingItemBeforeMovementEnd(tester, 0, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("0"));

        CheckFlingItemBeforeMovementEnd(tester, 1, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("1"));
    }

    [Fact(DisplayName = "Checking fling item after movementDuration")]
    public void CheckingFlingItemAfterMovementDuration()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest());
        Assert.Empty(DismissedItems);

        CheckFlingItemAfterMovement(tester, 1, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.Nothing(Find.Text("1"));

        CheckFlingItemAfterMovement(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.Nothing(Find.Text("0"));
    }

    [Fact(DisplayName = "Horizontal fling less than threshold")]
    public void HorizontalFlingLessThanThreshold()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal));
        Assert.Empty(DismissedItems);

        CheckFlingItemAfterMovement(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        CheckFlingItemAfterMovement(tester, 1, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("1"));
        Assert.Empty(DismissedItems);
    }

    [Fact(DisplayName = "Vertical fling less than threshold")]
    public void VerticalFlingLessThanThreshold()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest());
        Assert.Empty(DismissedItems);

        CheckFlingItemAfterMovement(tester, 0, gestureDirection: AxisDirection.Left);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        CheckFlingItemAfterMovement(tester, 1, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("1"));
        Assert.Empty(DismissedItems);
    }

    [Fact(DisplayName = "confirmDismiss returns values: true, false, null")]
    public void ConfirmDismissReturnsValuesTrueFalseNull()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        DismissDirection confirmDismissDirection = default;

        Widget BuildFrame(bool? confirmDismissValue)
        {
            return BuildTest(confirmDismiss: (context, dismissDirection) =>
            {
                confirmDismissDirection = dismissDirection;
                return Task.FromResult<bool?>(confirmDismissValue);
            });
        }

        // Dismiss is confirmed IFF confirmDismiss() returns true.
        tester.PumpWidget(BuildFrame(true));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissDirection);
        Assert.Equal(DismissDirection.StartToEnd, confirmDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.Nothing(Find.Text("1"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, ReportedDismissDirection);
        Assert.Equal(DismissDirection.EndToStart, confirmDismissDirection);

        // Dismiss is not confirmed if confirmDismiss() returns false
        DismissedItems = [];
        tester.PumpWidget(BuildFrame(false));

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, confirmDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("1"));
        Assert.Empty(DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, confirmDismissDirection);

        // Dismiss is not confirmed if confirmDismiss() returns null
        DismissedItems = [];
        tester.PumpWidget(BuildFrame(null));

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, confirmDismissDirection);

        DismissItem(tester, 1, gestureDirection: AxisDirection.Left, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("1"));
        Assert.Empty(DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, confirmDismissDirection);
    }

    [Fact(DisplayName = "Pending confirmDismiss does not cause errors")]
    public void PendingConfirmDismissDoesNotCauseErrors()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/54990
        TaskCompletionSource<bool?> completer = null!;
        Widget BuildFrame()
        {
            completer = new TaskCompletionSource<bool?>();
            return BuildTest(confirmDismiss: (context, dismissDirection) => completer.Task);
        }

        // false for _handleDragEnd - when dragged to the end and released
        tester.PumpWidget(BuildFrame());

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        tester.PumpWidget(new SizedBox());
        completer.SetResult(false);
        tester.Pump();

        // true for _handleDragEnd - when dragged to the end and released
        tester.PumpWidget(BuildFrame());

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        tester.PumpWidget(new SizedBox());
        completer.SetResult(true);
        tester.Pump();

        // false for _handleDismissStatusChanged - when fling reaches the end
        tester.PumpWidget(BuildFrame());

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        tester.PumpWidget(new SizedBox());
        completer.SetResult(false);
        tester.Pump();

        // true for _handleDismissStatusChanged - when fling reaches the end
        tester.PumpWidget(BuildFrame());

        DismissItem(tester, 0, gestureDirection: AxisDirection.Right, mechanism: FlingElement);
        Finds.OneWidget(Find.Text("0"));
        Assert.Empty(DismissedItems);

        tester.PumpWidget(new SizedBox());
        completer.SetResult(true);
        tester.Pump();
    }

    [Fact(DisplayName = "Dismissible cannot be dragged with pending confirmDismiss")]
    public void DismissibleCannotBeDraggedWithPendingConfirmDismiss()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var completer = new TaskCompletionSource<bool?>();
        tester.PumpWidget(BuildTest(confirmDismiss: (context, dismissDirection) => completer.Task));

        // Trigger confirmDismiss call.
        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Offset position = tester.GetTopLeft(Find.Text("0"));

        // Try to move and verify it has not moved.
        Offset dragAt = tester.GetTopLeft(Find.Text("0"));
        dragAt = new Offset(100.0, dragAt.Dy);
        TestGesture gesture = tester.StartGesture(dragAt, kind: PointerDeviceKind.Touch);
        gesture.MoveTo(dragAt + new Offset(100.0, 0.0));
        gesture.Up();
        tester.Pump();
        Assert.Equal(position, tester.GetTopLeft(Find.Text("0")));
    }

    [Fact(DisplayName = "Drag to end and release - items does not get stuck if confirmDismiss returns false")]
    public void DragToEndAndReleaseItemsDoesNotGetStuckIfConfirmDismissReturnsFalse()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/87556
        var completer = new TaskCompletionSource<bool?>();
        tester.PumpWidget(BuildTest(confirmDismiss: (context, dismissDirection) => completer.Task));

        Offset position = tester.GetTopLeft(Find.Text("0"));
        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        completer.SetResult(false);
        tester.PumpAndSettle();
        Assert.Equal(position, tester.GetTopLeft(Find.Text("0")));
    }

    [Fact(DisplayName = "Dismissible with null resizeDuration calls onDismissed immediately")]
    public void DismissibleWithNullResizeDurationCallsOnDismissedImmediately()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool resized = false;
        bool dismissed = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Dismissible(
                dragStartBehavior: DragStartBehavior.Down,
                key: new UniqueKey(),
                resizeDuration: null,
                onDismissed: direction => dismissed = true,
                onResize: () => resized = true,
                child: new SizedBox(width: 100.0, height: 100.0, child: new Text("0")))));

        DismissElement(tester, Find.Text("0"), gestureDirection: AxisDirection.Right);
        tester.Pump();
        Assert.True(dismissed);
        Assert.False(resized);
    }

    [DebugOnlyFact(DisplayName = "setState that does not remove the Dismissible from tree should throw Error")]
    public void SetStateThatDoesNotRemoveTheDismissibleFromTreeShouldThrowError()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setState) => new ListView(
                dragStartBehavior: DragStartBehavior.Down,
                itemExtent: 100.0,
                children:
                [
                    new Dismissible(
                        dragStartBehavior: DragStartBehavior.Down,
                        key: new ValueKey<int>(1),
                        onDismissed: direction => setState(() =>
                        {
                            ReportedDismissDirection = direction;
                            Assert.False(DismissedItems.Contains(1));
                            DismissedItems.Add(1);
                        }),
                        crossAxisEndOffset: CrossAxisEndOffset,
                        child: new SizedBox(width: 100.0, height: 100.0, child: new Text(1.ToString()))),
                ]))));
        Assert.Empty(DismissedItems);
        DismissItem(tester, 1, gestureDirection: AxisDirection.Right);
        Assert.Equal((int[])[1], DismissedItems);
        FlutterError error = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[^1].Level);
        Assert.Equal(
            "Make sure to implement the onDismissed handler and to immediately\n"
                + "remove the Dismissible widget from the application once that\n"
                + "handler has fired.\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[^1].ToStringDeep()));
        Assert.Equal(
            "FlutterError\n"
                + "   A dismissed Dismissible widget is still part of the tree.\n"
                + "   Make sure to implement the onDismissed handler and to immediately\n"
                + "   remove the Dismissible widget from the application once that\n"
                + "   handler has fired.\n",
            error.ToStringDeep());
    }

    [Fact(DisplayName = "Dismissible.behavior should behave correctly during hit testing")]
    public void DismissibleBehaviorShouldBehaveCorrectlyDuringHitTesting()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool didReceivePointerDown = false;

        Widget BuildStack(Widget child)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Stack(
                    children:
                    [
                        new Listener(
                            onPointerDown: _ => didReceivePointerDown = true,
                            child: new Container(width: 100.0, height: 100.0, color: new Color(0xFF00FF00))),
                        child,
                    ]));
        }

        tester.PumpWidget(BuildStack(child: new Dismissible(
            key: new ValueKey<int>(1),
            child: new SizedBox(width: 100.0, height: 100.0))));
        tester.TapAt(new Offset(10.0, 10.0));
        Assert.False(didReceivePointerDown);

        void PumpWidgetTree(HitTestBehavior behavior)
        {
            tester.PumpWidget(BuildStack(child: new Dismissible(
                key: new ValueKey<int>(1),
                behavior: behavior,
                child: new SizedBox(width: 100.0, height: 100.0))));
        }

        didReceivePointerDown = false;
        PumpWidgetTree(HitTestBehavior.DeferToChild);
        tester.TapAt(new Offset(10.0, 10.0));
        Assert.True(didReceivePointerDown);

        didReceivePointerDown = false;
        PumpWidgetTree(HitTestBehavior.Opaque);
        tester.TapAt(new Offset(10.0, 10.0));
        Assert.False(didReceivePointerDown);

        didReceivePointerDown = false;
        PumpWidgetTree(HitTestBehavior.Translucent);
        tester.TapAt(new Offset(10.0, 10.0));
        Assert.True(didReceivePointerDown);
    }

    [Fact(DisplayName = "DismissDirection.none does not trigger dismiss")]
    public void DismissDirectionNoneDoesNotTriggerDismiss()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(
            dismissDirection: DismissDirection.None,
            scrollPhysics: new NeverScrollableScrollPhysics()));
        Assert.Empty(DismissedItems);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        DismissItem(tester, 0, gestureDirection: AxisDirection.Up);
        DismissItem(tester, 0, gestureDirection: AxisDirection.Down);
        Finds.OneWidget(Find.Text("0"));
    }

    [Fact(DisplayName = "DismissDirection.none does not prevent scrolling")]
    public void DismissDirectionNoneDoesNotPreventScrolling()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new ScrollController();

        tester.PumpWidget(BuildTest(controller: controller, dismissDirection: DismissDirection.None));
        Assert.Empty(DismissedItems);
        Assert.Equal(0.0, controller.Offset);

        DismissItem(tester, 0, gestureDirection: AxisDirection.Left);
        Assert.Equal(0.0, controller.Offset);
        DismissItem(tester, 0, gestureDirection: AxisDirection.Right);
        Assert.Equal(0.0, controller.Offset);
        DismissItem(tester, 0, gestureDirection: AxisDirection.Down);
        Assert.Equal(0.0, controller.Offset);
        DismissItem(tester, 0, gestureDirection: AxisDirection.Up);
        Assert.Equal(100.0, controller.Offset);
        controller.Dispose();
    }

    [Fact(DisplayName = "onUpdate")]
    public void OnUpdate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(BuildTest(scrollDirection: Axis.Horizontal));
        Assert.Empty(DismissedItems);

        // Unsuccessful dismiss, fractional progress reported
        DragItem(tester, 0, gestureDirection: AxisDirection.Right, amount: 20.0);
        Assert.Equal(0.2, ReportedDismissUpdateProgress);

        // Successful dismiss therefore threshold has been reached
        DismissItem(tester, 0, mechanism: FlingElement, gestureDirection: AxisDirection.Left);
        Finds.Nothing(Find.Text("0"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.EndToStart, ReportedDismissUpdateReachedDirection);
        Assert.True(ReportedDismissUpdateReached);
        Assert.True(ReportedDismissUpdatePreviousReached);
        Assert.Equal(1.0, ReportedDismissUpdateProgress);

        // Unsuccessful dismiss, threshold has not been reached
        CheckFlingItemAfterMovement(tester, 1, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("1"));
        Assert.Equal((int[])[0], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissUpdateReachedDirection);
        Assert.False(ReportedDismissUpdateReached);
        Assert.False(ReportedDismissUpdatePreviousReached);
        Assert.Equal(0.0, ReportedDismissUpdateProgress);

        // Another successful dismiss from another direction
        DismissItem(tester, 1, mechanism: FlingElement, gestureDirection: AxisDirection.Right);
        Finds.Nothing(Find.Text("1"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissUpdateReachedDirection);
        Assert.True(ReportedDismissUpdateReached);
        Assert.True(ReportedDismissUpdatePreviousReached);
        Assert.Equal(1.0, ReportedDismissUpdateProgress);

        tester.PumpWidget(BuildTest(
            scrollDirection: Axis.Horizontal,
            confirmDismiss: (context, dismissDirection) => Task.FromResult<bool?>(false)));

        // Threshold has been reached but dismiss was not confirmed
        DismissItem(tester, 2, mechanism: FlingElement, gestureDirection: AxisDirection.Right);
        Finds.OneWidget(Find.Text("2"));
        Assert.Equal((int[])[0, 1], DismissedItems);
        Assert.Equal(DismissDirection.StartToEnd, ReportedDismissUpdateReachedDirection);
        Assert.False(ReportedDismissUpdateReached);
        Assert.False(ReportedDismissUpdatePreviousReached);
        Assert.Equal(0.0, ReportedDismissUpdateProgress);
    }

    [Fact(DisplayName = "Change direction does not lose child state")]
    public void ChangeDirectionDoesNotLoseChildState()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/108961
        Widget BuildFrame(DismissDirection direction)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Dismissible(
                    dragStartBehavior: DragStartBehavior.Down,
                    direction: direction,
                    key: new ValueKey<string>("Dismissible"),
                    resizeDuration: null,
                    child: new SizedBox(width: 100.0, height: 100.0, child: new Text("I Love Flutter!"))));
        }

        tester.PumpWidget(BuildFrame(DismissDirection.Horizontal));
        RenderBox textRenderObjectBegin = tester.RenderObject<RenderBox>(Find.Text("I Love Flutter!"));

        tester.PumpWidget(BuildFrame(DismissDirection.None));
        RenderBox textRenderObjectEnd = tester.RenderObject<RenderBox>(Find.Text("I Love Flutter!"));

        Assert.True(ReferenceEquals(textRenderObjectBegin, textRenderObjectEnd));
    }

    private static Widget BuildTest(
        Axis scrollDirection = Axis.Vertical,
        DismissDirection dismissDirection = DefaultDismissDirection,
        double? startToEndThreshold = null,
        TextDirection textDirection = TextDirection.Ltr,
        Func<BuildContext, DismissDirection, Task<bool?>>? confirmDismiss = null,
        ScrollController? controller = null,
        ScrollPhysics? scrollPhysics = null,
        Widget? background = null)
    {
        return new Directionality(
            textDirection: textDirection,
            child: new StatefulBuilder(builder: (context, setState) =>
            {
                Widget BuildDismissibleItem(int item)
                {
                    return new Dismissible(
                        dragStartBehavior: DragStartBehavior.Down,
                        key: new ValueKey<int>(item),
                        direction: dismissDirection,
                        confirmDismiss: confirmDismiss == null ? null : direction => confirmDismiss(context, direction),
                        onDismissed: direction => setState(() =>
                        {
                            ReportedDismissDirection = direction;
                            Assert.False(DismissedItems.Contains(item));
                            DismissedItems.Add(item);
                        }),
                        onResize: () => Assert.False(DismissedItems.Contains(item)),
                        onUpdate: details =>
                        {
                            ReportedDismissUpdateReachedDirection = details.Direction;
                            ReportedDismissUpdateReached = details.Reached;
                            ReportedDismissUpdatePreviousReached = details.PreviousReached;
                            ReportedDismissUpdateProgress = details.Progress;
                        },
                        background: background,
                        dismissThresholds: startToEndThreshold == null
                            ? new Dictionary<DismissDirection, double>()
                            : new Dictionary<DismissDirection, double>
                            {
                                [DismissDirection.StartToEnd] = startToEndThreshold.Value,
                            },
                        crossAxisEndOffset: CrossAxisEndOffset,
                        child: new SizedBox(width: 100.0, height: 100.0, child: new Text(item.ToString())));
                }

                return new Container(
                    padding: EdgeInsets.All(10.0),
                    child: new ListView(
                        physics: scrollPhysics,
                        controller: controller,
                        dragStartBehavior: DragStartBehavior.Down,
                        scrollDirection: scrollDirection,
                        itemExtent: 100.0,
                        children: ((int[])[0, 1, 2, 3, 4, 5, 6, 7, 8]).Where(i => !DismissedItems.Contains(i)).Select(
                            BuildDismissibleItem).ToList()));
            }));
    }

    private delegate void DismissMethod(FrameworkDartTester tester, Finder finder, AxisDirection gestureDirection);

    private static void DismissElement(FrameworkDartTester tester, Finder finder, AxisDirection gestureDirection)
    {
        Offset downLocation = default;
        Offset upLocation = default;
        switch (gestureDirection)
        {
            case AxisDirection.Left:
            {
                // getTopRight() returns a point that's just beyond itemWidget's right
                // edge and outside the Dismissible event listener's bounds.
                downLocation = tester.GetTopRight(finder) + new Offset(-0.1, 0.0);
                upLocation = tester.GetTopLeft(finder) + new Offset(-0.1, 0.0);
                break;
            }
            case AxisDirection.Right:
            {
                // we do the same thing here to keep the test symmetric
                downLocation = tester.GetTopLeft(finder) + new Offset(0.1, 0.0);
                upLocation = tester.GetTopRight(finder) + new Offset(0.1, 0.0);
                break;
            }
            case AxisDirection.Up:
            {
                // getBottomLeft() returns a point that's just below itemWidget's bottom
                // edge and outside the Dismissible event listener's bounds.
                downLocation = tester.GetBottomLeft(finder) + new Offset(0.0, -0.1);
                upLocation = tester.GetTopLeft(finder) + new Offset(0.0, -0.1);
                break;
            }
            case AxisDirection.Down:
            {
                // again with doing the same here for symmetry
                downLocation = tester.GetTopLeft(finder) + new Offset(0.1, 0.0);
                upLocation = tester.GetBottomLeft(finder) + new Offset(0.1, 0.0);
                break;
            }
        }

        TestGesture gesture = tester.StartGesture(downLocation, kind: PointerDeviceKind.Touch);
        gesture.MoveTo(upLocation);
        gesture.Up();
    }

    private static void DragElement(
        FrameworkDartTester tester,
        Finder finder,
        AxisDirection gestureDirection,
        double amount)
    {
        Offset delta = gestureDirection switch
        {
            AxisDirection.Left => new Offset(-amount, 0.0),
            AxisDirection.Right => new Offset(amount, 0.0),
            AxisDirection.Up => new Offset(0.0, -amount),
            AxisDirection.Down => new Offset(0.0, amount),
        };
        tester.Drag(finder, delta);
    }

    private static void FlingElement(FrameworkDartTester tester, Finder finder, AxisDirection gestureDirection) =>
        FlingElement(tester, finder, gestureDirection, initialOffsetFactor: 0.0);

    private static void FlingElement(
        FrameworkDartTester tester,
        Finder finder,
        AxisDirection gestureDirection,
        double initialOffsetFactor)
    {
        Offset delta = gestureDirection switch
        {
            AxisDirection.Left => new Offset(-300.0, 0.0),
            AxisDirection.Right => new Offset(300.0, 0.0),
            AxisDirection.Up => new Offset(0.0, -300.0),
            AxisDirection.Down => new Offset(0.0, 300.0),
        };
        tester.Fling(finder, delta, 1000.0, initialOffset: delta * initialOffsetFactor);
    }

    private static void FlingElementFromZero(
        FrameworkDartTester tester,
        Finder finder,
        AxisDirection gestureDirection)
    {
        // This is a special case where we drag in one direction, then fling back so
        // that at the point of release, we're at exactly the point at which we
        // started, but with velocity. This is needed to check a boundary condition
        // in the flinging behavior.
        FlingElement(tester, finder, gestureDirection: gestureDirection, initialOffsetFactor: -1.0);
    }

    private static void DismissItem(
        FrameworkDartTester tester,
        int item,
        AxisDirection gestureDirection,
        DismissMethod? mechanism = null)
    {
        mechanism ??= DismissElement;
        Finder itemFinder = Find.Text(item.ToString());
        Finds.OneWidget(itemFinder);

        mechanism(tester, itemFinder, gestureDirection: gestureDirection);
        tester.PumpAndSettle();
    }

    private static void DragItem(FrameworkDartTester tester, int item, AxisDirection gestureDirection, double amount)
    {
        Finder itemFinder = Find.Text(item.ToString());
        Finds.OneWidget(itemFinder);

        DragElement(tester, itemFinder, gestureDirection: gestureDirection, amount: amount);
        tester.Pump();
    }

    private static void CheckFlingItemBeforeMovementEnd(
        FrameworkDartTester tester,
        int item,
        AxisDirection gestureDirection,
        DismissMethod? mechanism = null)
    {
        mechanism ??= RollbackElement;
        Finder itemFinder = Find.Text(item.ToString());
        Finds.OneWidget(itemFinder);

        mechanism(tester, itemFinder, gestureDirection: gestureDirection);

        tester.Pump();
        // start the slide
        tester.Pump(TimeSpan.FromMilliseconds(100));
    }

    private static void CheckFlingItemAfterMovement(
        FrameworkDartTester tester,
        int item,
        AxisDirection gestureDirection,
        DismissMethod? mechanism = null)
    {
        mechanism ??= RollbackElement;
        Finder itemFinder = Find.Text(item.ToString());
        Finds.OneWidget(itemFinder);

        mechanism(tester, itemFinder, gestureDirection: gestureDirection);

        tester.Pump();
        // start the slide
        tester.Pump(TimeSpan.FromMilliseconds(300));
    }

    private static void RollbackElement(
        FrameworkDartTester tester,
        Finder finder,
        AxisDirection gestureDirection)
    {
        Offset delta = gestureDirection switch
        {
            AxisDirection.Left => new Offset(-30.0, 0.0),
            AxisDirection.Right => new Offset(30.0, 0.0),
            AxisDirection.Up => new Offset(0.0, -30.0),
            AxisDirection.Down => new Offset(0.0, 30.0),
        };
        tester.Fling(finder, delta, 1000.0);
    }

    private sealed class Test1215DismissibleWidget : StatelessWidget
    {
        public string Text { get; }

        public Test1215DismissibleWidget(string text, Key? key = null) : base(key: key)
        {
            Text = text;
        }

        public override Widget Build(BuildContext context)
        {
            return new Dismissible(
                dragStartBehavior: DragStartBehavior.Down,
                key: new ObjectKey(Text),
                child: new AspectRatio(aspectRatio: 1.0, child: new Text(Text)));
        }
    }
}
