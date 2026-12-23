using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/scrollbar_test.dart, scrollbar_paint_test.dart (cupertino_ui 1.1.7).

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoScrollbarDartParityTests : CupertinoDartTestBase
{
    private const double ScrollAmount = 10.0;
    private static readonly CupertinoDynamicColor ScrollbarColor = CupertinoDynamicColor.WithBrightness(
        color: new Color(0x59000000),
        darkColor: new Color(0x80FFFFFF));

    private static readonly TimeSpan TimeToFade = TimeSpan.FromMilliseconds(1200);
    private static readonly TimeSpan FadeDuration = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan ResizeDuration = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan LongPressDuration = TimeSpan.FromMilliseconds(100);

    private static Finder Scrollbar => Find.ByType<CupertinoScrollbar>();

    private static Finder ScrollView => Find.ByType<SingleChildScrollView>();

    private static Widget Host(Widget child, Brightness brightness = Brightness.Light) => new Directionality(
        TextDirection.Ltr,
        new MediaQuery(data: new MediaQueryData(PlatformBrightness: brightness), child: child));

    private static SingleChildScrollView Content(
        ScrollController? controller = null,
        double size = 4000.0,
        Axis axis = Axis.Vertical,
        bool reverse = false,
        bool? primary = null) => new(
        controller: controller,
        scrollDirection: axis,
        reverse: reverse,
        primary: primary,
        child: new SizedBox(width: size, height: size));

    private static void ExpectThumb(Color? color = null, RRect? rrect = null) =>
        PaintAssert.Paints(Scrollbar, PaintPattern.Paints.RRect(rrect, color));

    private static void ExpectNoThumb() => PaintAssert.DoesNotPaint(Scrollbar, PaintPattern.Paints.RRect());

    private static RRect Thumb(double left, double top, double right, double bottom, double radius) =>
        RRect.FromLTRBR(left, top, right, bottom, Radius.Circular(radius));

    [Fact(DisplayName = "Scrollbar never goes away until finger lift")]
    public void NeverGoesAwayUntilFingerLift()
    {
        Tester.PumpWidget(Host(new CupertinoScrollbar(child: Content())));
        TestGesture gesture = StartGesture(Tester.GetCenter(ScrollView));
        gesture.MoveBy(new Offset(0.0, -10.0));
        Tester.Pump();
        // Scrollbar fully showing
        Tester.Pump(Ms(500));
        ExpectThumb(ScrollbarColor.Color);

        Tester.Pump(Seconds(3));
        Tester.Pump(Seconds(3));
        // Still there.
        ExpectThumb(ScrollbarColor.Color);

        gesture.Up();
        Tester.Pump(TimeToFade);
        Tester.Pump(FadeDuration * 0.5);
        // Opacity going down now.
        ExpectThumb(ScrollbarColor.Color.WithAlpha(69));
    }

    [Fact(DisplayName = "Scrollbar dark mode")]
    public void DarkMode()
    {
        Widget Build(Brightness brightness) => Host(new CupertinoScrollbar(child: Content()), brightness);
        Tester.PumpWidget(Build(Brightness.Light));
        TestGesture gesture = StartGesture(Tester.GetCenter(ScrollView));
        gesture.MoveBy(new Offset(0.0, 10.0));
        Tester.Pump();
        // Scrollbar fully showing
        Tester.PumpAndSettle();
        ExpectThumb(ScrollbarColor.Color);

        Tester.PumpWidget(Build(Brightness.Dark));
        ExpectThumb(ScrollbarColor.DarkColor);
    }

    [Theory(DisplayName = "Scrollbar thumb can be dragged with long press (- reverse, - horizontal axis, "
        + "- horizontal axis, reverse)")]
    [InlineData(Axis.Vertical, false, 796.0, 50.0)]
    [InlineData(Axis.Vertical, true, 796.0, 550.0)]
    [InlineData(Axis.Horizontal, false, 50.0, 596.0)]
    [InlineData(Axis.Horizontal, true, 750.0, 596.0)]
    public void ThumbCanBeDraggedWithLongPress(Axis axis, bool reverse, double x, double y)
    {
        ScrollController controller = NewScrollController();
        // The vertical cases attach through the PrimaryScrollController.
        Tester.PumpWidget(Host(axis == Axis.Vertical
            ? new PrimaryScrollController(
                controller: controller,
                child: new CupertinoScrollbar(child: Content(reverse: reverse)))
            : new CupertinoScrollbar(
                controller: controller,
                child: Content(controller, axis: axis, reverse: reverse))));
        Assert.Equal(0.0, controller.Offset);
        double sign = reverse ? -1 : 1;
        Offset Along(double delta) => axis == Axis.Vertical ? new Offset(0, delta) : new Offset(delta, 0);

        // Scroll a bit.
        TestGesture scrollGesture = StartGesture(Tester.GetCenter(ScrollView));
        scrollGesture.MoveBy(Along(-ScrollAmount * sign));
        Tester.Pump();
        Tester.Pump(Ms(500));
        // Scrollbar thumb is fully showing and scroll offset has moved by scrollAmount.
        ExpectThumb(ScrollbarColor.Color);
        Assert.Equal(ScrollAmount, controller.Offset);
        scrollGesture.Up();
        Tester.Pump();

        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        int HapticCalls() => platform.Methods.Count(method => method == "HapticFeedback.vibrate");

        // Long press on the scrollbar thumb and expect a vibration after it resizes.
        TestGesture dragGesture = StartGesture(new Offset(x, y));
        Tester.Pump(LongPressDuration);
        Assert.Equal(0, HapticCalls());
        Tester.Pump(ResizeDuration);
        // Allow the haptic feedback some slack.
        Tester.Pump(Ms(1));
        Assert.Equal(1, HapticCalls());

        // Drag the thumb down to scroll down.
        dragGesture.MoveBy(Along(ScrollAmount * sign));
        Tester.Pump(Ms(100));
        dragGesture.Up();
        Tester.PumpAndSettle();

        // The view has scrolled more than it would have by a swipe gesture of the same distance.
        Assert.True(controller.Offset > ScrollAmount * 2);
        // The scrollbar thumb is still fully visible.
        ExpectThumb(ScrollbarColor.Color);

        // Let the thumb fade out so all timers have resolved.
        Tester.Pump(TimeToFade);
        Tester.Pump(FadeDuration);
    }

    [Fact(DisplayName = "Scrollbar changes thickness and radius when dragged")]
    public void ChangesThicknessAndRadiusWhenDragged()
    {
        const double thickness = 20;
        const double thicknessWhileDragging = 40;
        const double radius = 10;
        const double radiusWhileDragging = 20;
        const double inset = 3;
        const double scaleFactor = 2;
        var screenSize = new Size(800, 600);
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(Host(new PrimaryScrollController(
            controller: controller,
            child: new CupertinoScrollbar(
                thickness: thickness,
                thicknessWhileDragging: thicknessWhileDragging,
                radius: Radius.Circular(radius),
                radiusWhileDragging: Radius.Circular(radiusWhileDragging),
                child: new SingleChildScrollView(child: new SizedBox(
                    width: screenSize.Width * scaleFactor,
                    height: screenSize.Height * scaleFactor))))));
        Assert.Equal(0.0, controller.Offset);

        // Scroll a bit to cause the scrollbar thumb to be shown; undo the scroll to put the thumb back at the top.
        TestGesture scrollGesture = StartGesture(Tester.GetCenter(ScrollView));
        scrollGesture.MoveBy(new Offset(0.0, -ScrollAmount));
        Tester.Pump();
        Tester.Pump(Ms(500));
        scrollGesture.MoveBy(new Offset(0.0, ScrollAmount));
        Tester.Pump();
        scrollGesture.Up();
        Tester.Pump();

        void Expect(double currentThickness, double currentRadius) => ExpectThumb(rrect: RRect.FromRectAndRadius(
            Rect.FromLTWH(
                screenSize.Width - inset - currentThickness,
                inset,
                currentThickness,
                (screenSize.Height - (2 * inset)) / scaleFactor),
            Radius.Circular(currentRadius)));

        // Long press on the scrollbar thumb and expect it to grow.
        TestGesture dragGesture = StartGesture(new Offset(780.0, 50.0));
        Tester.Pump(LongPressDuration);
        Expect(thickness, radius);
        Tester.Pump(ResizeDuration / 2);
        Expect((thickness + thicknessWhileDragging) / 2, (radius + radiusWhileDragging) / 2);
        Tester.Pump(ResizeDuration / 2);
        Expect(thicknessWhileDragging, radiusWhileDragging);

        // Let the thumb fade out so all timers have resolved.
        dragGesture.Up();
        Tester.PumpAndSettle();
        Tester.Pump(TimeToFade);
        Tester.Pump(FadeDuration);
    }

    [DebugOnlyFact(DisplayName = "When thumbVisibility is true, must pass a controller or find "
        + "PrimaryScrollController")]
    public void ThumbVisibilityNeedsAController()
    {
        Tester.PumpWidget(Host(new CupertinoScrollbar(thumbVisibility: true, child: Content())));
        Assert.IsType<AssertionError>(Tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "When thumbVisibility is true, must pass a controller or find PrimaryScrollController "
        + "that is attached to a scroll view")]
    public void ThumbVisibilityNeedsAnAttachedController()
    {
        Tester.PumpWidget(Host(new CupertinoScrollbar(
            controller: NewScrollController(),
            thumbVisibility: true,
            child: Content())));
        Assert.IsType<FlutterError>(Tester.TakeException());
    }

    [Theory(DisplayName = "On first render with thumbVisibility: true, the thumb shows (with PrimaryScrollController)")]
    [InlineData(false)]
    [InlineData(true)]
    public void ThumbShowsOnFirstRender(bool primary)
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(Host(new PrimaryScrollController(
            controller: controller,
            child: new CupertinoScrollbar(
                thumbVisibility: true,
                controller: primary ? null : controller,
                child: Content(primary: primary ? true : null)))));
        Tester.PumpAndSettle();
        PaintAssert.Paints(Scrollbar, PaintPattern.Paints.Rect());
        ExpectThumb();
    }

    [Fact(DisplayName = "On first render with thumbVisibility: false, the thumb is hidden")]
    public void ThumbIsHiddenOnFirstRender()
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(Host(new PrimaryScrollController(
            controller: controller,
            child: new CupertinoScrollbar(controller: controller, child: Content()))));
        Tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Scrollbar, PaintPattern.Paints.Rect());
    }

    /// <summary>Pumps the upstream "change thumbVisibility" view.</summary>
    private void PumpToggleView(bool thumbVisibility)
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(Host(new StatefulBuilder((_, setState) => new Stack(children:
        [
            new CupertinoScrollbar(
                thumbVisibility: thumbVisibility,
                controller: controller,
                child: Content(controller)),
            new Positioned(
                bottom: 10,
                child: new CupertinoButton(
                    onPressed: () => setState(() => thumbVisibility = !thumbVisibility),
                    child: new Text("change thumbVisibility"))),
        ]))));
        Tester.PumpAndSettle();
    }

    [Fact(DisplayName = "With thumbVisibility: true, fling a scroll. While it is still scrolling, set "
        + "thumbVisibility: false. The thumb should not fade out until the scrolling stops.")]
    public void HidingTheThumbDuringAFling()
    {
        PumpToggleView(thumbVisibility: true);
        Tester.Fling(ScrollView, new Offset(0.0, -10.0), 10);
        ExpectThumb();
        Tester.Tap(Find.ByType<CupertinoButton>());
        Tester.PumpAndSettle();
        ExpectNoThumb();
    }

    [Fact(DisplayName = "With thumbVisibility: false, set thumbVisibility: true. The thumb should be always shown "
        + "directly / Toggling thumbVisibility while not scrolling fades the thumb in/out")]
    public void TogglingTheThumbWhileNotScrolling()
    {
        PumpToggleView(thumbVisibility: false);
        ExpectNoThumb();
        Tester.Tap(Find.ByType<CupertinoButton>());
        Tester.PumpAndSettle();
        ExpectThumb();
        Tester.Tap(Find.ByType<CupertinoButton>());
        Tester.PumpAndSettle();
        ExpectNoThumb();
    }

    [Fact(DisplayName = "With thumbVisibility: false, fling a scroll. While it is still scrolling, set "
        + "thumbVisibility: true. The thumb should not fade even after the scrolling stops")]
    public void ShowingTheThumbDuringAFling()
    {
        PumpToggleView(thumbVisibility: false);
        ExpectNoThumb();
        Tester.Fling(ScrollView, new Offset(0.0, -10.0), 10);
        ExpectThumb();
        Tester.Tap(Find.ByType<CupertinoButton>());
        Tester.Pump();
        ExpectThumb();
        // Wait for the timer delay to expire.
        Tester.Pump(Ms(600));
        Tester.PumpAndSettle();
        // Scrollbar thumb is showing after scroll finishes and timer ends.
        ExpectThumb();
    }

    [Theory(DisplayName = "Tapping the track area pages the Scroll View except on iOS / … does not page … on iOS")]
    [MemberData(nameof(AllPlatforms))]
    public void TappingTheTrack(TargetPlatform platform)
    {
        SetPlatform(platform);
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(Host(new CupertinoScrollbar(
            thumbVisibility: true,
            controller: controller,
            child: Content(controller, size: 1000.0))));
        Tester.PumpAndSettle();
        RRect top = Thumb(794.0, 3.0, 797.0, 359.4, 1.5);
        Assert.Equal(0.0, controller.Offset);
        ExpectThumb(ScrollbarColor.Color, top);

        // Tap on the track area below the thumb.
        Tester.TapAt(new Offset(796.0, 550.0));
        Tester.PumpAndSettle();
        bool pages = platform != TargetPlatform.IOS;
        Assert.Equal(pages ? 400.0 : 0.0, controller.Offset);
        ExpectThumb(ScrollbarColor.Color, pages ? Thumb(794.0, 240.6, 797.0, 597.0, 1.5) : top);

        // Tap on the track area above the thumb.
        Tester.TapAt(new Offset(796.0, 50.0));
        Tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        ExpectThumb(ScrollbarColor.Color, top);
    }

    [DebugOnlyFact(DisplayName = "Throw if interactive with the bar when no position attached")]
    public void ThrowsWhenNoPositionIsAttached()
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(Host(new CupertinoScrollbar(
            controller: controller,
            thumbVisibility: true,
            child: Content(controller, size: 1000.0))));
        Tester.PumpAndSettle();
        ScrollPosition position = controller.Position;
        controller.Detach(position);
        FlutterErrorDetails? error = null;
        FlutterExceptionHandler? handler = FlutterError.OnError;
        FlutterError.OnError = details => error = details;
        try
        {
            StartGesture(new Offset(796.0, 50.0));
            Tester.Pump(LongPressDuration);
            Assert.NotNull(error);
        }
        finally
        {
            controller.Attach(position);
            FlutterError.OnError = handler;
        }
    }

    [DebugOnlyFact(DisplayName = "Interactive scrollbars should have a valid scroll controller")]
    public void InteractiveScrollbarsNeedAValidController()
    {
        Tester.PumpWidget(Host(new PrimaryScrollController(
            controller: NewScrollController(),
            child: new CupertinoScrollbar(child: Content(NewScrollController(), size: 1000.0)))));
        Tester.PumpAndSettle();
        Assert.Null(Tester.TakeException());

        // The thumb is not visible, so the scrollbar is not interactive until the view scrolls.
        TestGesture gesture = StartGesture(Tester.GetCenter(ScrollView));
        gesture.MoveBy(new Offset(0.0, -20.0));
        FlutterError exception = Assert.IsType<FlutterError>(Tester.TakeException());
        Assert.Contains("The Scrollbar's ScrollController has no ScrollPosition attached.", exception.Message);
    }

    [Fact(DisplayName = "Simultaneous dragging and pointer scrolling does not cause a crash")]
    public void SimultaneousDraggingAndPointerScrolling()
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(new CupertinoApp(home: new PrimaryScrollController(
            controller: controller,
            child: new CupertinoScrollbar(thumbVisibility: true, controller: controller, child: Content()))));
        Tester.PumpAndSettle();
        ExpectThumb(ScrollbarColor.Color, Thumb(794.0, 3.0, 797.0, 92.1, 1.5));

        // Drag the thumb down to scroll down.
        TestGesture dragGesture = StartGesture(new Offset(796.0, 50.0));
        Tester.Pump(LongPressDuration);
        Tester.Pump(ResizeDuration);
        dragGesture.MoveBy(new Offset(0.0, ScrollAmount));
        Tester.PumpAndSettle();
        // The view has scrolled more than it would have by a swipe gesture of the same distance.
        Assert.True(controller.Offset > 10.0);
        double previousOffset = controller.Offset;
        RRect dragged = Thumb(789.0, 13.0, 797.0, 102.1, 4.0);
        ExpectThumb(ScrollbarColor.Color, dragged);

        // Execute a pointer scroll while dragging (drag gesture has not come up yet): over the thumb it does nothing.
        var pointer = new TestPointer(Tester, 1, PointerDeviceKind.Mouse);
        pointer.Hover(new Offset(793.0, 15.0));
        Tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 20.0)));
        Tester.PumpAndSettle();
        Assert.Equal(previousOffset, controller.Offset);
        ExpectThumb(ScrollbarColor.Color, dragged);

        // Execute a pointer scroll over the center of the scrollable: it scrolls back to the top.
        pointer.Hover(Tester.GetCenter(ScrollView));
        Tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, -90.0)));
        Tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        ExpectThumb(ScrollbarColor.Color, Thumb(789.0, 3.0, 797.0, 92.1, 4.0));

        dragGesture.Up();
        Tester.PumpAndSettle();
        Assert.Equal(0.0, controller.Offset);
        ExpectThumb(ScrollbarColor.Color, Thumb(794.0, 3.0, 797.0, 92.1, 1.5));
    }

    [Fact(DisplayName = "CupertinoScrollbar scrollOrientation works correctly")]
    public void ScrollbarOrientationWorks()
    {
        ScrollController controller = NewScrollController();
        Tester.PumpWidget(new CupertinoApp(home: new PrimaryScrollController(
            controller: controller,
            child: new CupertinoScrollbar(
                thumbVisibility: true,
                controller: controller,
                scrollbarOrientation: ScrollbarOrientation.Left,
                child: Content()))));
        Tester.PumpAndSettle();
        PaintAssert.Paints(Scrollbar, PaintPattern.Paints
            .Rect(Rect.FromLTRB(0.0, 0.0, 9.0, 600.0))
            .Line(p1: new Offset(9.0, 0.0), p2: new Offset(9.0, 600.0), strokeWidth: 1.0)
            .RRect(Thumb(3.0, 3.0, 6.0, 92.1, 1.5), ScrollbarColor.Color));
    }

    [Fact(DisplayName = "CupertinoScrollbar does not crash at zero area")]
    public void DoesNotCrashAtZeroArea()
    {
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new SizedBox(
            width: 0,
            height: 0,
            child: new CupertinoScrollbar(child: new CustomScrollView())))));
        Assert.Equal(Size.Zero, Tester.GetSize(Scrollbar));
    }

    // scrollbar_paint_test.dart

    private static readonly Offset GestureOffset = new(0, -25);

    private void ScrollThereAndBack(Finder scrollable)
    {
        TestGesture gesture = StartGesture(Tester.GetCenter(scrollable));
        gesture.MoveBy(GestureOffset);
        // Move back to original position.
        gesture.MoveBy(new Offset(-GestureOffset.Dx, -GestureOffset.Dy));
        Tester.Pump();
        Tester.Pump(Ms(500));
    }

    private static Widget NavBarPage(ListView list) => new CupertinoApp(home: new MediaQuery(
        data: new MediaQueryData(Padding: EdgeInsets.FromLTRB(0, 20, 0, 34)),
        child: new CupertinoPageScaffold(
            navigationBar: new CupertinoNavigationBar(
                middle: new Text("Title"),
                backgroundColor: new Color(0x11111111)),
            child: new CupertinoScrollbar(child: list))));

    [Fact(DisplayName = "Paints iOS spec")]
    public void PaintsIOSSpec()
    {
        Tester.PumpWidget(Host(new CupertinoScrollbar(child: Content())));
        ExpectNoThumb();
        ScrollThereAndBack(ScrollView);
        ExpectThumb(ScrollbarColor.Color, RRect.FromRectAndRadius(
            Rect.FromLTWH(800.0 - 3 - 3, 3.0, 3, 600.0 / 4000.0 * (600.0 - (2 * 3))),
            Radius.Circular(1.5)));
    }

    [Fact(DisplayName = "Paints iOS spec with nav bar")]
    public void PaintsIOSSpecWithNavBar()
    {
        Tester.PumpWidget(NavBarPage(new ListView(children: [new SizedBox(width: 4000, height: 4000)])));
        ScrollThereAndBack(Find.ByType<ListView>());
        ExpectThumb(ScrollbarColor.Color, RRect.FromRectAndRadius(
            Rect.FromLTWH(
                800.0 - 3 - 3,
                44 + 20 + 3.0,
                3,
                // Fraction visible * (viewport size - padding - margin)
                (600.0 - 34 - 44 - 20) / 4000.0 * (600.0 - (2 * 3) - 34 - 44 - 20)),
            Radius.Circular(1.5)));
    }

    [Fact(DisplayName = "should not paint when there isn't enough space")]
    public void DoesNotPaintWithoutEnoughSpace()
    {
        Tester.PumpWidget(NavBarPage(new ListView(
            physics: new AlwaysScrollableScrollPhysics(parent: new BouncingScrollPhysics()),
            children: [new SizedBox(width: 10, height: 10)])));
        ScrollThereAndBack(Find.ByType<ListView>());
        ExpectNoThumb();

        // The scrollbar should not appear even when overscrolled.
        TestGesture overscrollGesture = StartGesture(Tester.GetCenter(Find.ByType<ListView>()));
        overscrollGesture.MoveBy(GestureOffset);
        Tester.Pump();
        Tester.Pump(Ms(500));
        ExpectNoThumb();
    }
}
