using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/refresh_indicator_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class RefreshIndicatorUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Refresh Indicator - nested")]
    public void RefreshIndicatorNested()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            notificationPredicate: notification => notification.Depth == 1,
            onRefresh: Refresh,
            child: new SingleChildScrollView(
                scrollDirection: Axis.Horizontal,
                child: new SizedBox(
                    width: 600.0,
                    child: new ListView(
                        physics: new AlwaysScrollableScrollPhysics(),
                        children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                        {
                            return new SizedBox(height: 200.0, child: new Text(item));
                        }).ToList()))))));

        tester.Fling(Find.Text("A"), new Offset(300.0, 0.0), 1000.0); // horizontal fling
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator hide animation
        Assert.False(RefreshCalled);

        tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0); // vertical fling
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator hide animation
        Assert.True(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - reverse")]
    public void RefreshIndicatorReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                reverse: true,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X"))]))));

        tester.Fling(Find.Text("X"), new Offset(0.0, 600.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator hide animation
        Assert.True(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - reverse - position")]
    public void RefreshIndicatorReversePosition()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: HoldRefresh,
            child: new ListView(
                reverse: true,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X"))]))));

        tester.Fling(Find.Text("X"), new Offset(0.0, 600.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(tester.GetCenter(Find.ByType<RefreshProgressIndicator>()).Dy < 300.0);
    }

    [Fact(DisplayName = "RefreshIndicator - no movement")]
    public void RefreshIndicatorNoMovement()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X"))]))));

        // this fling is horizontal, not up or down
        tester.Fling(Find.Text("X"), new Offset(1.0, 0.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - not enough")]
    public void RefreshIndicatorNotEnough()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X"))]))));

        tester.Fling(Find.Text("X"), new Offset(0.0, 50.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - just enough")]
    public void RefreshIndicatorJustEnough()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X"))]))));

        tester.Fling(Find.Text("X"), new Offset(0.0, 100.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - drag back not far enough to cancel")]
    public void RefreshIndicatorDragBackNotFarEnoughToCancel()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X")), new SizedBox(height: 1000)]))));

        Offset startLocation = tester.GetCenter(Find.Text("X"));
        TestGesture testPointer = tester.CreateGesture();
        testPointer.Down(startLocation);
        testPointer.MoveTo(startLocation + new Offset(0.0, 175));
        tester.Pump();
        testPointer.MoveTo(startLocation + new Offset(0.0, 100));
        tester.Pump();
        testPointer.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - drag back far enough to cancel")]
    public void RefreshIndicatorDragBackFarEnoughToCancel()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X")), new SizedBox(height: 1000)]))));

        Offset startLocation = tester.GetCenter(Find.Text("X"));
        TestGesture testPointer = tester.CreateGesture();
        testPointer.Down(startLocation);
        testPointer.MoveTo(startLocation + new Offset(0.0, 175));
        tester.Pump();
        testPointer.MoveTo(startLocation + new Offset(0.0, 99));
        tester.Pump();
        testPointer.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(RefreshCalled);
    }

    [Fact(DisplayName = "RefreshIndicator - show - fast - twice")]
    public void RefreshIndicatorShowFastTwice()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: [new SizedBox(height: 200.0, child: new Text("X"))]))));

        bool completed1 = false;
        tester.State<RefreshIndicatorState>(Find.ByType<RefreshIndicator>()).Show().Then(() =>
        {
            completed1 = true;
        });
        bool completed2 = false;
        tester.State<RefreshIndicatorState>(Find.ByType<RefreshIndicator>()).Show().Then(() =>
        {
            completed2 = true;
        });
        tester.Pump();
        Assert.False(completed1);
        Assert.False(completed2);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.True(RefreshCalled);
        Assert.True(completed1);
        Assert.True(completed2);
    }

    [Fact(DisplayName = "RefreshIndicator responds to strokeWidth")]
    public void RefreshIndicatorRespondsToStrokeWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: () => Task.CompletedTask,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                {
                    return new SizedBox(height: 200.0, child: new Text(item));
                }).ToList()))));

        // Check for the default value
        Assert.Equal(
            RefreshProgressIndicator.DefaultStrokeWidth,
            tester.Widget<RefreshIndicator>(Find.ByType<RefreshIndicator>()).StrokeWidth);

        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: () => Task.CompletedTask,
            strokeWidth: 4.0,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                {
                    return new SizedBox(height: 200.0, child: new Text(item));
                }).ToList()))));

        Assert.Equal(4.0, tester.Widget<RefreshIndicator>(Find.ByType<RefreshIndicator>()).StrokeWidth);
    }

    [Fact(DisplayName = "RefreshIndicator responds to edgeOffset")]
    public void RefreshIndicatorRespondsToEdgeOffset()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: () => Task.CompletedTask,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                {
                    return new SizedBox(height: 200.0, child: new Text(item));
                }).ToList()))));

        //By default the value of edgeOffset is 0.0
        Assert.Equal(0.0, tester.Widget<RefreshIndicator>(Find.ByType<RefreshIndicator>()).EdgeOffset);

        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: () => Task.CompletedTask,
            edgeOffset: MaterialConstants.ToolbarHeight,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                {
                    return new SizedBox(height: 200.0, child: new Text(item));
                }).ToList()))));

        Assert.Equal(
            MaterialConstants.ToolbarHeight,
            tester.Widget<RefreshIndicator>(Find.ByType<RefreshIndicator>()).EdgeOffset);
    }

    [Fact(DisplayName =
        "Top RefreshIndicator(anywhere mode) should be shown when dragging from non-zero scroll position")]
    public void TopRefreshIndicatorAnywhereModeShouldBeShownWhenDraggingFromNonZeroScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            triggerMode: RefreshIndicatorTriggerMode.Anywhere,
            onRefresh: HoldRefresh,
            child: new ListView(
                controller: scrollController,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [
                    new SizedBox(height: 200.0, child: new Text("X")),
                    new SizedBox(height: 800.0, child: new Text("Y"))
                ]))));

        scrollController.JumpTo(50.0);

        tester.Fling(Find.Text("X"), new Offset(0.0, 300.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        Assert.True(tester.GetCenter(Find.ByType<RefreshProgressIndicator>()).Dy < 300.0);

        scrollController.Dispose();
    }

    [Fact(DisplayName =
        "Reverse RefreshIndicator(anywhere mode) should be shown when dragging from non-zero scroll position")]
    public void ReverseRefreshIndicatorAnywhereModeShouldBeShownWhenDraggingFromNonZeroScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            triggerMode: RefreshIndicatorTriggerMode.Anywhere,
            onRefresh: HoldRefresh,
            child: new ListView(
                reverse: true,
                controller: scrollController,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [
                    new SizedBox(height: 200.0, child: new Text("X")),
                    new SizedBox(height: 800.0, child: new Text("Y"))
                ]))));

        scrollController.JumpTo(50.0);

        tester.Fling(Find.Text("X"), new Offset(0.0, 600.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        Assert.True(tester.GetCenter(Find.ByType<RefreshProgressIndicator>()).Dy < 300.0);

        scrollController.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/71936
    [Fact(DisplayName = "RefreshIndicator(anywhere mode) should not be shown when overscroll occurs due to inertia")]
    public void RefreshIndicatorAnywhereModeShouldNotBeShownWhenOverscrollOccursDueToInertia()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            triggerMode: RefreshIndicatorTriggerMode.Anywhere,
            onRefresh: HoldRefresh,
            child: new ListView(
                controller: scrollController,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [
                    new SizedBox(height: 200.0, child: new Text("X")),
                    new SizedBox(height: 2000.0, child: new Text("Y"))
                ]))));

        scrollController.JumpTo(100.0);

        // Release finger before reach the edge.
        tester.Fling(Find.Text("X"), new Offset(0.0, 99.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        Finds.Nothing(Find.ByType<RefreshProgressIndicator>());

        scrollController.Dispose();
    }

    [Fact(DisplayName =
        "Top RefreshIndicator(onEdge mode) should not be shown when dragging from non-zero scroll position")]
    public void TopRefreshIndicatorOnEdgeModeShouldNotBeShownWhenDraggingFromNonZeroScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: HoldRefresh,
            child: new ListView(
                controller: scrollController,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [
                    new SizedBox(height: 200.0, child: new Text("X")),
                    new SizedBox(height: 800.0, child: new Text("Y"))
                ]))));

        scrollController.JumpTo(50.0);

        tester.Fling(Find.Text("X"), new Offset(0.0, 300.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        Finds.Nothing(Find.ByType<RefreshProgressIndicator>());

        scrollController.Dispose();
    }

    [Fact(DisplayName =
        "Reverse RefreshIndicator(onEdge mode) should be shown when dragging from non-zero scroll position")]
    public void ReverseRefreshIndicatorOnEdgeModeShouldBeShownWhenDraggingFromNonZeroScrollPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: HoldRefresh,
            child: new ListView(
                reverse: true,
                controller: scrollController,
                physics: new AlwaysScrollableScrollPhysics(),
                children: [
                    new SizedBox(height: 200.0, child: new Text("X")),
                    new SizedBox(height: 800.0, child: new Text("Y"))
                ]))));

        scrollController.JumpTo(50.0);

        tester.Fling(Find.Text("X"), new Offset(0.0, -300.0), 1000.0);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        Finds.Nothing(Find.ByType<RefreshProgressIndicator>());

        scrollController.Dispose();
    }

    [Fact(DisplayName = "RefreshIndicator.adaptive")]
    public void RefreshIndicatorAdaptive()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TargetPlatform platform)
        {
            return new MaterialApp(
                theme: new ThemeData(platform: platform),
                home: RefreshIndicator.Adaptive(
                    onRefresh: Refresh,
                    child: new ListView(
                        physics: new AlwaysScrollableScrollPhysics(),
                        children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                        {
                            return new SizedBox(height: 200.0, child: new Text(item));
                        }).ToList())));
        }

        foreach (var platform in ((TargetPlatform[])[TargetPlatform.IOS, TargetPlatform.MacOS]))
        {
            tester.PumpWidget(BuildFrame(platform));
            tester.PumpAndSettle(); // Finish the theme change animation.
            tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
            tester.Pump();

            Finds.OneWidget(Find.ByType<CupertinoActivityIndicator>());
            Finds.Nothing(Find.ByType<RefreshProgressIndicator>());
        }

        foreach (var platform in ((TargetPlatform[])[
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows
        ]))
        {
            tester.PumpWidget(BuildFrame(platform));
            tester.PumpAndSettle(); // Finish the theme change animation.
            tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
            tester.Pump();

            ExpectSemantics(
                tester.GetSemantics(Find.ByType<RefreshProgressIndicator>()),
                MatchesSemantics(label: "Refresh"));
            Finds.Nothing(Find.ByType<CupertinoActivityIndicator>());
        }
    }

    [Fact(DisplayName = "RefreshIndicator disallows indicator - glow")]
    public void RefreshIndicatorDisallowsIndicatorGlow()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        bool glowAccepted = true;
        ScrollNotification? lastNotification = null;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new RefreshIndicator(
                onRefresh: Refresh,
                child: new Builder(builder: context =>
                {
                    return new NotificationListener<ScrollNotification>(
                        onNotification: notification =>
                        {
                            if (notification is OverscrollNotification
                                && lastNotification is not OverscrollNotification)
                            {
                                var confirmationNotification = new OverscrollIndicatorNotification(leading: true);
                                confirmationNotification.Dispatch(context);
                                glowAccepted = confirmationNotification.Accepted;
                            }
                            lastNotification = notification;
                            return false;
                        },
                        child: new ListView(
                            physics: new AlwaysScrollableScrollPhysics(),
                            children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                            {
                                return new SizedBox(height: 200.0, child: new Text(item));
                            }).ToList()));
                }))));

        Finds.Nothing(Find.ByType<StretchingOverscrollIndicator>());
        Finds.OneWidget(Find.ByType<GlowingOverscrollIndicator>());

        tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
        tester.Pump();

        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator hide animation
        Assert.True(RefreshCalled);
        Assert.False(glowAccepted);
    }

    [Fact(DisplayName = "RefreshIndicator disallows indicator - stretch")]
    public void RefreshIndicatorDisallowsIndicatorStretch()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        bool stretchAccepted = true;
        ScrollNotification? lastNotification = null;

        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new Builder(builder: context =>
            {
                return new NotificationListener<ScrollNotification>(
                    onNotification: notification =>
                    {
                        if (notification is OverscrollNotification && lastNotification is not OverscrollNotification)
                        {
                            var confirmationNotification = new OverscrollIndicatorNotification(leading: true);
                            confirmationNotification.Dispatch(context);
                            stretchAccepted = confirmationNotification.Accepted;
                        }
                        lastNotification = notification;
                        return false;
                    },
                    child: new ListView(
                        physics: new AlwaysScrollableScrollPhysics(),
                        children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                        {
                            return new SizedBox(height: 200.0, child: new Text(item));
                        }).ToList()));
            }))));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());

        tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
        tester.Pump();

        tester.Pump(TimeSpan.FromSeconds(1)); // finish the scroll animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator settle animation
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the indicator hide animation
        Assert.True(RefreshCalled);
        Assert.False(stretchAccepted);
    }

    [Fact(DisplayName = "onStatusChange and onRefresh Trigger")]
    public void OnStatusChangeAndOnRefreshTrigger()
    {
        using FrameworkDartTester tester = CreateTester();
        RefreshCalled = false;
        bool modeSnap = false;
        bool modeDrag = false;
        bool modeArmed = false;
        bool modeDone = false;

        tester.PumpWidget(new MaterialApp(home: RefreshIndicator.NoSpinner(
            onStatusChange: mode =>
            {
                if (mode == RefreshIndicatorStatus.Armed)
                {
                    modeArmed = true;
                }
                if (mode == RefreshIndicatorStatus.Drag)
                {
                    modeDrag = true;
                }
                if (mode == RefreshIndicatorStatus.Snap)
                {
                    modeSnap = true;
                }
                if (mode == RefreshIndicatorStatus.Done)
                {
                    modeDone = true;
                }
            },
            onRefresh: Refresh,
            child: new ListView(
                physics: new AlwaysScrollableScrollPhysics(),
                children: ((string[])["A", "B", "C", "D", "E", "F"]).Select<string, Widget>(item =>
                {
                    return new SizedBox(height: 200.0, child: new Text(item));
                }).ToList()))));

        tester.Fling(Find.Text("A"), new Offset(0.0, 300.0), 1000.0);
        tester.Pump();

        // Finish the scroll animation.
        tester.Pump(TimeSpan.FromSeconds(1));

        // Finish the indicator settle animation.
        tester.Pump(TimeSpan.FromSeconds(1));

        // Finish the indicator hide animation.
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.True(RefreshCalled);
        Assert.True(modeSnap);
        Assert.True(modeDrag);
        Assert.True(modeArmed);
        Assert.True(modeDone);
    }

    /// <summary>A no-spinner indicator with a finger dragging it down until its status becomes armed.</summary>
    private static (TestGesture Gesture, Offset Start, double DragDistance) DragUntilArmed(
        FrameworkDartTester tester,
        List<RefreshIndicatorStatus?> statuses,
        params Widget[] children)
    {
        RefreshCalled = false;
        tester.PumpWidget(new MaterialApp(home: RefreshIndicator.NoSpinner(
            onStatusChange: statuses.Add,
            onRefresh: Refresh,
            child: new ListView(physics: new AlwaysScrollableScrollPhysics(), children: children))));

        Offset startLocation = tester.GetCenter(Find.Text("A"));
        TestGesture testPointer = tester.CreateGesture();
        testPointer.Down(startLocation);
        tester.Pump();

        double dragDistance = MoveDownUntilArmed(tester, testPointer, startLocation, 0.0, 300.0, statuses);
        Assert.Equal([RefreshIndicatorStatus.Drag, RefreshIndicatorStatus.Armed], statuses);
        return (testPointer, startLocation, dragDistance);
    }

    private static double MoveDownUntilArmed(
        FrameworkDartTester tester,
        TestGesture gesture,
        Offset startLocation,
        double dragDistance,
        double limit,
        List<RefreshIndicatorStatus?> statuses)
    {
        while (statuses.LastOrDefault() != RefreshIndicatorStatus.Armed && dragDistance < limit)
        {
            dragDistance += 5.0;
            gesture.MoveTo(startLocation + new Offset(0.0, dragDistance));
            tester.Pump();
        }
        return dragDistance;
    }

    // Regression test for https://github.com/flutter/flutter/issues/165950.
    [Theory(DisplayName = "releasing immediately when status becomes armed triggers onRefresh")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ReleasingImmediatelyWhenStatusBecomesArmedTriggersOnRefresh(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<RefreshIndicatorStatus?> statuses = [];
        TestGesture gesture = DragUntilArmed(
            tester,
            statuses,
            new SizedBox(height: 200.0, child: new Text("A"))).Gesture;

        // Release immediately upon reaching armed status.
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.True(RefreshCalled);
        Assert.Equal(
            [
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed,
                RefreshIndicatorStatus.Snap,
                RefreshIndicatorStatus.Done
            ],
            statuses);
    }

    [Theory(DisplayName = "dragging back above armed threshold disarms status to drag and cancels")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DraggingBackAboveArmedThresholdDisarmsStatusToDragAndCancels(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<RefreshIndicatorStatus?> statuses = [];
        (TestGesture gesture, Offset startLocation, double dragDistance) = DragUntilArmed(
            tester,
            statuses,
            new SizedBox(height: 200.0, child: new Text("A")),
            new SizedBox(height: 1000.0));

        // Drag back up above the armed threshold.
        gesture.MoveTo(startLocation + new Offset(0.0, dragDistance - 20.0));
        tester.Pump();
        Assert.Equal(
            [RefreshIndicatorStatus.Drag, RefreshIndicatorStatus.Armed, RefreshIndicatorStatus.Drag],
            statuses);

        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.False(RefreshCalled);
        Assert.Equal(
            [
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed,
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Canceled
            ],
            statuses);
    }

    [Theory(DisplayName = "dragging back down after disarming re-arms status and triggers onRefresh")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DraggingBackDownAfterDisarmingReArmsStatusAndTriggersOnRefresh(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<RefreshIndicatorStatus?> statuses = [];
        (TestGesture gesture, Offset startLocation, double dragDistance) = DragUntilArmed(
            tester,
            statuses,
            new SizedBox(height: 200.0, child: new Text("A")),
            new SizedBox(height: 1000.0));

        // Drag back up above the armed threshold to disarm.
        dragDistance -= 20.0;
        gesture.MoveTo(startLocation + new Offset(0.0, dragDistance));
        tester.Pump();
        Assert.Equal(
            [RefreshIndicatorStatus.Drag, RefreshIndicatorStatus.Armed, RefreshIndicatorStatus.Drag],
            statuses);

        // Drag back down past the armed threshold to re-arm.
        MoveDownUntilArmed(tester, gesture, startLocation, dragDistance, 400.0, statuses);
        Assert.Equal(
            [
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed,
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed
            ],
            statuses);

        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.True(RefreshCalled);
        Assert.Equal(
            [
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed,
                RefreshIndicatorStatus.Drag,
                RefreshIndicatorStatus.Armed,
                RefreshIndicatorStatus.Snap,
                RefreshIndicatorStatus.Done
            ],
            statuses);
    }

    [Fact(DisplayName = "RefreshIndicator manipulates value color opacity correctly")]
    public void RefreshIndicatorManipulatesValueColorOpacityCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Color> colors = [
            MaterialColors.Black,
            MaterialColors.Black54,
            MaterialColors.White,
            MaterialColors.White54,
            MaterialColors.Transparent
        ];
        List<double> positions = [50.0, 100.0, 150.0];

        void TestColor(Color color)
        {
            var positionController = new AnimationController(vsync: new TestVSync());
            AddTearDown(() => positionController.Dispose());
            // Correspond to [_setupColorTween].
            Animation<Color?> valueColorAnimation = positionController.Drive(new ColorTween(
                begin: color.WithAlpha(0),
                end: color.WithAlpha(color.Alpha)).Chain(new CurveTween(curve: new Interval(0.0, 1.0 / 1.5))));
            tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
                onRefresh: Refresh,
                color: color,
                child: new ListView(physics: new AlwaysScrollableScrollPhysics(), children: [new Text("X")]))));

            RefreshProgressIndicator GetIndicator()
            {
                return tester.Widget<RefreshProgressIndicator>(Find.ByType<RefreshProgressIndicator>());
            }

            // Correspond to [_kDragContainerExtentPercentage].
            double maxPosition = tester.View.PhysicalSize.Height / tester.View.DevicePixelRatio * 0.25;
            foreach (double position in positions)
            {
                tester.Fling(Find.Text("X"), new Offset(0.0, position), 1.0);
                tester.Pump();
                positionController.SetValue(position / maxPosition);
                Assert.Equal(valueColorAnimation.Value!.Alpha, GetIndicator().ValueColor!.Value!.Alpha);
                // Wait until the fling finishes before starting the next fling.
                tester.PumpAndSettle();
            }
        }

        foreach (var color in colors)
        {
            TestColor(color);
        }
    }

    [Fact(DisplayName =
        "RefreshIndicator with transparent or translucent color arms and disarms at the drag threshold")]
    public void RefreshIndicatorWithTransparentOrTranslucentColorArmsAndDisarmsAtTheDragThreshold()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (Color color in new[] { MaterialColors.Transparent, Color.FromARGB(1, 0, 0, 0) })
        {
            RefreshCalled = false;
            var controller = new ScrollController();
            AddTearDown(controller.Dispose);

            tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
                color: color,
                onRefresh: Refresh,
                child: new ListView(
                    controller: controller,
                    physics: new AlwaysScrollableScrollPhysics(),
                    children: [
                        new SizedBox(height: 200.0, child: new Text("X")),
                        new SizedBox(height: 1000.0)
                    ]))));

            Offset startLocation = tester.GetCenter(Find.Text("X"));
            void DragThrough(params double[] distances)
            {
                TestGesture testPointer = tester.CreateGesture();
                testPointer.Down(startLocation);
                foreach (double distance in distances)
                {
                    testPointer.MoveTo(startLocation + new Offset(0.0, distance));
                    tester.Pump();
                }
                testPointer.Up();
                tester.PumpAndSettle();
            }

            // A small drag below the armed threshold must not arm or trigger refresh.
            DragThrough(50.0);
            Assert.False(RefreshCalled);

            // Dragging past the armed threshold and back above it must disarm and cancel.
            DragThrough(175.0, 99.0);
            Assert.False(RefreshCalled);

            // Reset scroll offset to the top and verify releasing at the armed threshold triggers refresh.
            controller.JumpTo(0.0);
            tester.Pump();
            DragThrough(175.0, 100.0);
            Assert.True(RefreshCalled);
        }
    }

    [Fact(DisplayName = "RefreshIndicator passes the default elevation through correctly")]
    public void RefreshIndicatorPassesTheDefaultElevationThroughCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var positionController = new AnimationController(vsync: new TestVSync());
        AddTearDown(() => positionController.Dispose());

        tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
            onRefresh: Refresh,
            child: new ListView(physics: new AlwaysScrollableScrollPhysics(), children: [new Text("X")]))));

        double maxPosition = tester.View.PhysicalSize.Height / tester.View.DevicePixelRatio * 0.25;
        double position = 50.0;
        tester.Fling(Find.Text("X"), new Offset(0.0, position), 1.0);
        tester.Pump();
        positionController.SetValue(position / maxPosition);
        Assert.Equal(2.0, tester.Widget<RefreshProgressIndicator>(Find.ByType<RefreshProgressIndicator>()).Elevation);
    }

    [Fact(DisplayName = "RefreshIndicator passes custom elevation values through correctly")]
    public void RefreshIndicatorPassesCustomElevationValuesThroughCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (double elevation in ((double[])[0.0, 2.0]))
        {
            var positionController = new AnimationController(vsync: new TestVSync());
            AddTearDown(() => positionController.Dispose());

            tester.PumpWidget(new MaterialApp(home: new RefreshIndicator(
                elevation: elevation,
                onRefresh: Refresh,
                child: new ListView(physics: new AlwaysScrollableScrollPhysics(), children: [new Text("X")]))));

            double maxPosition = tester.View.PhysicalSize.Height / tester.View.DevicePixelRatio * 0.25;
            double position = 50.0;
            tester.Fling(Find.Text("X"), new Offset(0.0, position), 1.0);
            tester.Pump();
            positionController.SetValue(position / maxPosition);
            Assert.Equal(
                elevation,
                tester.Widget<RefreshProgressIndicator>(Find.ByType<RefreshProgressIndicator>()).Elevation);
            tester.PumpAndSettle();
        }
    }

    private static bool RefreshCalled = false;

    private static Task Refresh()
    {
        RefreshCalled = true;
        return Task.CompletedTask;
    }

    private static Task HoldRefresh()
    {
        RefreshCalled = true;
        return new TaskCompletionSource().Task;
    }
}
