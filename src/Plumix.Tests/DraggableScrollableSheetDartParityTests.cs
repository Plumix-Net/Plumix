using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/draggable_scrollable_sheet_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DraggableScrollableSheetDartParityTests
{
    private static Widget BoilerplateWidget(
        Action? onButtonPressed,
        DraggableScrollableController? controller = null,
        int itemCount = 100,
        double initialChildSize = .5,
        double maxChildSize = 1.0,
        double minChildSize = .25,
        bool snap = false,
        List<double>? snapSizes = null,
        TimeSpan? snapAnimationDuration = null,
        double? itemExtent = null,
        Key? containerKey = null,
        Key? stackKey = null,
        Func<ScrollNotification, bool>? onScrollNotification = null,
        Func<DraggableScrollableNotification, bool>? onDraggableScrollableNotification = null,
        bool ignoreController = false,
        bool shouldCloseOnMinExtent = true)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Stack(
                    key: stackKey,
                    children:
                    [
                        new TestButton(onPressed: onButtonPressed, child: new Text("TapHere")),
                        new DraggableScrollableActuator(child: new DraggableScrollableSheet(
                            controller: controller,
                            maxChildSize: maxChildSize,
                            minChildSize: minChildSize,
                            initialChildSize: initialChildSize,
                            snap: snap,
                            snapSizes: snapSizes,
                            snapAnimationDuration: snapAnimationDuration,
                            shouldCloseOnMinExtent: shouldCloseOnMinExtent,
                            builder: (context, scrollController) => new NotificationListener<ScrollNotification>(
                                onNotification: onScrollNotification,
                                child: new NotificationListener<DraggableScrollableNotification>(
                                    onNotification: onDraggableScrollableNotification,
                                    child: new ColoredBox(
                                        key: containerKey,
                                        color: new Color(0xFFABCDEF),
                                        child: ListView.Builder(
                                            controller: ignoreController ? null : scrollController,
                                            itemExtent: itemExtent,
                                            itemCount: itemCount,
                                            itemBuilder: (context, index) => new Text($"Item {index}"))))))),
                    ])));
    }

    [Fact(DisplayName = "Do not crash when replacing scroll position during the drag")]
    public void DoNotCrashWhenReplacingScrollPositionDuringTheDrag()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/89681
        bool showScrollbars = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Align(
                    alignment: Alignment.BottomCenter,
                    child: new DraggableScrollableSheet(
                        initialChildSize: 0.7,
                        minChildSize: 0.2,
                        maxChildSize: 0.9,
                        expand: false,
                        builder: (context, scrollController) =>
                        {
                            showScrollbars = !showScrollbars;
                            // Change the scroll behavior will trigger scroll position replace.
                            ScrollBehavior behavior = new ScrollBehavior().CopyWith(scrollbars: showScrollbars);
                            return new ScrollConfiguration(
                                behavior: behavior,
                                child: ListView.Builder(
                                    physics: new BouncingScrollPhysics(),
                                    controller: scrollController,
                                    itemCount: 100,
                                    itemBuilder: (_, index) => new SizedBox(
                                        height: 100.0,
                                        child: new ColoredBox(
                                            color: DartTestUtils.GetTestColor(index),
                                            child: new Text($"Item {index}")))));
                        })))));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, 200.0), 350.0);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Scrolls correct amount when maxChildSize < 1.0")]
    public void ScrollsCorrectAmountWhenMaxChildSize10()
    {
        using var tester = new FrameworkDartTester();
        Key key = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(
            null,
            maxChildSize: .6,
            initialChildSize: .25,
            itemExtent: 25.0,
            containerKey: key));

        Assert.Equal(Rect.FromLTRB(0.0, 450.0, 800.0, 600.0), tester.GetRect(Find.ByKey(key)));
        tester.Drag(Find.Text("Item 5"), new Offset(0.0, -125.0));
        tester.PumpAndSettle();
        Assert.Equal(Rect.FromLTRB(0.0, 325.0, 800.0, 600.0), tester.GetRect(Find.ByKey(key)));
    }

    [Fact(DisplayName = "Scrolls correct amount when maxChildSize == 1.0")]
    public void ScrollsCorrectAmountWhenMaxChildSize102()
    {
        using var tester = new FrameworkDartTester();
        Key key = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(null, initialChildSize: .25, itemExtent: 25.0, containerKey: key));

        Assert.Equal(Rect.FromLTRB(0.0, 450.0, 800.0, 600.0), tester.GetRect(Find.ByKey(key)));
        tester.Drag(Find.Text("Item 5"), new Offset(0.0, -125.0));
        tester.PumpAndSettle();
        Assert.Equal(Rect.FromLTRB(0.0, 325.0, 800.0, 600.0), tester.GetRect(Find.ByKey(key)));
    }

    [Fact(DisplayName = "Invalid snap targets throw assertion errors.")]
    public void InvalidSnapTargetsThrowAssertionErrors()
    {
        /* TODO experimentalLeakTesting: LeakTesting.settings.withIgnoredAll() */
    }

    [Theory(DisplayName = "Scroll Physics Can be dragged up without covering its container")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeDraggedUpWithoutCoveringItsContainer(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(BoilerplateWidget(() => taps++));

        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 31"));

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(2, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.OneWidget(Find.Text("Item 31"));
    }

    [Theory(DisplayName = "Scroll Physics Can be dragged down when not full height")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeDraggedDownWhenNotFullHeight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BoilerplateWidget(null));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 36"));

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, 325.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 36"));
    }

    [Theory(DisplayName = "Scroll Physics Can be dragged down when list is shorter than full height")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeDraggedDownWhenListIsShorterThanFullHeight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BoilerplateWidget(null, itemCount: 30, initialChildSize: .25));

        Finds.OneWidget(Find.Text("Item 1").HitTestable());
        Finds.Nothing(Find.Text("Item 29").HitTestable());

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -325.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 1").HitTestable());
        Finds.OneWidget(Find.Text("Item 29").HitTestable());

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, 325.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 1").HitTestable());
        Finds.Nothing(Find.Text("Item 29").HitTestable());
    }

    [Theory(DisplayName =
        "Scroll Physics Can be dragged up and cover its container and scroll in single motion, and then "
        + "dragged back down")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeDraggedUpAndCoverItsContainerAndScrollInSingleMotionAndThenDraggedBackDown(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(BoilerplateWidget(() => taps++));

        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 36"));

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -325.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.OneWidget(Find.Text("Item 36"));

        tester.DragFrom(new Offset(20.0, 20.0), new Offset(0.0, 325.0));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(2, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 18"));
        Finds.Nothing(Find.Text("Item 36"));
    }

    [Theory(DisplayName = "Scroll Physics Can be flung up gently")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeFlungUpGently(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(BoilerplateWidget(() => taps++));

        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 36"));
        Finds.Nothing(Find.Text("Item 70"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -200.0), 350.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(2, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.OneWidget(Find.Text("Item 36"));
        Finds.Nothing(Find.Text("Item 70"));
    }

    [Theory(DisplayName = "Scroll Physics Can be flung up")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeFlungUp(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(BoilerplateWidget(() => taps++));

        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 70"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -200.0), 2000.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.Nothing(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 21"));
        if (platform == TargetPlatform.MacOS)
        {
            Finds.OneWidget(Find.Text("Item 40"));
        }
        else
        {
            Finds.OneWidget(Find.Text("Item 70"));
        }
    }

    [Theory(DisplayName = "Scroll Physics Can be flung down when not full height")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeFlungDownWhenNotFullHeight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BoilerplateWidget(null));
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 36"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, 325.0), 2000.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 36"));
    }

    [Theory(DisplayName = "Scroll Physics Can be flung up and then back down")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CanBeFlungUpAndThenBackDown(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(BoilerplateWidget(() => taps++));

        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 70"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -200.0), 2000.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.Nothing(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 21"));
        if (platform == TargetPlatform.MacOS)
        {
            Finds.OneWidget(Find.Text("Item 40"));
            tester.Fling(Find.Text("Item 40"), new Offset(0.0, 200.0), 2000.0);
        }
        else
        {
            Finds.OneWidget(Find.Text("Item 70"));
            tester.Fling(Find.Text("Item 70"), new Offset(0.0, 200.0), 2000.0);
        }
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 70"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, 200.0), 2000.0);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(2, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 21"));
        Finds.Nothing(Find.Text("Item 70"));
    }

    [Theory(DisplayName = "Scroll Physics Ballistic animation on fling can be interrupted")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BallisticAnimationOnFlingCanBeInterrupted(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        int taps = 0;
        tester.PumpWidget(BoilerplateWidget(() => taps++));

        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(1, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 31"));
        Finds.Nothing(Find.Text("Item 70"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -200.0), 2000.0);
        // Don't pump and settle because we want to interrupt the ballistic scrolling animation.
        Finds.OneWidget(Find.Text("TapHere"));
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(2, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 31"));
        Finds.Nothing(Find.Text("Item 70"));

        // Use `dragFrom` here because calling `drag` on a list item without
        // first calling `pumpAndSettle` fails with a hit test error.
        tester.DragFrom(new Offset(0.0, 200.0), new Offset(0.0, 200.0));
        tester.PumpAndSettle();

        // Verify that the ballistic animation has canceled and the sheet has
        // returned to it's original position.
        tester.Tap(Find.Text("TapHere"));
        Assert.Equal(3, taps);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 31"));
        Finds.Nothing(Find.Text("Item 70"));
    }

    [Fact(DisplayName = "Scroll Physics Ballistic animation on fling should not leak Ticker")]
    public void BallisticAnimationOnFlingShouldNotLeakTicker()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/101061
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Align(
                    alignment: Alignment.BottomCenter,
                    child: new DraggableScrollableSheet(
                        initialChildSize: 0.8,
                        minChildSize: 0.2,
                        maxChildSize: 0.9,
                        expand: false,
                        builder: (_, scrollController) => ListView.Builder(
                            physics: new BouncingScrollPhysics(),
                            controller: scrollController,
                            itemCount: 100,
                            itemBuilder: (_, index) => new SizedBox(
                                height: 100.0,
                                child: new ColoredBox(
                                    color: DartTestUtils.GetTestColor(index),
                                    child: new Text($"Item {index}")))))))));

        tester.FlingFrom(tester.GetCenter(Find.Text("Item 1")), new Offset(0.0, 50.0), 10000.0);

        // Pumps several times to let the DraggableScrollableSheet react to scroll position changes.
        const int numberOfPumpsBeforeError = 22;
        for (int i = 0; i < numberOfPumpsBeforeError; i++)
        {
            tester.Pump(TimeSpan.FromMilliseconds(10));
        }

        // Dispose the DraggableScrollableSheet
        tester.PumpWidget(SizedBox.Shrink());

        // When a Ticker leaks an exception is thrown
        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "Does not snap away from initial child on build")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DoesNotSnapAwayFromInitialChildOnBuild(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Key containerKey = new ValueKey<string>("container");
        Key stackKey = new ValueKey<string>("stack");
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            initialChildSize: .7,
            containerKey: containerKey,
            stackKey: stackKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        // The sheet should not have snapped.
        Assert.Equal(
            .7,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Does not snap away from initial child on X.reset()")]
    [InlineData(false)]
    [InlineData(true)]
    public void DoesNotSnapAwayFromInitialChildOnXReset(bool useActuator)
    {
        using var tester = new FrameworkDartTester();
        Key containerKey = new ValueKey<string>("container");
        Key stackKey = new ValueKey<string>("stack");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            snap: true,
            containerKey: containerKey,
            stackKey: stackKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -.4 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        if (useActuator)
        {
            DraggableScrollableActuator.Reset(tester.Element(Find.ByKey(containerKey)));
        }
        else
        {
            controller.Reset();
        }
        tester.PumpAndSettle();

        // The sheet should have reset without snapping away from initial child.
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Zero velocity drag snaps to nearest snap target with snapAnimationDuration: X")]
    [InlineData(TargetPlatform.Android, null)]
    [InlineData(TargetPlatform.Android, 2)]
    [InlineData(TargetPlatform.Fuchsia, null)]
    [InlineData(TargetPlatform.Fuchsia, 2)]
    [InlineData(TargetPlatform.IOS, null)]
    [InlineData(TargetPlatform.IOS, 2)]
    [InlineData(TargetPlatform.Linux, null)]
    [InlineData(TargetPlatform.Linux, 2)]
    [InlineData(TargetPlatform.MacOS, null)]
    [InlineData(TargetPlatform.MacOS, 2)]
    [InlineData(TargetPlatform.Windows, null)]
    [InlineData(TargetPlatform.Windows, 2)]
    public void ZeroVelocityDragSnapsToNearestSnapTargetWithSnapAnimationDurationX(TargetPlatform platform,
        int? snapSeconds)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            stackKey: stackKey,
            containerKey: containerKey,
            snapSizes: [.25, .5, .75, 1.0],
            snapAnimationDuration: snapSeconds is { } seconds ? TimeSpan.FromSeconds(seconds) : null));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        // We are dragging up, but we'll snap down because we're closer to .75 than 1.
        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -.35 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            .75,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Drag up and snap up.
        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -.2 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Drag down and snap up.
        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .1 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Drag down and snap down.
        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .45 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Fling up with negligible velocity and snap down.
        tester.Fling(Find.Text("Item 1"), new Offset(0.0, .1 * screenHeight), 1.0);
        tester.PumpAndSettle();
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Setting snapSizes to X resolves to min and max")]
    [InlineData(TargetPlatform.Android, null)]
    [InlineData(TargetPlatform.Android, new double[0])]
    [InlineData(TargetPlatform.Fuchsia, null)]
    [InlineData(TargetPlatform.Fuchsia, new double[0])]
    [InlineData(TargetPlatform.IOS, null)]
    [InlineData(TargetPlatform.IOS, new double[0])]
    [InlineData(TargetPlatform.Linux, null)]
    [InlineData(TargetPlatform.Linux, new double[0])]
    [InlineData(TargetPlatform.MacOS, null)]
    [InlineData(TargetPlatform.MacOS, new double[0])]
    [InlineData(TargetPlatform.Windows, null)]
    [InlineData(TargetPlatform.Windows, new double[0])]
    public void SettingSnapSizesToXResolvesToMinAndMax(TargetPlatform platform, double[]? snapSizes)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            stackKey: stackKey,
            containerKey: containerKey,
            snapSizes: snapSizes?.ToList()));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -.4 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .7 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            .25,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Min and max are implicitly added to snapSizes")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void MinAndMaxAreImplicitlyAddedToSnapSizes(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            stackKey: stackKey,
            containerKey: containerKey,
            snapSizes: [.5]));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -.4 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .7 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            .25,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Changes to widget parameters are propagated")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ChangesToWidgetParametersArePropagated(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(null, stackKey: stackKey, containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Pump the same widget but with a new initial child size.
        tester.PumpWidget(BoilerplateWidget(
            null,
            stackKey: stackKey,
            containerKey: containerKey,
            initialChildSize: .6));
        tester.PumpAndSettle();

        // We jump to the new initial size because the sheet hasn't changed yet.
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Pump the same widget but with a new max child size.
        tester.PumpWidget(BoilerplateWidget(
            null,
            stackKey: stackKey,
            containerKey: containerKey,
            initialChildSize: .6,
            maxChildSize: .9));
        tester.PumpAndSettle();

        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, -.6 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            .9,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Pump the same widget but with a new max child size and initial size.
        tester.PumpWidget(BoilerplateWidget(
            null,
            stackKey: stackKey,
            containerKey: containerKey,
            maxChildSize: .8,
            initialChildSize: .7));
        tester.PumpAndSettle();

        // The max child size has been reduced, we should be rebuilt at the new
        // max of .8. We changed the initial size again, but the sheet has already
        // been changed so the new initial is ignored.
        Assert.Equal(
            .8,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .2 * screenHeight));

        // Pump the same widget but with snapping enabled.
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            stackKey: stackKey,
            containerKey: containerKey,
            maxChildSize: .8,
            snapSizes: [.5]));
        tester.PumpAndSettle();

        // Sheet snaps immediately on a change to snap.
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        List<double> snapSizes = [.6];

        // Change the snap sizes.
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            stackKey: stackKey,
            containerKey: containerKey,
            maxChildSize: .8,
            snapSizes: snapSizes));
        tester.PumpAndSettle();

        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Fling snaps in direction of momentum")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void FlingSnapsInDirectionOfMomentum(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            stackKey: stackKey,
            containerKey: containerKey,
            snapSizes: [.5, .75]));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -.1 * screenHeight), 1000.0);
        tester.PumpAndSettle();
        Assert.Equal(
            .75,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, .3 * screenHeight), 1000.0);
        tester.PumpAndSettle();
        Assert.Equal(
            .25,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Theory(DisplayName = "Changing parameters with an un-listened controller doesn't throw")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ChangingParametersWithAnUnListenedControllerDoesntThrow(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(BoilerplateWidget(null, snap: true, ignoreController: true));
        tester.PumpAndSettle();
        tester.PumpWidget(BoilerplateWidget(null, snap: true));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Transitioning between scrollable children sharing a scroll controller will not throw")]
    public void TransitioningBetweenScrollableChildrenSharingAScrollControllerWillNotThrow()
    {
        using var tester = new FrameworkDartTester();
        int s = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new DraggableScrollableSheet(
            initialChildSize: 0.25,
            snap: true,
            snapSizes: [0.25, 0.5, 1.0],
            builder: (context, scrollController) => new PrimaryScrollController(
                controller: scrollController,
                child: new AnimatedSwitcher(
                    duration: TimeSpan.FromMilliseconds(500),
                    child: s % 2 == 0
                        ? new ListView(
                            children:
                            [
                                new TestButton(onPressed: () => setState(() => ++s), child: new Text("Switch to 2")),
                                new Container(height: 400.0, color: new Color(0xFF0000FF)),
                            ])
                        : new SingleChildScrollView(child: new Column(
                            children:
                            [
                                new TestButton(onPressed: () => setState(() => ++s), child: new Text("Switch to 1")),
                                new Container(height: 400.0, color: new Color(0xFF0000FF)),
                            ]))))))));

        // Trigger the AnimatedSwitcher between ListViews
        tester.Tap(Find.Text("Switch to 2"));
        tester.Pump();
    }

    [Fact(DisplayName = "ScrollNotification correctly dispatched when flung without covering its container")]
    public void ScrollNotificationCorrectlyDispatchedWhenFlungWithoutCoveringItsContainer()
    {
        using var tester = new FrameworkDartTester();
        List<Type> notificationTypes = [];
        tester.PumpWidget(BoilerplateWidget(
            null,
            onScrollNotification: notification =>
            {
                notificationTypes.Add(notification.GetType());
                return false;
            }));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -200.0), 200.0);
        tester.PumpAndSettle();

        // TODO(itome): Make sure UserScrollNotification and ScrollUpdateNotification are called correctly.
        List<Type> types = [typeof(ScrollStartNotification), typeof(ScrollEndNotification)];
        Assert.Equal(types, notificationTypes);
    }

    [Fact(DisplayName = "ScrollNotification correctly dispatched when flung with contents scroll")]
    public void ScrollNotificationCorrectlyDispatchedWhenFlungWithContentsScroll()
    {
        using var tester = new FrameworkDartTester();
        List<Type> notificationTypes = [];
        tester.PumpWidget(BoilerplateWidget(
            null,
            onScrollNotification: notification =>
            {
                notificationTypes.Add(notification.GetType());
                return false;
            }));

        tester.FlingFrom(new Offset(0.0, 325.0), new Offset(0.0, -325.0), 200.0);
        tester.PumpAndSettle();

        List<Type> types =
        [
            typeof(ScrollStartNotification),
            typeof(UserScrollNotification),
            .. Enumerable.Repeat(typeof(ScrollUpdateNotification), 5).ToList(),
            typeof(ScrollEndNotification),
            typeof(UserScrollNotification),
        ];
        Assert.Equal(types, notificationTypes);
    }

    [Fact(DisplayName = "Emits DraggableScrollableNotification with shouldCloseOnMinExtent set to non-default value")]
    public void EmitsDraggableScrollableNotificationWithShouldCloseOnMinExtentSetToNonDefaultVal()
    {
        using var tester = new FrameworkDartTester();
        DraggableScrollableNotification? receivedNotification = null;
        tester.PumpWidget(BoilerplateWidget(
            null,
            shouldCloseOnMinExtent: false,
            onDraggableScrollableNotification: notification =>
            {
                receivedNotification = notification;
                return false;
            }));

        tester.FlingFrom(new Offset(0.0, 325.0), new Offset(0.0, -325.0), 200.0);
        tester.PumpAndSettle();
        Assert.False(receivedNotification!.ShouldCloseOnMinExtent);
    }

    [Fact(DisplayName = "Do not crash when remove the tree during animation.")]
    public void DoNotCrashWhenRemoveTheTreeDuringAnimation()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/89214
        tester.PumpWidget(BoilerplateWidget(null, onScrollNotification: notification => false));

        tester.FlingFrom(new Offset(0.0, 325.0), new Offset(0.0, 325.0), 200.0);

        // The animation is running.
        tester.PumpWidget(SizedBox.Shrink());

        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "Can X to arbitrary positions")]
    [InlineData(true)]
    [InlineData(false)]
    public void CanXToArbitraryPositions(bool shouldAnimate)
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;
        // Use a local helper to animate so we can share code across a jumpTo test
        // and an animateTo test.
        void GoTo(double size)
        {
            if (shouldAnimate)
            {
                controller.AnimateTo(size, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
            }
            else
            {
                controller.JumpTo(size);
            }
        }

        // If we're animating, pump will call four times, two of which are for the
        // animation duration.
        int expectedPumpCount = shouldAnimate ? 4 : 2;

        GoTo(.6);
        Assert.Equal(expectedPumpCount, tester.PumpAndSettle());
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 20"));
        Finds.Nothing(Find.Text("Item 70"));

        GoTo(.4);
        Assert.Equal(expectedPumpCount, tester.PumpAndSettle());
        Assert.Equal(
            .4,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        Finds.OneWidget(Find.Text("Item 1"));
        Finds.Nothing(Find.Text("Item 20"));
        Finds.Nothing(Find.Text("Item 70"));

        tester.Fling(Find.Text("Item 1"), new Offset(0.0, -screenHeight), 100.0);
        tester.PumpAndSettle();
        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 20"));
        Finds.Nothing(Find.Text("Item 70"));

        // Programmatic control does not affect the inner scrollable's position.
        GoTo(.8);
        Assert.Equal(expectedPumpCount, tester.PumpAndSettle());
        Assert.Equal(
            .8,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        Finds.Nothing(Find.Text("Item 1"));
        Finds.OneWidget(Find.Text("Item 20"));
        Finds.Nothing(Find.Text("Item 70"));

        // Attempting to move to a size too big or too small instead moves to the
        // min or max child size.
        GoTo(.5);
        tester.PumpAndSettle();
        GoTo(0.0);
        Assert.Equal(expectedPumpCount, tester.PumpAndSettle());
        Assert.Equal(
            .25,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "Can animateTo with a nonlinear curve")]
    public void CanAnimateToWithANonlinearCurve()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        controller.AnimateTo(.6, curve: Curves.Linear, duration: TimeSpan.FromMilliseconds(100));
        // We need to call one pump first to get the animation to start.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(
            .55,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        controller.AnimateTo(.7, curve: new Interval(.5, 1.0), duration: TimeSpan.FromMilliseconds(100));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // The curve should result in the sheet not moving for the first 50 ms.
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        tester.Pump(TimeSpan.FromMilliseconds(25));
        Assert.Equal(
            .65,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        tester.PumpAndSettle();
        Assert.Equal(
            .7,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "Can animateTo with a Curves.easeInOutBack curve begin min-size")]
    public void CanAnimateToWithACurvesEaseInOutBackCurveBeginMinSize()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            initialChildSize: 0.25,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        controller.AnimateTo(.6, curve: Curves.EaseInOutBack, duration: TimeSpan.FromMilliseconds(500));

        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "Can reuse a controller after the old controller is disposed")]
    public void CanReuseAControllerAfterTheOldControllerIsDisposed()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();

        // Pump a new sheet with the same controller. This will dispose of the old sheet first.
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        controller.JumpTo(.6);
        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "animateTo interrupts other animations")]
    public void AnimateToInterruptsOtherAnimations()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: BoilerplateWidget(null, controller: controller, stackKey: stackKey, containerKey: containerKey)));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        tester.FlingFrom(new Offset(0.0, .5 * screenHeight), new Offset(0.0, -.5 * screenHeight), 2000.0);
        // Wait until `flinFrom` finished dragging, but before the scrollable goes ballistic.
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(
            1.0,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        Finds.OneWidget(Find.Text("Item 1"));

        controller.AnimateTo(.9, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.PumpAndSettle();
        Assert.Equal(
            .9,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        // The ballistic animation should have been canceled so item 1 should still be visible.
        Finds.OneWidget(Find.Text("Item 1"));
    }

    [Fact(DisplayName = "Other animations interrupt animateTo")]
    public void OtherAnimationsInterruptAnimateTo()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: BoilerplateWidget(null, controller: controller, stackKey: stackKey, containerKey: containerKey)));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        controller.AnimateTo(1.0, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(
            .75,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Interrupt animation and drag downward.
        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .1 * screenHeight));
        tester.PumpAndSettle();
        Assert.Equal(
            .65,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "animateTo can be interrupted by other animateTo or jumpTo")]
    public void AnimateToCanBeInterruptedByOtherAnimateToOrJumpTo()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: BoilerplateWidget(null, controller: controller, stackKey: stackKey, containerKey: containerKey)));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        controller.AnimateTo(1.0, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(
            .75,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Interrupt animation with a new `animateTo`.
        controller.AnimateTo(.25, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Interrupt animation with a jump.
        controller.JumpTo(.6);
        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "Can get size and pixels")]
    public void CanGetSizeAndPixels()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        Assert.Equal(.25 * screenHeight, controller.SizeToPixels(.25));
        Assert.Equal(.25, controller.PixelsToSize(.25 * screenHeight));

        controller.AnimateTo(.6, duration: TimeSpan.FromMilliseconds(200), curve: Curves.Linear);
        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
        Assert.Equal(.6, controller.Size, Constants.PrecisionErrorTolerance);
        Assert.Equal(.6 * screenHeight, controller.Pixels, Constants.PrecisionErrorTolerance);

        tester.Drag(Find.Text("Item 5"), new Offset(0.0, .2 * screenHeight));
        Assert.Equal(.4, controller.Size, Constants.PrecisionErrorTolerance);
        Assert.Equal(.4 * screenHeight, controller.Pixels, Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "Cannot attach a controller to multiple sheets")]
    public void CannotAttachAControllerToMultipleSheets()
    {
        /* TODO experimentalLeakTesting: LeakTesting.settings.withIgnoredAll() */
    }

    [Fact(DisplayName = "Can listen for changes in sheet size")]
    public void CanListenForChangesInSheetSize()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        List<double> loggedSizes = [];
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        controller.AddListener(() => loggedSizes.Add(controller.Size));
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        // The initial size shouldn't be logged because no change has occurred yet.
        Assert.True(loggedSizes.Count == 0);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .1 * screenHeight), touchSlopY: 0.0);
        tester.PumpAndSettle();
        DartMatchers.Near([.4], loggedSizes);
        loggedSizes.Clear();

        tester.TimedDrag(
            Find.Text("Item 1"),
            new Offset(0.0, -.1 * screenHeight),
            TimeSpan.FromSeconds(1),
            frequency: 2.0);
        tester.PumpAndSettle();
        DartMatchers.Near([.45, .5], loggedSizes);
        loggedSizes.Clear();

        controller.JumpTo(.6);
        tester.PumpAndSettle();
        DartMatchers.Near([.6], loggedSizes);
        loggedSizes.Clear();

        controller.AnimateTo(1.0, duration: TimeSpan.FromMilliseconds(400), curve: Curves.Linear);
        tester.PumpAndSettle();
        DartMatchers.Near([.7, .8, .9, 1.0], loggedSizes);
        loggedSizes.Clear();

        DraggableScrollableActuator.Reset(tester.Element(Find.ByKey(containerKey)));
        tester.PumpAndSettle();
        DartMatchers.Near([.5], loggedSizes);
        loggedSizes.Clear();
    }

    [Fact(DisplayName = "Listener does not fire on parameter change and persists after change")]
    public void ListenerDoesNotFireOnParameterChangeAndPersistsAfterChange()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        List<double> loggedSizes = [];
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        controller.AddListener(() => loggedSizes.Add(controller.Size));
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        Assert.True(loggedSizes.Count == 0);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .1 * screenHeight), touchSlopY: 0.0);
        tester.PumpAndSettle();
        DartMatchers.Near([.4], loggedSizes);
        loggedSizes.Clear();

        // Update a parameter without forcing a change in the current size.
        tester.PumpWidget(BoilerplateWidget(
            null,
            minChildSize: .1,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        Assert.True(loggedSizes.Count == 0);

        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .1 * screenHeight), touchSlopY: 0.0);
        tester.PumpAndSettle();
        DartMatchers.Near([.3], loggedSizes);
        loggedSizes.Clear();
    }

    [Fact(DisplayName = "Listener fires if a parameter change forces a change in size")]
    public void ListenerFiresIfAParameterChangeForcesAChangeInSize()
    {
        using var tester = new FrameworkDartTester();
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        List<double> loggedSizes = [];
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        controller.AddListener(() => loggedSizes.Add(controller.Size));
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        Assert.True(loggedSizes.Count == 0);

        // Set a new `initialChildSize` which will trigger a size change because we
        // haven't moved away initial size yet.
        tester.PumpWidget(BoilerplateWidget(
            null,
            initialChildSize: .6,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        DartMatchers.Near([.6], loggedSizes);
        loggedSizes.Clear();

        // Move away from initial child size.
        tester.Drag(Find.Text("Item 1"), new Offset(0.0, .3 * screenHeight), touchSlopY: 0.0);
        tester.PumpAndSettle();
        DartMatchers.Near([.3], loggedSizes);
        loggedSizes.Clear();

        // Set a `minChildSize` greater than the current size.
        tester.PumpWidget(BoilerplateWidget(
            null,
            minChildSize: .4,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        DartMatchers.Near([.4], loggedSizes);
        loggedSizes.Clear();
    }

    [DebugOnlyFact(DisplayName = "Invalid controller interactions throw assertion errors")]
    public void InvalidControllerInteractionsThrowAssertionErrors()
    {
        using var tester = new FrameworkDartTester();
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        // Can't use a controller before attaching it.
        Assert.ThrowsAny<AssertionError>(() => controller.JumpTo(.1));

        Assert.ThrowsAny<AssertionError>(() => controller.Pixels);
        Assert.ThrowsAny<AssertionError>(() => controller.Size);
        Assert.ThrowsAny<AssertionError>(() => controller.PixelsToSize(0.0));
        Assert.ThrowsAny<AssertionError>(() => controller.SizeToPixels(0.0));

        tester.PumpWidget(BoilerplateWidget(null, controller: controller));

        // Can't jump or animate to invalid sizes.
        Assert.ThrowsAny<AssertionError>(() => controller.JumpTo(-1.0));
        Assert.ThrowsAny<AssertionError>(() => controller.JumpTo(1.1));
        Assert.ThrowsAny<AssertionError>(() => controller.AnimateTo(
            -1.0,
            duration: TimeSpan.FromMilliseconds(1),
            curve: Curves.Linear));
        Assert.ThrowsAny<AssertionError>(() => controller.AnimateTo(
            1.1,
            duration: TimeSpan.FromMilliseconds(1),
            curve: Curves.Linear));

        // Can't use animateTo with a zero duration.
        Assert.ThrowsAny<AssertionError>(() => controller.AnimateTo(
            .5,
            duration: TimeSpan.Zero,
            curve: Curves.Linear));
    }

    [DebugOnlyFact(DisplayName = "DraggableScrollableController must be attached before using any of its parameters")]
    public void DraggableScrollableControllerMustBeAttachedBeforeUsingAnyOfItsParameters()
    {
        using var tester = new FrameworkDartTester();
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        Assert.False(controller.IsAttached);
        Assert.ThrowsAny<AssertionError>(() => controller.Size);
        Widget boilerplate = BoilerplateWidget(null, minChildSize: 0.4, controller: controller);
        tester.PumpWidget(boilerplate);
        Assert.True(controller.IsAttached);
        Assert.NotNull(controller.Size);
    }

    [Fact(DisplayName = "DraggableScrollableController.animateTo after detach")]
    public void DraggableScrollableControllerAnimateToAfterDetach()
    {
        using var tester = new FrameworkDartTester();
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(() => { }, controller: controller));

        controller.AnimateTo(0.0, curve: Curves.Linear, duration: TimeSpan.FromMilliseconds(200));
        tester.Pump();

        // Dispose the DraggableScrollableSheet
        tester.PumpWidget(SizedBox.Shrink());
        // Controller should be detached and no exception should be thrown
        Assert.False(controller.IsAttached);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "DraggableScrollableSheet should not reset programmatic drag on rebuild")]
    public void DraggableScrollableSheetShouldNotResetProgrammaticDragOnRebuild()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/101114
        Key stackKey = new ValueKey<string>("stack");
        Key containerKey = new ValueKey<string>("container");
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        tester.PumpAndSettle();
        double screenHeight = tester.GetSize(Find.ByKey(stackKey)).Height;

        controller.JumpTo(.6);
        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Force an arbitrary rebuild by pushing a new widget.
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        // Sheet remains at .6.
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        controller.Reset();
        tester.PumpAndSettle();
        Assert.Equal(
            .5,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        controller.AnimateTo(.6, curve: Curves.Linear, duration: TimeSpan.FromMilliseconds(200));
        tester.PumpAndSettle();
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);

        // Force an arbitrary rebuild by pushing a new widget.
        tester.PumpWidget(BoilerplateWidget(
            null,
            controller: controller,
            stackKey: stackKey,
            containerKey: containerKey));
        // Sheet remains at .6.
        Assert.Equal(
            .6,
            tester.GetSize(Find.ByKey(containerKey)).Height / screenHeight,
            Constants.PrecisionErrorTolerance);
    }

    [Fact(DisplayName = "DraggableScrollableSheet should respect NeverScrollableScrollPhysics")]
    public void DraggableScrollableSheetShouldRespectNeverScrollableScrollPhysics()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/121021
        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);
        Widget BuildFrame(ScrollPhysics? physics)
        {
            return new TestWidgetsApp(home: new DraggableScrollableSheet(
                controller: controller,
                initialChildSize: 0.25,
                builder: (context, scrollController) => new ListView(
                    physics: physics,
                    controller: scrollController,
                    children: [new Text("Drag me!"), new Container(height: 10000.0, color: new Color(0xFF0000FF))])));
        }

        tester.PumpWidget(BuildFrame(new NeverScrollableScrollPhysics()));

        double initPixels = controller.Pixels;

        tester.Drag(Find.Text("Drag me!"), new Offset(0.0, -300.0));
        tester.PumpAndSettle();

        //Should not allow user scrolling.
        Assert.Equal(initPixels, controller.Pixels);

        tester.PumpWidget(BuildFrame(null));

        tester.Drag(Find.Text("Drag me!"), new Offset(0.0, -300.0));
        tester.PumpAndSettle();

        //Allow user scrolling.
        Assert.Equal(initPixels + 300.0, controller.Pixels);
    }

    [Fact(DisplayName = "DraggableScrollableSheet should not rebuild every frame while dragging")]
    public void DraggableScrollableSheetShouldNotRebuildEveryFrameWhileDragging()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/67219
        int buildCount = 0;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new DraggableScrollableSheet(
            initialChildSize: 0.25,
            snap: true,
            snapSizes: [0.25, 0.5, 1.0],
            builder: (context, scrollController) =>
            {
                buildCount++;
                return new ListView(
                    controller: scrollController,
                    children:
                    [
                        new Text("Drag me!"),
                        new TestButton(onPressed: () => setState(() => { }), child: new Text("Rebuild")),
                        new Container(height: 10000.0, color: new Color(0xFF0000FF)),
                    ]);
            }))));

        Assert.Equal(1, buildCount);

        tester.Fling(Find.Text("Drag me!"), new Offset(0.0, -300.0), 300.0);
        tester.PumpAndSettle();

        // No need to rebuild the scrollable sheet, as only position has changed.
        Assert.Equal(1, buildCount);

        tester.Tap(Find.Text("Rebuild"));
        tester.Pump();

        // DraggableScrollableSheet has rebuilt, so expect the builder to be called.
        Assert.Equal(2, buildCount);
    }

    [Fact(DisplayName = "DraggableScrollableSheet controller can be changed")]
    public void DraggableScrollableSheetControllerCanBeChanged()
    {
        using var tester = new FrameworkDartTester();
        var controller1 = new DraggableScrollableController();
        tester.AddTearDown(controller1.Dispose);
        var controller2 = new DraggableScrollableController();
        tester.AddTearDown(controller2.Dispose);
        List<double> loggedSizes = [];

        var controller = controller1;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new DraggableScrollableSheet(
            initialChildSize: 0.25,
            snap: true,
            snapSizes: [0.25, 0.5, 1.0],
            controller: controller,
            builder: (context, scrollController) => new ListView(
                controller: scrollController,
                children:
                [
                    new TestButton(
                        onPressed: () => setState(() => controller = controller2),
                        child: new Text("Switch controller")),
                    new Container(height: 10000.0, color: new Color(0xFF0000FF)),
                ])))));
        Assert.True(controller1.IsAttached);
        Assert.False(controller2.IsAttached);

        controller1.AddListener(() => loggedSizes.Add(controller1.Size));
        controller1.JumpTo(0.5);
        DartMatchers.Near([0.5], loggedSizes);
        loggedSizes.Clear();

        tester.Tap(Find.Text("Switch controller"));
        tester.Pump();

        Assert.False(controller1.IsAttached);
        Assert.True(controller2.IsAttached);

        controller2.AddListener(() => loggedSizes.Add(controller2.Size));
        controller2.JumpTo(1.0);
        DartMatchers.Near([1.0], loggedSizes);
    }

    [Fact(DisplayName = "DraggableScrollableSheet controller can be changed while animating")]
    public void DraggableScrollableSheetControllerCanBeChangedWhileAnimating()
    {
        using var tester = new FrameworkDartTester();
        var controller1 = new DraggableScrollableController();
        tester.AddTearDown(controller1.Dispose);
        var controller2 = new DraggableScrollableController();
        tester.AddTearDown(controller2.Dispose);

        var controller = controller1;
        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new DraggableScrollableSheet(
            initialChildSize: 0.25,
            snap: true,
            snapSizes: [0.25, 0.5, 1.0],
            controller: controller,
            builder: (context, scrollController) => new ListView(
                controller: scrollController,
                children:
                [
                    new TestButton(
                        onPressed: () => setState(() => controller = controller2),
                        child: new Text("Switch controller")),
                    new Container(height: 10000.0, color: new Color(0xFF0000FF)),
                ])))));
        Assert.True(controller1.IsAttached);
        Assert.False(controller2.IsAttached);

        controller1.AnimateTo(0.5, curve: Curves.Linear, duration: TimeSpan.FromMilliseconds(200));
        tester.Pump();

        tester.Tap(Find.Text("Switch controller"));
        tester.Pump();

        Assert.False(controller1.IsAttached);
        Assert.True(controller2.IsAttached);

        controller2.AnimateTo(1.0, curve: Curves.Linear, duration: TimeSpan.FromMilliseconds(200));
        tester.Pump();

        tester.PumpWidget(SizedBox.Shrink());
        Assert.False(controller1.IsAttached);
        Assert.False(controller2.IsAttached);
    }

    [DebugOnlyFact(DisplayName = "X dispatches creation in constructor.")]
    public void XDispatchesCreationInConstructor()
    {
        using var widgetTester = new FrameworkDartTester();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<DraggableScrollableController>(
                () => new DraggableScrollableController().Dispose()));
    }

    [Fact(DisplayName = "DraggableScrollableSheet respects shouldCloseOnMinExtent")]
    public void DraggableScrollableSheetRespectsShouldCloseOnMinExtent()
    {
        using var tester = new FrameworkDartTester();
        var controller = new DraggableScrollableController();
        DraggableScrollableNotification? receivedNotification = null;

        void PumpWidgetAndFling()
        {
            tester.PumpWidget(BoilerplateWidget(
                null,
                controller: controller,
                shouldCloseOnMinExtent: false,
                onDraggableScrollableNotification: notification =>
                {
                    receivedNotification = notification;
                    return false;
                }));

            tester.FlingFrom(new Offset(0.0, 325.0), new Offset(0.0, -325.0), 200.0);
            tester.PumpAndSettle();
        }

        PumpWidgetAndFling();
        Assert.False(receivedNotification!.ShouldCloseOnMinExtent);

        receivedNotification = null;
        controller.JumpTo(0.5);

        // Construct the widget a second time, to ensure didUpdateWidget is called.
        PumpWidgetAndFling();
        Assert.False(receivedNotification!.ShouldCloseOnMinExtent);
        controller.Dispose();
    }

    [Fact(DisplayName = "DraggableScrollableSheet snaps exactly to minChildSize")]
    public void DraggableScrollableSheetSnapsExactlyToMinChildSize()
    {
        using var tester = new FrameworkDartTester();
        double? lastExtent = null;

        tester.PumpWidget(BoilerplateWidget(
            null,
            snap: true,
            onDraggableScrollableNotification: notification =>
            {
                lastExtent = notification.Extent;
                return false;
            }));

        // One of the conditions for reproducing the round-off error.
        tester.Fling(Find.Text("Item 1"), new Offset(0.0, 100.0), 2000.0);
        tester.PumpFrames(tester.Widget<Widget>(Find.ByType<Directionality>()), TimeSpan.FromMilliseconds(500));
        Assert.Equal(.25, lastExtent);
    }

    [Fact(DisplayName = "DraggableScrollableSheet with BouncingScrollPhysics snaps when bouncing over max extent")]
    public void DraggableScrollableSheetWithBouncingScrollPhysicsSnapsWhenBouncingOverMaxExtent()
    {
        using var tester = new FrameworkDartTester();
        double? lastExtent = null;

        var controller = new DraggableScrollableController();
        tester.AddTearDown(controller.Dispose);

        List<Widget> children = Enumerable.Range(0, 12).Select(Widget (index) => new Padding(
            insets: EdgeInsets.Only(bottom: 10.0),
            child: new Container(color: new Color(0xFF00FF00), height: 100.0,
                child: new Text($"Item {index}")))).ToList();
        children.Insert(0, new Container(color: new Color(0xFF00FF00), height: 100.0));

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(builder: (context,
            setState) => new DraggableScrollableSheet(
            initialChildSize: 0.25,
            snap: true,
            snapSizes: [0.25, 0.5, 1.0],
            controller: controller,
            builder: (context, scrollController) => new NotificationListener<DraggableScrollableNotification>(
                onNotification: notification =>
                {
                    lastExtent = notification.Extent;
                    return false;
                },
                child: new ColoredBox(
                    color: new Color(0xFFABCDEF),
                    child: new CustomScrollView(
                        physics: new BouncingScrollPhysics(),
                        controller: scrollController,
                        slivers:
                        [
                            new SliverList(@delegate: new SliverChildBuilderDelegate(
                                (_, index) => children[index],
                                childCount: children.Count)),
                        ])))))));

        tester.PumpAndSettle();
        double itemHeight = tester.GetSize(Find.Text("Item 0")).Height;

        controller.JumpTo(1.0);
        tester.PumpAndSettle();

        tester.Fling(Find.Text("Item 0"), new Offset(0.0, -itemHeight), 100.0);
        tester.PumpFrames(tester.Widget<Widget>(Find.ByType<TestWidgetsApp>()), TimeSpan.FromMilliseconds(500));

        tester.Fling(Find.Text("Item 2"), new Offset(0.0, itemHeight), 500.0);
        tester.PumpFrames(tester.Widget<Widget>(Find.ByType<TestWidgetsApp>()), TimeSpan.FromMilliseconds(500));

        Assert.Equal(1.0, lastExtent);
    }
}
