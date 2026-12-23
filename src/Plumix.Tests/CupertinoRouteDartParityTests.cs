// Dart parity source: cupertino_ui/test/route_test.dart and page_test.dart (cupertino_ui 1.1.7).
// Route semantics opt-outs live in CupertinoUiDeltaDartParityTests.

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoRouteDartParityTests : CupertinoDartTestBase
{
    private static readonly double[] ParallaxPush =
        [-55.0, -111.0, -161.0, -200.0, -226.0, -242.0, -251.0, -257.0, -261.0, -263.0];

    private NavigatorState Navigator => Tester.State<NavigatorState>(Find.ByType<Navigator>());

    private static Finder PageOf(string text) =>
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<CupertinoPageScaffold>());

    private static Widget CenteredPage(string text) =>
        new CupertinoPageScaffold(child: new Center(child: new Text(text)));

    private static CupertinoPageRoute<object?> TitledRoute(string title) => new(
        title: title,
        builder: _ => new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(),
            child: new Placeholder()));

    private static Widget NumberedPagesApp(
        IReadOnlyList<NavigatorObserver>? observers = null,
        IReadOnlyList<LocalizationsDelegate>? localizationsDelegates = null) => new CupertinoApp(
        navigatorObservers: observers,
        localizationsDelegates: localizationsDelegates,
        onGenerateRoute: settings => new CupertinoPageRoute<object?>(
            settings: settings,
            builder: _ => new Center(child: new Text(settings.Name == "/" ? "Page 1" : "Page 2"))));

    private void PumpFor(double milliseconds)
    {
        Tester.Pump();
        Tester.Pump(Ms(milliseconds));
    }

    private double LeftOf(string text) => Tester.GetTopLeft(Find.Text(text)).Dx;

    private Color? LastBarrierColor() => Tester.WidgetList<ModalBarrier>(Find.ByType<ModalBarrier>()).Last().Color;

    [Fact(DisplayName = "Middle auto-populates with title")]
    public void MiddleAutoPopulatesWithTitle()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Navigator.Push(TitledRoute("An iPod"));
        PumpFor(500);

        Finds.OneWidget(Find.WidgetWithText<CupertinoNavigationBar>("An iPod"));
        Close(400.0, Tester.GetCenter(Find.Text("An iPod")).Dx);
    }

    [Fact(DisplayName = "Large title auto-populates with title")]
    public void LargeTitleAutoPopulatesWithTitle()
    {
        Tester.View.PhysicalSize = new Size(2400.0, 3000.0);
        Tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Navigator.Push(new CupertinoPageRoute<object?>(
            title: "An iPod",
            builder: _ => new CupertinoPageScaffold(
                child: new CustomScrollView(slivers: [new CupertinoSliverNavigationBar()]))));
        PumpFor(500);

        Finds.NWidgets(Find.WidgetWithText<CupertinoSliverNavigationBar>("An iPod"), 2);
        List<Element> titles = Tester.ElementList(Find.Text("An iPod"))
            .OrderBy(element => ((RenderParagraph)element.FindRenderObject()!).Text.Style!.FontSize!.Value)
            .ToList();
        Assert.Equal(
            [0.0, 1.0],
            titles.Select(element => element.FindAncestorRenderObjectOfType<RenderAnimatedOpacity>()!.Opacity.Value));

        // Check that the large title is at the right spot, and the small one is still centered.
        Close(new Offset(16.0, 54.0), Tester.GetTopLeft(titles[1]));
        Close(400.0, Tester.GetCenter(titles[0]).Dx);
        Tester.View.ResetPhysicalSize();
    }

    [Fact(DisplayName = "Leading auto-populates with back button with previous title")]
    public void LeadingAutoPopulatesWithBackButtonWithPreviousTitle()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Navigator.Push(TitledRoute("An iPod"));
        PumpFor(600);
        Navigator.Push(TitledRoute("A Phone"));
        PumpFor(600);

        Finds.OneWidget(Find.WidgetWithText<CupertinoNavigationBar>("A Phone"));
        Close(400.0, Tester.GetCenter(Find.Text("A Phone")).Dx);
        // Also shows the previous page's title next to the back button.
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("An iPod"));
        Close(8.0 + 4.0 + 34.0 + 6.0, LeftOf("An iPod"), 0.5);
    }

    [Fact(DisplayName = "Previous title is correct on first transition frame")]
    public void PreviousTitleIsCorrectOnFirstTransitionFrame()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        Navigator.Push(TitledRoute("An iPod"));
        PumpFor(500);
        Navigator.Push(TitledRoute("A Phone"));
        // Trigger the route push, then draw the first frame.
        Tester.Pump();
        Tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("An iPod"));
    }

    [Fact(DisplayName = "Previous title stays up to date with changing routes")]
    public void PreviousTitleStaysUpToDateWithChangingRoutes()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Placeholder()));
        CupertinoPageRoute<object?> route2 = TitledRoute("An iPod");
        Navigator.Push(route2);
        PumpFor(500);
        Navigator.Push(TitledRoute("A Phone"));
        PumpFor(500);
        Navigator.Replace(oldRoute: route2, newRoute: TitledRoute("An Internet communicator"));
        PumpFor(500);

        Finds.OneWidget(Find.WidgetWithText<CupertinoNavigationBar>("A Phone"));
        Close(400.0, Tester.GetCenter(Find.Text("A Phone")).Dx);
        // After swapping the route behind the top one, the previous label changes from An iPod to Back (since
        // An Internet communicator is too long to fit in the back button).
        Finds.OneWidget(Find.WidgetWithText<CupertinoButton>("Back"));
        Close(8.0 + 4.0 + 34.0 + 6.0, LeftOf("Back"), 0.5);
    }

    [Fact(DisplayName = "Back swipe dismiss interrupted by route push")]
    public void BackSwipeDismissInterruptedByRoutePush()
    {
        // Regression test for https://github.com/flutter/flutter/issues/28728
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(
            child: new Builder(builder: context => new CupertinoButton(
                onPressed: () => Widgets.Navigator.Push(context, new CupertinoPageRoute<object?>(
                    builder: _ => CenteredPage("route"))),
                child: new Text("push")))))));

        // Check the basic iOS back-swipe dismiss transition. Dragging the pushed route halfway across the screen
        // will trigger the iOS dismiss animation.
        TapTextAndSettle("push");
        Finds.OneWidget(Find.Text("route"));
        Finds.Nothing(Find.Text("push"));
        TestGesture gesture = StartGesture(new Offset(5, 300));
        gesture.MoveBy(new Offset(400, 0));
        gesture.Up();
        Tester.Pump();
        // The 'route' route has been dragged to the right, halfway across the screen.
        Close(new Offset(400, 0), Tester.GetTopLeft(PageOf("route")));
        // The 'push' route is sliding in from the left.
        Assert.True(Tester.GetTopLeft(PageOf("push")).Dx < 0);
        Tester.PumpAndSettle();
        Close(default(Offset), Tester.GetTopLeft(PageOf("push")));
        Finds.Nothing(Find.Text("route"));

        // Run the dismiss animation 60%, which exposes the route "push" button, and then press the button.
        TapTextAndSettle("push");
        gesture = StartGesture(new Offset(5, 300));
        gesture.MoveBy(new Offset(400, 0)); // Drag halfway.
        gesture.Up();
        // Trigger the snapping animation.
        Tester.Pump();
        Close(new Offset(400, 0), Tester.GetTopLeft(PageOf("route")));
        // Let the dismissing snapping animation go 60%.
        Tester.Pump(Ms(210));
        Close(789, Tester.GetTopLeft(PageOf("route")).Dx, 1);

        Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => CenteredPage("route")));
        Tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("route"));
        Finds.Nothing(Find.Text("push"));
        Assert.False(Navigator.UserGestureInProgress);
    }

    [Theory(DisplayName = "Back swipe less/more than halfway is interrupted by route pop/push")]
    [InlineData(100.0, false)]
    [InlineData(500.0, false)]
    [InlineData(100.0, true)]
    [InlineData(500.0, true)]
    public void BackSwipeIsInterruptedByRoutePopOrPush(double distance, bool push)
    {
        // Regression test for https://github.com/flutter/flutter/issues/141268
        Tester.PumpWidget(new CupertinoApp(home: CenteredPage("Page 1")));
        Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => CenteredPage("Page 2")));
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        // Start a back gesture and move it to the distance.
        TestGesture gesture = StartGesture(new Offset(5.0, 300.0));
        gesture.MoveBy(new Offset(distance, 0.0));
        Tester.Pump();
        Close(new Offset(distance, 0.0), Tester.GetTopLeft(PageOf("Page 2")));
        Assert.True(Tester.GetTopLeft(PageOf("Page 1")).Dx < 0);

        if (push)
        {
            Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => CenteredPage("Page 3")));
            Tester.PumpAndSettle();
            Finds.Nothing(Find.Text("Page 1"));
            Finds.Nothing(Find.Text("Page 2"));
            Close(default(Offset), Tester.GetTopLeft(PageOf("Page 3")));
        }
        else
        {
            Navigator.Pop();
            Tester.PumpAndSettle();
            Close(default(Offset), Tester.GetTopLeft(PageOf("Page 1")));
            Finds.Nothing(Find.Text("Page 2"));
        }
    }

    [Fact(DisplayName = "Fullscreen route animates correct transform values over time")]
    public void FullscreenRouteAnimatesCorrectTransformValuesOverTime()
    {
        PumpPlaceholderBelowRoute();
        void ExpectTop(double milliseconds, double expected)
        {
            Tester.Pump(Ms(milliseconds));
            Close(expected, Tester.GetTopLeft(Find.ByType<Placeholder>()).Dy, 0.1);
        }

        TapText("Button");
        Tester.Pump();
        foreach (double top in (double[])[475.6, 350.0, 237.4, 149.2, 89.5, 54.4, 33.2, 20.4, 12.6, 7.4])
        {
            ExpectTop(40, top);
        }

        ExpectTop(50, 3);
        ExpectTop(50, 0);

        // Give time to the animation to finish and update its status to AnimationState.completed, so the reverse
        // curve can be used in the next step.
        Tester.PumpAndSettle(Ms(1));

        TapText("Close");
        Tester.Pump();
        ExpectTop(50, 156.3);
        ExpectTop(50, 308.1);
        double[] tops = [411.03, 484.35, 530.67, 557.61, 573.88, 583.86, 590.26, 594.58, 597.66, 600.0];
        foreach (double top in tops)
        {
            ExpectTop(40, top);
        }

        void PumpPlaceholderBelowRoute() => Tester.PumpWidget(new CupertinoApp(home: new Builder(builder: context =>
            new CupertinoButton(
                child: new Text("Button"),
                onPressed: () => Widgets.Navigator.Push(context, new CupertinoPageRoute<object?>(
                    fullscreenDialog: true,
                    builder: routeContext => new Column(children:
                    [
                        new Placeholder(),
                        new CupertinoButton(
                            child: new Text("Close"),
                            onPressed: () => Widgets.Navigator.Pop(routeContext)),
                    ])))))));
    }

    private void PumpStackedRoutes(bool fromFullscreenDialog, bool toFullscreenDialog = false)
    {
        Tester.PumpWidget(new CupertinoApp(onGenerateRoute: settings => new CupertinoPageRoute<object?>(
            fullscreenDialog: fromFullscreenDialog,
            settings: settings,
            builder: context => new Column(children:
            [
                new Placeholder(),
                new CupertinoButton(
                    child: new Text("Button"),
                    onPressed: () => Widgets.Navigator.Push(context, new CupertinoPageRoute<object?>(
                        fullscreenDialog: toFullscreenDialog,
                        builder: routeContext => new CupertinoButton(
                            child: new Text("Close"),
                            onPressed: () => Widgets.Navigator.Pop(routeContext))))),
            ]))));
        TapText("Button");
        ExpectPlaceholderLeft(0.0, 0.1);
        Tester.Pump();
    }

    private void ExpectPlaceholderLeft(double expected, double epsilon) =>
        Close(expected, Tester.GetTopLeft(Find.ByType<Placeholder>()).Dx, epsilon);

    private void ExpectPlaceholderLeftAfter(double milliseconds, double expected, double epsilon = 1.0)
    {
        Tester.Pump(Ms(milliseconds));
        ExpectPlaceholderLeft(expected, epsilon);
    }

    [Theory(DisplayName = "CupertinoPageRoute has parallax when non fullscreenDialog route is pushed on top")]
    [InlineData(false)]
    [InlineData(true)]
    public void HasParallaxWhenNonFullscreenDialogRouteIsPushedOnTop(bool fromFullscreenDialog)
    {
        PumpStackedRoutes(fromFullscreenDialog);
        foreach (double left in ParallaxPush)
        {
            ExpectPlaceholderLeftAfter(40, left);
        }

        ExpectPlaceholderLeftAfter(50, -265.0);
        ExpectPlaceholderLeftAfter(50, -266.0);
        Tester.PumpAndSettle(Ms(1));

        // Exit animation.
        TapText("Close");
        Tester.Pump();
        ExpectPlaceholderLeftAfter(50, -197.0);
        ExpectPlaceholderLeftAfter(50, -129.0);
        ExpectPlaceholderLeftAfter(40, -83.0);
        ExpectPlaceholderLeftAfter(360, 0.0);
    }

    [Theory(DisplayName = "Interrupted push: CupertinoPageRoute has parallax when non fullscreenDialog route is "
        + "pushed on top and gets popped before the end of the animation")]
    [InlineData(false)]
    [InlineData(true)]
    public void InterruptedPushHasParallax(bool fromFullscreenDialog)
    {
        PumpStackedRoutes(fromFullscreenDialog);
        foreach (double left in ParallaxPush)
        {
            ExpectPlaceholderLeftAfter(40, left);
        }

        // Exit animation.
        TapText("Close");
        Tester.Pump();
        foreach (double left in ParallaxPush.Reverse().Skip(1).Append(0.0))
        {
            ExpectPlaceholderLeftAfter(40, left);
        }
    }

    [Theory(DisplayName = "CupertinoPageRoute has no parallax when fullscreenDialog route is pushed on top")]
    [InlineData(false)]
    [InlineData(true)]
    public void HasNoParallaxWhenFullscreenDialogRouteIsPushedOnTop(bool fromFullscreenDialog)
    {
        PumpStackedRoutes(fromFullscreenDialog, toFullscreenDialog: true);
        for (int frame = 0; frame < 10; frame++)
        {
            ExpectPlaceholderLeftAfter(40, 0.0, 0.0);
        }

        TapText("Close");
        Tester.Pump();
        ExpectPlaceholderLeftAfter(40, 0.0, 0.0);
        ExpectPlaceholderLeftAfter(360, 0.0, 0.0);
    }

    private void PumpTwoTextRoutes(IReadOnlyList<NavigatorObserver>? observers = null)
    {
        Tester.PumpWidget(new CupertinoApp(navigatorObservers: observers, home: new Text("1")));
        Navigator.Push(new CupertinoPageRoute<object?>(
            builder: _ => new CupertinoPageScaffold(child: new Text("2"))));
    }

    private void ExpectLefts(double first, double second, double epsilon = 1.0)
    {
        Close(first, LeftOf("1"), epsilon);
        Close(second, LeftOf("2"), epsilon);
    }

    [Fact(DisplayName = "Animated push/pop is not linear")]
    public void AnimatedPushPopIsNotLinear()
    {
        PumpTwoTextRoutes();
        // The whole transition is 500ms based on CupertinoPageRoute.transitionDuration. Break it up into small chunks.
        PumpFor(50);
        ExpectLefts(-69, 609);
        Tester.Pump(Ms(50));
        ExpectLefts(-136, 362);
        Tester.Pump(Ms(50));
        ExpectLefts(-191, 192);

        // Finish the rest of the animation.
        Tester.Pump(Ms(350));
        Tester.PumpAndSettle(Ms(1));

        Navigator.Pop();
        PumpFor(50);
        ExpectLefts(-197, 190);
        Tester.Pump(Ms(50));
        ExpectLefts(-129, 437);
        Tester.Pump(Ms(50));
        ExpectLefts(-74, 607);
    }

    [Fact(DisplayName = "Dragged pop gesture is linear")]
    public void DraggedPopGestureIsLinear()
    {
        PumpTwoTextRoutes();
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("1"));
        Close(0, LeftOf("2"));

        TestGesture swipeGesture = StartGesture(new Offset(5, 100));
        swipeGesture.MoveBy(new Offset(100, 0));
        Tester.Pump();
        ExpectLefts(-233, 100);
        Assert.True(Navigator.UserGestureInProgress);
        swipeGesture.MoveBy(new Offset(100, 0));
        Tester.Pump();
        ExpectLefts(-200, 200, 1e-6);
        // Moving by the same distance each time produces linear movements on both routes.
        swipeGesture.MoveBy(new Offset(100, 0));
        Tester.Pump();
        ExpectLefts(-166, 300);
    }

    // Regression test for https://github.com/flutter/flutter/issues/137033.
    [Fact(DisplayName = "Update pages during a drag gesture will not stuck")]
    public void UpdatePagesDuringADragGestureWillNotStuck()
    {
        Tester.PumpWidget(new PageUpdateApp());

        // Tap this button will update the pages in two seconds.
        TapText("Update Pages");
        Tester.Pump();

        // Start swiping.
        TestGesture swipeGesture = StartGesture(new Offset(5, 100));
        swipeGesture.MoveBy(new Offset(100, 0));
        Tester.Pump();
        Assert.True(Tester.StateList<NavigatorState>(Find.ByType<Navigator>())[^1].UserGestureInProgress);

        Tester.Pump(Seconds(3));
        // Verify pages are updated.
        Finds.OneWidget(Find.Text("New page"));
        // Verify the swipe gesture is no longer in progress.
        Assert.False(Tester.StateList<NavigatorState>(Find.ByType<Navigator>())[^1].UserGestureInProgress);
    }

    [Fact(DisplayName = "Pop gesture snapping is not linear")]
    public void PopGestureSnappingIsNotLinear()
    {
        PumpTwoTextRoutes();
        Tester.PumpAndSettle();
        TestGesture swipeGesture = StartGesture(new Offset(5, 100));
        swipeGesture.MoveBy(new Offset(500, 0));
        swipeGesture.Up();
        Tester.Pump();
        ExpectLefts(-100, 500, 1e-6);
        Assert.True(Navigator.UserGestureInProgress);
        Tester.Pump(Ms(50));
        ExpectLefts(-61, 614);
        // Rate of change is slowing down.
        Tester.Pump(Ms(50));
        ExpectLefts(-26, 721);
        Tester.PumpAndSettle();
        Assert.False(Navigator.UserGestureInProgress);
    }

    [Fact(DisplayName = "Snapped drags forwards and backwards should signal didStart/StopUserGesture")]
    public void SnappedDragsShouldSignalDidStartStopUserGesture()
    {
        var observer = new RecordingObserver();
        PumpTwoTextRoutes([observer]);
        Tester.PumpAndSettle();
        Assert.Equal("didPush", observer.TakeLast());

        Tester.DragFrom(new Offset(5, 100), new Offset(100, 0));
        Assert.Equal("didStartUserGesture", observer.TakeLast());
        Tester.Pump();
        Close(100, LeftOf("2"));
        Assert.True(Navigator.UserGestureInProgress);

        // Didn't drag far enough to snap into dismissing this route. Each 100px distance takes 100ms to snap back.
        Tester.Pump(Ms(351));
        // Back to the page covering the whole screen.
        Close(0, LeftOf("2"));
        Assert.False(Navigator.UserGestureInProgress);
        Assert.Equal("didStopUserGesture", observer.TakeLast());
        Assert.NotEqual("didPop", observer.TakeLast());

        Tester.DragFrom(new Offset(5, 100), new Offset(500, 0));
        Tester.Pump();
        Close(500, LeftOf("2"));
        Assert.True(Navigator.UserGestureInProgress);
        Assert.Equal("didPop", observer.TakeLast());

        // Did go far enough to snap out of this route.
        Tester.Pump(Ms(351));
        Finds.Nothing(Find.Text("2"));
        Close(0, LeftOf("1"));
        Assert.False(Navigator.UserGestureInProgress);
    }

    /// <summary>Regression test for https://github.com/flutter/flutter/issues/26137.</summary>
    [Fact(DisplayName = "test edge swipe then drop back at ending point works")]
    public void EdgeSwipeThenDropBackAtEndingPointWorks()
    {
        var observer = new RecordingObserver();
        Tester.PumpWidget(NumberedPagesApp([observer]));
        Navigator.PushNamed("/next");
        PumpFor(1000);
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        TestGesture gesture = StartGesture(new Offset(5, 200));
        // The width of the page.
        gesture.MoveBy(new Offset(800, 0));
        Assert.Equal("didStartUserGesture", observer.TakeLast());
        gesture.Up();
        Tester.Pump();

        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        Assert.Equal("didStopUserGesture", observer.TakeLast());
        Assert.Equal("didPop", observer.TakeLast());
    }

    [Fact(DisplayName = "test edge swipe then drop back at starting point works")]
    public void EdgeSwipeThenDropBackAtStartingPointWorks()
    {
        var observer = new RecordingObserver();
        Tester.PumpWidget(NumberedPagesApp([observer]));
        Navigator.PushNamed("/next");
        PumpFor(1000);

        TestGesture gesture = StartGesture(new Offset(5, 200));
        // Move right a bit.
        gesture.MoveBy(new Offset(300, 0));
        Assert.Equal("didStartUserGesture", observer.TakeLast());
        Assert.True(Navigator.UserGestureInProgress);
        Tester.Pump();
        // Move back to where we started.
        gesture.MoveBy(new Offset(-300, 0));
        gesture.Up();
        Tester.Pump();

        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal("didStopUserGesture", observer.TakeLast());
        Assert.NotEqual("didPop", observer.TakeLast());
        Assert.False(Navigator.UserGestureInProgress);
    }

    [Theory(DisplayName = "when route is (not) fullscreenDialog, it has a (no) barrierColor")]
    [InlineData(false)]
    [InlineData(true)]
    public void PageRouteBarrierColor(bool fullscreenDialog)
    {
        Tester.PumpWidget(new CupertinoApp(home: SizedBox.Expand()));
        Navigator.Push(new CupertinoPageRoute<object?>(
            fullscreenDialog: fullscreenDialog,
            builder: _ => new SizedBox()));
        Tester.PumpAndSettle();
        Assert.Equal(fullscreenDialog ? null : new Color(0x18000000), LastBarrierColor());
    }

    [Fact(DisplayName = "when route is not fullscreenDialog, it has a _CupertinoEdgeShadowDecoration")]
    public void PageRouteHasAnEdgeShadow()
    {
        Tester.PumpWidget(new CupertinoApp(home: SizedBox.Expand()));
        Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => new SizedBox()));
        Tester.Pump();
        Tester.Pump(Ms(1));
        // Upstream records from the first CustomPaint, the debug banner's: absent in release.
        RenderObject box = Tester.Element(Find.ByType<CupertinoApp>()).FindRenderObject()!;
        void ExpectShadow(double dx, params int[] alphas)
        {
            IReadOnlyList<CanvasCall> calls = PaintRecording.Record(box);
            for (int index = 0; index < alphas.Length; index++)
            {
                double left = dx - (index * 10);
                CanvasCall? rect = calls.Where(call => call.Method == "drawRect"
                        && call.Rect is { Top: 0, Width: 1.0, Height: 600 } bounds
                        && Math.Abs(bounds.Left - left) < 1)
                    .Select(call => (CanvasCall?)call)
                    .FirstOrDefault();
                if (rect is { } found)
                {
                    Assert.True(
                        found.Color!.Value == (uint)alphas[index] << 24,
                        $"The rect at {left} is {found.Color}, not alpha {alphas[index]}.");
                }
            }
        }

        // Animation starts with effects off.
        ExpectShadow(795, 0, 0, 0, 0, 0);
        // Part way through the transition the effect is approaching the final values.
        Tester.Pump(Ms(100));
        ExpectShadow(296, 3, 2, 1, 0, 0);
        // At the end of the transition, the effect fully appears.
        Tester.PumpAndSettle();
        ExpectShadow(-1, 4, 3, 2, 1, 0);

        // When reversing, the effect disappears.
        Navigator.Pop();
        PumpFor(100);
        ExpectShadow(498, 4, 3, 2, 1, 0);
        Tester.Pump(Ms(150));
        ExpectShadow(794, 1, 0, 0, 0, 0);
    }

    [Fact(DisplayName = "when route is fullscreenDialog, it has no visible _CupertinoEdgeShadowDecoration")]
    public void FullscreenRouteHasNoVisibleEdgeShadow()
    {
        Tester.PumpWidget(new CupertinoApp(home: SizedBox.Expand()));
        Navigator.Push(new CupertinoPageRoute<object?>(fullscreenDialog: true, builder: _ => new SizedBox()));
        Tester.Pump();
        // Upstream records from the first CustomPaint, the debug banner's: absent in release.
        RenderObject box = Tester.Element(Find.ByType<CupertinoApp>()).FindRenderObject()!;
        void ExpectNoShadows() => Assert.DoesNotContain(
            PaintRecording.Record(box),
            call => call.Method == "drawRect" && call.Rect is { Width: 1.0, Left: >= 0, Right: <= 600.0 });

        Tester.PumpAndSettle();
        ExpectNoShadows();
        Navigator.Pop();
        Tester.PumpAndSettle();
        ExpectNoShadows();
    }

    private static Widget TapLauncher(Action<BuildContext> onTap) => new Builder(builder: context =>
        new GestureDetector(onTap: () => onTap(context), child: new Text("tap")));

    private static Widget PopupApp(
        CupertinoThemeData? theme = null,
        Color? barrierColor = null,
        bool barrierDismissible = true,
        Widget? popup = null) => new CupertinoApp(
        theme: theme,
        home: new CupertinoPageScaffold(child: TapLauncher(context =>
            CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                context,
                _ => popup ?? new SizedBox(),
                barrierColor: barrierColor,
                barrierDismissible: barrierDismissible))));

    [Fact(DisplayName = "ModalPopup overlay dark mode")]
    public void ModalPopupOverlayDarkMode()
    {
        Tester.PumpWidget(PopupApp(new CupertinoThemeData(brightness: Brightness.Light)));
        TapTextAndSettle("tap");
        Assert.Equal(0x33000000u, LastBarrierColor()!.Value);

        Tester.PumpWidget(PopupApp(new CupertinoThemeData(brightness: Brightness.Dark)));
        // TODO(LongCatIsLooong): The background overlay SHOULD switch to dark color.
        Assert.Equal(0x33000000u, LastBarrierColor()!.Value);

        Tester.PumpWidget(new SizedBox());
        Tester.PumpWidget(PopupApp(new CupertinoThemeData(brightness: Brightness.Dark)));
        TapTextAndSettle("tap");
        Assert.Equal(0x7A000000u, LastBarrierColor()!.Value);
    }

    [Fact(DisplayName = "During back swipe the route ignores input")]
    public void DuringBackSwipeTheRouteIgnoresInput()
    {
        // Regression test for https://github.com/flutter/flutter/issues/39989
        var homeScaffoldKey = new LabeledGlobalKey<State>(null);
        var pageScaffoldKey = new LabeledGlobalKey<State>(null);
        int homeTapCount = 0;
        int pageTapCount = 0;
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            key: homeScaffoldKey,
            child: new GestureDetector(onTap: () => homeTapCount += 1))));
        Tester.Tap(Find.ByKey(homeScaffoldKey));
        Assert.Equal((1, 0), (homeTapCount, pageTapCount));

        Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => new CupertinoPageScaffold(
            key: pageScaffoldKey,
            child: new Padding(
                EdgeInsets.All(16),
                child: new GestureDetector(onTap: () => pageTapCount += 1)))));
        Tester.PumpAndSettle();
        Tester.Tap(Find.ByKey(pageScaffoldKey));
        Assert.Equal((1, 1), (homeTapCount, pageTapCount));

        // Start the basic iOS back-swipe dismiss transition. Drag the pushed "page" route halfway across the
        // screen. The underlying "home" will start sliding in from the left.
        TestGesture gesture = StartGesture(new Offset(5, 300));
        gesture.MoveBy(new Offset(400, 0));
        Tester.Pump();
        Close(new Offset(400, 0), Tester.GetTopLeft(Find.ByKey(pageScaffoldKey)));
        Assert.True(Tester.GetTopLeft(Find.ByKey(homeScaffoldKey)).Dx < 0);

        // Tapping on the "page" route doesn't trigger the GestureDetector because it's being dragged.
        Tester.Tap(Find.ByKey(pageScaffoldKey));
        Assert.Equal((1, 1), (homeTapCount, pageTapCount));
    }

    private static Widget NestedNavigatorApp(
        NavigatorObserver rootObserver,
        NavigatorObserver nestedObserver,
        Action<BuildContext> onTap) => new CupertinoApp(
        navigatorObservers: [rootObserver],
        home: new Navigator(
            observers: [nestedObserver],
            onGenerateRoute: _ => new PageRouteBuilder(pageBuilder: (context, _, _) =>
                new GestureDetector(onTap: () => onTap(context), child: new Text("tap")))));

    [Theory(DisplayName = "showCupertinoModalPopup/showCupertinoDialog uses root navigator by default and nested "
        + "navigator if useRootNavigator is false")]
    [InlineData(false, null)]
    [InlineData(false, false)]
    [InlineData(true, null)]
    [InlineData(true, false)]
    public void ShowUsesRootOrNestedNavigator(bool dialog, bool? useRootNavigator)
    {
        var rootObserver = new RecordingObserver();
        var nestedObserver = new RecordingObserver();
        Tester.PumpWidget(NestedNavigatorApp(
            rootObserver,
            nestedObserver,
            context => _ = (dialog, useRootNavigator) switch
            {
                (false, null) => CupertinoDialogs.ShowCupertinoModalPopup<object?>(context, _ => new SizedBox()),
                (false, { } root) => CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                    context, _ => new SizedBox(), useRootNavigator: root),
                (true, null) => CupertinoDialogs.ShowCupertinoDialog<object?>(context, _ => new SizedBox()),
                (true, { } root) => CupertinoDialogs.ShowCupertinoDialog<object?>(
                    context, _ => new SizedBox(), useRootNavigator: root),
            }));
        // Open the popup or the dialog.
        TapText("tap");

        Type routeType = dialog ? typeof(CupertinoDialogRoute<object?>) : typeof(CupertinoModalPopupRoute<object?>);
        bool nested = useRootNavigator is false;
        Assert.Equal(nested ? 0 : 1, rootObserver.Pushed.Count(route => route.GetType() == routeType));
        Assert.Equal(nested ? 1 : 0, nestedObserver.Pushed.Count(route => route.GetType() == routeType));
    }

    [Fact(DisplayName = "back swipe to screen edges does not dismiss the hero animation")]
    public void BackSwipeToScreenEdgesDoesNotDismissTheHeroAnimation()
    {
        var container = new UniqueKey();
        Widget HeroBox() => new Hero(
            tag: "tag",
            transitionOnUserGestures: true,
            child: new SizedBox(key: container, height: 150.0, width: 150.0));
        Tester.PumpWidget(new CupertinoApp(routes: new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => new CupertinoPageScaffold(child: new Center(child: HeroBox())),
            ["/page2"] = _ => new CupertinoPageScaffold(child: new Center(child: new Padding(
                EdgeInsets.FromLTRB(100.0, 0.0, 0.0, 0.0),
                child: HeroBox()))),
        }));
        double HeroLeft() => Tester.GetTopLeft(Find.ByKey(container)).Dx;
        double initialPosition = HeroLeft();
        Navigator.PushNamed("/page2");
        Tester.PumpAndSettle();
        double finalPosition = HeroLeft();

        TestGesture gesture = StartGesture(new Offset(5, 300));
        gesture.MoveBy(new Offset(200, 0));
        Tester.Pump();
        double firstPosition = HeroLeft();
        // Checks the hero is in-transit.
        Assert.InRange(firstPosition, initialPosition + 1e-6, finalPosition - 1e-6);

        // Goes back to final position.
        gesture.MoveBy(new Offset(-200, 0));
        Tester.Pump();
        // There will be a small difference.
        Assert.True(finalPosition - HeroLeft() < 0.001);

        // Drags it again, and the hero is still in-transit.
        gesture.MoveBy(new Offset(400, 0));
        Tester.Pump();
        double thirdPosition = HeroLeft();
        Assert.InRange(thirdPosition, initialPosition + 1e-6, finalPosition - 1e-6);
        Assert.True(firstPosition > thirdPosition);
    }

    [Theory(DisplayName = "showCupertinoModalPopup does not allow for semantics dismiss by default / when set")]
    [InlineData(false)]
    [InlineData(true)]
    public void ShowCupertinoModalPopupSemanticsDismiss(bool semanticsDismissible)
    {
        SetPlatform(TargetPlatform.IOS);
        using var semantics = new SemanticsTester(Tester);
        Tester.PumpWidget(new CupertinoApp(home: new Navigator(onGenerateRoute: _ => new PageRouteBuilder(
            pageBuilder: (_, _, _) => TapLauncher(context => CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                context,
                _ => new SizedBox(),
                semanticsDismissible: semanticsDismissible))))));

        // Push the route.
        TapTextAndSettle("tap");

        List<SemanticsNode> dismiss = [];
        void Collect(SemanticsNode node)
        {
            if (node.Label == "Dismiss")
            {
                dismiss.Add(node);
            }

            node.VisitChildren(child =>
            {
                Collect(child);
                return true;
            });
        }

        Collect(Tester.SemanticsRootNode!);
        if (!semanticsDismissible)
        {
            Assert.Empty(dismiss);
            return;
        }

        SemanticsMatchers.ExpectSemantics(
            Assert.Single(dismiss),
            SemanticsMatchers.ContainsSemantics(label: "Dismiss", hasTapAction: true, hasDismissAction: true));
    }

    [Fact(DisplayName = "showCupertinoModalPopup passes RouteSettings to PopupRoute")]
    public void ShowCupertinoModalPopupPassesRouteSettings()
    {
        var observer = new RecordingObserver();
        Tester.PumpWidget(NestedNavigatorApp(observer, new RecordingObserver(), context =>
            CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                context,
                _ => new SizedBox(),
                routeSettings: new RouteSettings(Name: "/modal"))));
        TapText("tap");
        Assert.Equal("/modal", observer.Pushed[^1].Settings.Name);
    }

    [Fact(DisplayName = "showCupertinoModalPopup transparent, null and custom barrier colors")]
    public void ShowCupertinoModalPopupBarrierColors()
    {
        // Transparent is transparent.
        Tester.PumpWidget(PopupApp(barrierColor: CupertinoColors.Transparent));
        TapTextAndSettle("tap");
        Assert.Null(LastBarrierColor());

        // Null must be the default gray barrier color.
        Tester.PumpWidget(new SizedBox());
        Tester.PumpWidget(PopupApp());
        TapTextAndSettle("tap");
        ColorMatchers.AssertSameColorAs(new Color(0x33000000), LastBarrierColor()!);

        // Custom.
        Tester.PumpWidget(new SizedBox());
        Tester.PumpWidget(PopupApp(barrierColor: new Color(0x11223344)));
        TapTextAndSettle("tap");
        Assert.Equal(new Color(0x11223344), LastBarrierColor());
    }

    [Theory(DisplayName = "showCupertinoModalPopup barrier (not) dismissible")]
    [InlineData(true)]
    [InlineData(false)]
    public void ShowCupertinoModalPopupBarrierDismissible(bool barrierDismissible)
    {
        Tester.PumpWidget(PopupApp(barrierDismissible: barrierDismissible, popup: new Text("Visible")));
        TapTextAndSettle("tap");
        Finds.OneWidget(Find.Text("Visible"));
        Tester.TapAt(Tester.GetTopLeft(PageOf("tap")));
        Tester.PumpAndSettle();
        Finds.NWidgets(Find.Text("Visible"), barrierDismissible ? 0 : 1);
    }

    private Widget PagesNavigator(IReadOnlyList<Page> pages, TransitionDelegate transitionDelegate) => new MediaQuery(
        data: MediaQueryData.FromView(Tester.View),
        child: new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultCupertinoLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(
                    pages: pages,
                    onPopPage: (_, _) => throw new InvalidOperationException("onPopPage should never be called"),
                    transitionDelegate: transitionDelegate))));

    [Fact(DisplayName = "CupertinoPage works")]
    public void CupertinoPageWorks()
    {
        var pageKey = new UniqueKey();
        var detector = new TransitionDetector();
        void PumpPage(string title, string content) => Tester.PumpWidget(PagesNavigator(
            [
                new CupertinoPage<object?>(
                    key: pageKey,
                    title: title,
                    child: new CupertinoPageScaffold(
                        navigationBar: new CupertinoNavigationBar(key: new UniqueKey()),
                        child: new Text(content))),
            ],
            detector));
        PumpPage("title one", "first");
        Assert.False(detector.HasTransition);
        Finds.OneWidget(Find.WidgetWithText<CupertinoNavigationBar>("title one"));
        Finds.OneWidget(Find.Text("first"));

        PumpPage("title two", "second");
        // There should be no transition because the page has the same key.
        Assert.False(detector.HasTransition);
        // The content does update.
        Finds.Nothing(Find.Text("first"));
        Finds.Nothing(Find.WidgetWithText<CupertinoNavigationBar>("title one"));
        Finds.OneWidget(Find.Text("second"));
        Finds.OneWidget(Find.WidgetWithText<CupertinoNavigationBar>("title two"));
    }

    [Fact(DisplayName = "CupertinoPage can toggle MaintainState")]
    public void CupertinoPageCanToggleMaintainState()
    {
        var pageKeyOne = new UniqueKey();
        var pageKeyTwo = new UniqueKey();
        var detector = new TransitionDetector();
        void PumpPages(bool maintainState) => Tester.PumpWidget(PagesNavigator(
            [
                new CupertinoPage<object?>(key: pageKeyOne, maintainState: maintainState, child: new Text("first")),
                new CupertinoPage<object?>(key: pageKeyTwo, child: new Text("second")),
            ],
            detector));
        PumpPages(maintainState: false);
        Assert.False(detector.HasTransition);
        // Page one does not maintain state.
        Finds.Nothing(Find.Text("first", skipOffstage: false));
        Finds.OneWidget(Find.Text("second"));

        PumpPages(maintainState: true);
        // There should be no transition because the page has the same key.
        Assert.False(detector.HasTransition);
        // Page one sets the maintain state to be true, its widget tree should be built.
        Finds.OneWidget(Find.Text("first", skipOffstage: false));
        Finds.OneWidget(Find.Text("second"));
    }

    [Fact(DisplayName = "Popping routes should cancel down events")]
    public void PoppingRoutesShouldCancelDownEvents()
    {
        Tester.PumpWidget(new PostRouteCancelApp());
        TestGesture gesture = Tester.CreateGesture();
        gesture.Down(Tester.GetCenter(Find.Text("PointerCancelEvents: 0")));
        gesture.Up();
        Tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<CupertinoButton>());
        Finds.OneWidget(Find.Text("Hold"));

        gesture.Down(Tester.GetCenter(Find.Text("Hold")));
        Tester.Pump(Seconds(2));
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Hold"));
        Finds.OneWidget(Find.ByType<CupertinoButton>());
        Finds.OneWidget(Find.Text("PointerCancelEvents: 1"));
    }

    [Fact(DisplayName = "Popping routes during back swipe should not crash")]
    public void PoppingRoutesDuringBackSwipeShouldNotCrash()
    {
        // Regression test for https://github.com/flutter/flutter/issues/63984#issuecomment-675679939
        var route = new CupertinoPageRoute<object?>(builder: _ => CenteredPage("child"));
        Tester.PumpWidget(new CupertinoApp(home: new Text("Home")));
        Navigator.Push(route);
        Tester.PumpAndSettle();

        TestGesture gesture = Tester.CreateGesture();
        gesture.Down(new Offset(3, 300));
        // Need 2 events to form a valid drag.
        Tester.Pump(Ms(100));
        gesture.MoveTo(new Offset(30, 300), timeStamp: Ms(100));
        Tester.Pump(Ms(200));
        gesture.MoveTo(new Offset(50, 300), timeStamp: Ms(200));
        // Pause a while so that the route is popped when the drag is canceled.
        Tester.Pump(Ms(1000));
        gesture.MoveTo(new Offset(51, 300), timeStamp: Ms(1200));
        // Remove the drag.
        Navigator.RemoveRoute(route);
        Tester.Pump();
        Assert.Null(Tester.TakeException());
    }

    private static Route RestorableModal(BuildContext context, object? arguments) =>
        new CupertinoModalPopupRoute<object?>(builder: _ => new CupertinoActionSheet(
            title: new Text("Title"),
            message: new Text("Message"),
            actions: [new CupertinoActionSheetAction(new Text("Action One"), () => { })]));

    [Fact(DisplayName = "CupertinoModalPopupRoute is state restorable")]
    public void CupertinoModalPopupRouteIsStateRestorable()
    {
        Tester.PumpWidget(new CupertinoApp(
            restorationScopeId: "app",
            home: new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Home")),
                child: new Center(child: new Builder(builder: context => new CupertinoButton(
                    onPressed: () => Widgets.Navigator.Of(context).RestorablePush(RestorableModal),
                    child: new Text("X")))))));
        Finds.Nothing(Find.ByType<CupertinoActionSheet>());
        TapTextAndSettle("X");
        Finds.OneWidget(Find.ByType<CupertinoActionSheet>());

        TestRestorationData restorationData = Tester.GetRestorationData();
        Tester.RestartAndRestore();
        Finds.OneWidget(Find.ByType<CupertinoActionSheet>());

        // Tap on the barrier.
        Tester.TapAt(new Offset(10.0, 10.0));
        Tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<CupertinoActionSheet>());

        Tester.RestoreFrom(restorationData);
        Finds.OneWidget(Find.ByType<CupertinoActionSheet>());
    }

    [Theory(DisplayName = "showCupertinoDialog/showCupertinoModalPopup avoids overlapping display features: "
        + "positioning with anchorPoint, with Directionality, by default")]
    [InlineData(true, 1000.0, TextDirection.Ltr, 410.0, 800.0)]
    [InlineData(true, null, TextDirection.Rtl, 410.0, 800.0)]
    [InlineData(true, null, TextDirection.Ltr, 0.0, 390.0)]
    [InlineData(false, 1000.0, TextDirection.Ltr, 410.0, 800.0)]
    [InlineData(false, null, TextDirection.Rtl, 410.0, 800.0)]
    [InlineData(false, null, TextDirection.Ltr, 0.0, 390.0)]
    public void ShowAvoidsOverlappingDisplayFeatures(
        bool dialog,
        double? anchorX,
        TextDirection textDirection,
        double left,
        double right)
    {
        Tester.PumpWidget(new CupertinoApp(
            builder: (_, child) => new MediaQuery(
                // Display has a vertical hinge down the middle.
                data: new MediaQueryData(
                    Size: new Size(800, 600),
                    DisplayFeatures: [new DisplayFeature(Rect.FromLTRB(390, 0, 410, 600), DisplayFeatureType.Hinge)]),
                child: new Directionality(textDirection: textDirection, child: child!)),
            home: new Center(child: new Text("Test"))));
        BuildContext context = Tester.Element(Find.Text("Test"));
        Offset? anchorPoint = anchorX is { } x ? new Offset(x, 0) : null;
        _ = dialog
            ? CupertinoDialogs.ShowCupertinoDialog<object?>(context, _ => new Placeholder(), anchorPoint: anchorPoint)
            : CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                context,
                _ => new Placeholder(),
                anchorPoint: anchorPoint);
        Tester.PumpAndSettle();

        Rect placeholder = Tester.GetRect(Find.ByType<Placeholder>());
        Close(left, placeholder.Left);
        Close(right, placeholder.Right);
        if (dialog)
        {
            Close(0.0, placeholder.Top);
            Close(600.0, placeholder.Bottom);
        }
    }

    [Fact(DisplayName = "fullscreen routes do not transition previous route")]
    public void FullscreenRoutesDoNotTransitionPreviousRoute()
    {
        Tester.PumpWidget(new CupertinoApp(initialRoute: "/", onGenerateRoute: settings => settings.Name == "/"
            ? new PageRouteBuilder(pageBuilder: (_, _, _) => new CupertinoPageScaffold(
                navigationBar: new CupertinoNavigationBar(middle: new Text("Page 1")),
                child: new Container()))
            : new CupertinoPageRoute<object?>(
                fullscreenDialog: true,
                builder: _ => new CupertinoPageScaffold(
                    navigationBar: new CupertinoNavigationBar(middle: new Text("Page 2")),
                    child: new Container()))));
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        double pageTitleDx = LeftOf("Page 1");

        Navigator.PushNamed("/next");
        PumpFor(100);
        // Second page is transitioning in, first page didn't move.
        Finds.OneWidget(Find.Text("Page 2"));
        Assert.Equal(pageTitleDx, LeftOf("Page 1"));
    }

    [Theory(DisplayName = "Setting CupertinoDialogRoute/CupertinoModalPopupRoute.requestFocus to false does not "
        + "request focus on the route")]
    [InlineData(true)]
    [InlineData(false)]
    public void SettingRequestFocusToFalseDoesNotRequestFocusOnTheRoute(bool dialog)
    {
        FocusNode focusNode = NewFocusNode();
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField(focusNode: focusNode)));
        BuildContext savedContext = Tester.Element(Find.ByType<CupertinoTextField>());
        Assert.False(focusNode.HasFocus);
        focusNode.RequestFocus();
        Tester.Pump();
        Assert.True(focusNode.HasFocus);
        Route NewRoute(bool? requestFocus) => dialog
            ? new CupertinoDialogRoute<object?>(
                builder: _ => new Text("Route Text"), context: savedContext, requestFocus: requestFocus)
            : new CupertinoModalPopupRoute<object?>(builder: _ => new Text("Route Text"), requestFocus: requestFocus);

        // The route requests focus when requestFocus is null.
        Navigator.Push(NewRoute(null));
        Tester.Pump();
        Finds.OneWidget(Find.Text("Route Text"));
        Assert.False(focusNode.HasFocus);

        Navigator.Pop();
        Tester.Pump();
        if (dialog)
        {
            Finds.Nothing(Find.Text("Route Text"));
        }

        Assert.True(focusNode.HasFocus);

        // The route does not request focus when requestFocus is false.
        Navigator.Push(NewRoute(false));
        Tester.Pump();
        Assert.NotEmpty(Tester.ElementList(Find.Text("Route Text")));
        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "Setting CupertinoPageRoute.requestFocus to false does not request focus on the page")]
    public void SettingPageRouteRequestFocusToFalseDoesNotRequestFocusOnThePage()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Container()));
        Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => new Text("Page Two")));
        PumpFor(100);
        Assert.True(FocusScope.Of(Tester.Element(Find.Text("Page Two"))).HasFocus);
        Navigator.Pop();
        Tester.PumpAndSettle();

        Navigator.Push(new CupertinoPageRoute<object?>(requestFocus: false, builder: _ => new Text("Page Two")));
        PumpFor(100);
        Assert.False(FocusScope.Of(Tester.Element(Find.Text("Page Two"))).HasFocus);
    }

    [Theory(DisplayName = "requestFocus works correctly in showCupertinoModalPopup/showCupertinoDialog.")]
    [InlineData(true)]
    [InlineData(false)]
    public void RequestFocusWorksInShow(bool dialog)
    {
        FocusNode focusNode = NewFocusNode();
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField(focusNode: focusNode)));
        focusNode.RequestFocus();
        Tester.Pump();
        Assert.True(focusNode.HasFocus);
        void Show(bool requestFocus)
        {
            BuildContext context = Navigator.Context;
            _ = dialog
                ? CupertinoDialogs.ShowCupertinoDialog<object?>(
                    context, _ => new Text("popup"), requestFocus: requestFocus)
                : CupertinoDialogs.ShowCupertinoModalPopup<object?>(
                    context, _ => new Text("popup"), requestFocus: requestFocus);
            Tester.PumpAndSettle();
        }

        Show(requestFocus: true);
        Assert.True(FocusScope.Of(Tester.Element(Find.Text("popup"))).HasFocus);
        Assert.False(focusNode.HasFocus);
        Navigator.Pop();
        Tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        Show(requestFocus: false);
        Assert.False(FocusScope.Of(Tester.Element(Find.Text("popup"))).HasFocus);
        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "CupertinoPageTransitionsBuilder builds a CupertinoPageTransition and has the right defaults")]
    public void PageTransitionsBuilderDefaults()
    {
        Tester.PumpWidget(new CupertinoApp(routes: new Dictionary<string, WidgetBuilder>
        {
            ["/"] = _ => CenteredPage("page a"),
            ["/b"] = _ => CenteredPage("page b"),
        }));
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());
        Navigator.PushNamed("/b");
        Tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page b"));
        Finds.OneWidget(Find.ByType<CupertinoPageTransition>());

        var builder = new CupertinoPageTransitionsBuilder();
        Assert.Equal(Ms(500), builder.TransitionDuration);
        Assert.Equal(CupertinoPageTransition.DelegatedTransition, builder.DelegatedTransition);
    }

    // ------------------------------------------------------------------------------------------- page_test.dart

    [Theory(DisplayName = "test iOS page transition (LTR) and (RTL)")]
    [InlineData(false)]
    [InlineData(true)]
    public void IosPageTransition(bool rtl)
    {
        Tester.PumpWidget(NumberedPagesApp(localizationsDelegates: rtl ? [new RtlWidgetsDelegate()] : null));
        Tester.Pump();
        Offset initial = Tester.GetTopLeft(Find.Text("Page 1"));
        void ExpectTransient(double? expectedLeft)
        {
            Offset transient = Tester.GetTopLeft(Find.Text("Page 1"));
            Offset second = Tester.GetTopLeft(Find.Text("Page 2"));
            // Page 1 is moving to the left (to the right in RTL), page 2 comes in from the other side.
            int direction = rtl ? -1 : 1;
            Assert.True(direction * (initial.Dx - transient.Dx) > 0);
            Assert.True(direction * (second.Dx - initial.Dx) > 0);
            // Page 1 isn't moving vertically, and is aligned with page 2.
            Assert.Equal(initial.Dy, transient.Dy);
            Assert.Equal(initial.Dy, second.Dy);
            if (expectedLeft is { } left)
            {
                Close(left, transient.Dx, 1.0);
            }
        }

        Navigator.PushNamed("/next");
        PumpFor(150);
        ExpectTransient(rtl ? null : 158);
        Tester.PumpAndSettle();
        // Page 2 covers page 1.
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));

        Navigator.Pop();
        PumpFor(100);
        ExpectTransient(rtl ? null : 220);
        Tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 2"));
        // Page 1 is back where it started.
        Assert.Equal(initial, Tester.GetTopLeft(Find.Text("Page 1")));
    }

    [Fact(DisplayName = "test iOS fullscreen dialog transition")]
    public void IosFullscreenDialogTransition()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new Text("Page 1"))));
        Offset initial = Tester.GetTopLeft(Find.Text("Page 1"));
        void ExpectTransient()
        {
            // Page 1 doesn't move, page 2 comes in from the bottom.
            Assert.Equal(initial, Tester.GetTopLeft(Find.Text("Page 1")));
            Offset second = Tester.GetTopLeft(Find.Text("Page 2"));
            Assert.Equal(initial.Dx, second.Dx);
            Assert.True(second.Dy > initial.Dy);
        }

        Navigator.Push(new CupertinoPageRoute<object?>(
            fullscreenDialog: true,
            builder: _ => new Center(child: new Text("Page 2"))));
        PumpFor(100);
        ExpectTransient();
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 1"));

        Navigator.Pop();
        PumpFor(100);
        ExpectTransient();
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Page 2"));
        Assert.Equal(initial, Tester.GetTopLeft(Find.Text("Page 1")));
    }

    [Theory(DisplayName = "test only edge swipes work (LTR) and (RTL)")]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyEdgeSwipesWork(bool rtl)
    {
        Tester.PumpWidget(NumberedPagesApp(localizationsDelegates: rtl ? [new RtlWidgetsDelegate()] : null));
        Tester.Pump();
        Navigator.PushNamed("/next");
        Tester.PumpAndSettle();
        double start = rtl ? 795.0 : 5.0;
        double end = rtl ? 5.0 : 795.0;
        double back = rtl ? -300.0 : 300.0;
        void ExpectAfterDrag(double from, double by, bool firstPageShown)
        {
            TestGesture gesture = StartGesture(new Offset(from, 200.0));
            gesture.MoveBy(new Offset(by, 0.0));
            Tester.Pump();
            Finds.NWidgets(Find.Text("Page 1"), firstPageShown ? 1 : 0);
            Finds.OneWidget(Find.Text("Page 2"));
        }

        // Drag from the middle.
        ExpectAfterDrag(200.0, back, false);
        // Drag from the far edge inwards, then outwards: nothing should happen.
        ExpectAfterDrag(end, -back, false);
        ExpectAfterDrag(end, back, false);
        // Drag from the back edge: page 1 is now visible.
        ExpectAfterDrag(start, back, true);
    }

    [Theory(DisplayName = "test edge swipes work with media query padding (LTR) and (RLT)")]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void EdgeSwipesWorkWithMediaQueryPadding(TextDirection textDirection)
    {
        bool rtl = textDirection == TextDirection.Rtl;
        Tester.PumpWidget(new CupertinoApp(
            builder: (_, navigator) => new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(Padding: rtl ? EdgeInsets.Only(right: 40) : EdgeInsets.Only(left: 40)),
                    child: navigator!)),
            home: new Placeholder()));
        foreach (string text in (string[])["Page 1", "Page 2"])
        {
            Navigator.Push(new CupertinoPageRoute<object?>(builder: _ => new Center(child: new Text(text))));
            Tester.PumpAndSettle();
        }

        Finds.Nothing(Find.Text("Page 1"));
        // Now drag from inside the padding.
        TestGesture gesture = StartGesture(new Offset(rtl ? 765.0 : 35.0, 200.0));
        gesture.MoveBy(new Offset(rtl ? -300.0 : 300.0, 0.0));
        Tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
    }

    [Fact(DisplayName = "CupertinoPage does not lose its state when transitioning out")]
    public void CupertinoPageDoesNotLoseItsStateWhenTransitioningOut()
    {
        var navigator = new LabeledGlobalKey<NavigatorState>(null);
        Tester.PumpWidget(new KeepsStateApp(navigator));
        Finds.OneWidget(Find.Text("subpage"));
        Finds.Nothing(Find.Text("home"));

        navigator.CurrentState!.Pop();
        Tester.Pump();
        Finds.OneWidget(Find.Text("subpage"));
        Finds.OneWidget(Find.Text("home"));
    }

    [Fact(DisplayName = "CupertinoPage restores its state")]
    public void CupertinoPageRestoresItsState()
    {
        Tester.PumpWidget(new RootRestorationScope(
            restorationId: "root",
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Navigator(
                        pages: [new CupertinoPage<object?>(restorationId: "p1", child: new RestorableCounter("p1"))],
                        onPopPage: (_, _) => false,
                        restorationScopeId: "nav",
                        onGenerateRoute: settings => new CupertinoPageRoute<object?>(
                            settings: settings,
                            builder: _ => new RestorableCounter(settings.Name!)))))));
        void ExpectPage(string page, int count)
        {
            Finds.OneWidget(Find.Text(page));
            Finds.OneWidget(Find.Text($"count: {count}"));
        }

        ExpectPage("p1", 0);
        TapText("increment");
        Tester.Pump();
        ExpectPage("p1", 1);

        Navigator.RestorablePushNamed("p2");
        Tester.PumpAndSettle();
        Finds.Nothing(Find.Text("p1"));
        TapText("increment");
        Tester.Pump();
        TapText("increment");
        Tester.Pump();
        ExpectPage("p2", 2);

        Tester.RestartAndRestore();
        ExpectPage("p2", 2);
        Navigator.Pop();
        Tester.PumpAndSettle();
        ExpectPage("p1", 1);
    }

    private sealed class RecordingObserver : NavigatorObserver
    {
        private readonly List<string> _invocations = [];

        public List<Route> Pushed { get; } = [];

        public string TakeLast()
        {
            string last = _invocations[^1];
            _invocations.RemoveAt(_invocations.Count - 1);
            return last;
        }

        public override void DidStartUserGesture(Route route, Route? previousRoute) =>
            _invocations.Add("didStartUserGesture");

        public override void DidPop(Route route, Route? previousRoute) => _invocations.Add("didPop");

        public override void DidPush(Route route, Route? previousRoute)
        {
            _invocations.Add("didPush");
            Pushed.Add(route);
        }

        public override void DidStopUserGesture() => _invocations.Add("didStopUserGesture");
    }

    private sealed class TransitionDetector : DefaultTransitionDelegate
    {
        public bool HasTransition { get; private set; }

        public override IEnumerable<RouteTransitionRecord> Resolve(
            IReadOnlyList<RouteTransitionRecord> newPageRouteHistory,
            IReadOnlyDictionary<RouteTransitionRecord?, RouteTransitionRecord> locationToExitingPageRoute,
            IReadOnlyDictionary<RouteTransitionRecord?, IReadOnlyList<RouteTransitionRecord>> pageRouteToPagelessRoutes)
        {
            HasTransition = true;
            return base.Resolve(newPageRouteHistory, locationToExitingPageRoute, pageRouteToPagelessRoutes);
        }
    }

    private sealed class RtlWidgetsDelegate : LocalizationsDelegate<WidgetsLocalizations>
    {
        public override bool IsSupported(Locale locale) => true;

        public override WidgetsLocalizations LoadTyped(Locale locale) => new RtlWidgetsLocalizations();

        public override bool ShouldReload(LocalizationsDelegate oldDelegate) => false;
    }

    private sealed class RtlWidgetsLocalizations : DefaultWidgetsLocalizations
    {
        public override TextDirection TextDirection => TextDirection.Rtl;
    }

    private sealed class PageUpdateApp : StatefulWidget
    {
        public override State CreateState() => new PageUpdateAppState();
    }

    private sealed class PageUpdateAppState : State<PageUpdateApp>
    {
        private bool _updatePages;

        public override Widget Build(BuildContext context) => new CupertinoApp(home: new Navigator(
            key: new LabeledGlobalKey<State>(null),
            pages:
            [
                new CupertinoPage<object?>(name: "/home", child: new Text("home")),
                _updatePages
                    ? new CupertinoPage<object?>(name: "/home/new", child: new Text("New page"))
                    : new CupertinoPage<object?>(name: "/home/old", child: BuildMainPage()),
            ],
            onPopPage: (_, _) => false));

        private Widget BuildMainPage() => new CupertinoPageScaffold(child: new Center(child: new CupertinoButton(
            onPressed: () => _ = new Timer(Seconds(2), () => SetState(() => _updatePages = true)),
            child: new Text("Update Pages"))));
    }

    private sealed class PostRouteCancelApp : StatefulWidget
    {
        public override State CreateState() => new PostRouteCancelAppState();
    }

    private sealed class PostRouteCancelAppState : State<PostRouteCancelApp>
    {
        private int _counter;

        public override Widget Build(BuildContext context) => new CupertinoApp(
            initialRoute: "home",
            onGenerateRoute: settings => new CupertinoPageRoute<object?>(
                settings: settings,
                builder: routeContext => settings.Name switch
                {
                    "home" => BuildHome(routeContext),
                    "sub" => BuildSub(routeContext),
                    _ => throw new NotSupportedException(),
                }));

        private Widget BuildHome(BuildContext context) => new Center(child: new CupertinoButton(
            child: new Text($"PointerCancelEvents: {_counter}"),
            onPressed: () => Widgets.Navigator.PushNamed(context, "sub")));

        private Widget BuildSub(BuildContext context) => new Listener(
            onPointerDown: down => _ = new Timer(Seconds(1), () => Widgets.Navigator.Pop(context)),
            onPointerCancel: _ => SetState(() => _counter += 1),
            child: new Center(child: new Text("Hold", style: new TextStyle(Color: CupertinoColors.ActiveBlue))));
    }

    private sealed class KeepsStateApp(GlobalKey<NavigatorState> navigatorKey) : StatefulWidget
    {
        public GlobalKey<NavigatorState> NavigatorKey { get; } = navigatorKey;

        public override State CreateState() => new KeepsStateAppState();
    }

    private sealed class KeepsStateAppState : State<KeepsStateApp>
    {
        private string? _subpage = "subpage";

        public override Widget Build(BuildContext context) => new CupertinoApp(home: new Navigator(
            key: Widget.NavigatorKey,
            pages: _subpage is { } subpage
                ?
                [
                    new CupertinoPage<object?>(child: new Text("home")),
                    new CupertinoPage<object?>(child: new Text(subpage)),
                ]
                : [new CupertinoPage<object?>(child: new Text("home"))],
            onPopPage: (route, result) =>
            {
                if (!route.DidPop(result))
                {
                    return false;
                }

                SetState(() => _subpage = null);
                return true;
            }));
    }

    private sealed class RestorableCounter(string restorationId) : StatefulWidget
    {
        public string RestorationId { get; } = restorationId;

        public override State CreateState() => new RestorableCounterState();
    }

    private sealed class RestorableCounterState : RestorationState<RestorableCounter>
    {
        private readonly RestorableInt _counter = new(0);

        protected override string? RestorationId => Widget.RestorationId;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore) =>
            RegisterForRestoration(_counter, "counter");

        public override void Dispose()
        {
            base.Dispose();
            _counter.Dispose();
        }

        public override Widget Build(BuildContext context) => new Column(children:
        [
            new Text(Widget.RestorationId),
            new Text($"count: {_counter.Value}"),
            new CupertinoButton(onPressed: () => SetState(() => _counter.Value++), child: new Text("increment")),
        ]);
    }
}
