using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/scrollbar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollbarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MaterialScrollBehavior flings on different platforms")]
    public void MaterialScrollBehaviorFlingsOnDifferentPlatforms()
    {
        using FrameworkDartTester tester = CreateTester();
        double GetScrollOffset(FrameworkDartTester tester, bool last = true)
        {
            Finder viewportFinder = Find.ByType<Viewport>();
            if (last)
            {
                viewportFinder = viewportFinder.Last;
            }
            RenderViewport viewport = tester.RenderObject<RenderViewport>(viewportFinder);
            return viewport.Offset.Pixels;
        }

        void ResetScrollOffset(FrameworkDartTester tester)
        {
            RenderViewport viewport = tester.RenderObject<RenderViewport>(Find.ByType<Viewport>());
            var position = ((ScrollPosition)viewport.Offset);
            position.JumpTo(0.0);
        }

        void PumpTest(
            FrameworkDartTester tester,
            TargetPlatform? platform,
            bool scrollable = true,
            bool reverse = false,
            HashSet<LogicalKeyboardKey>? axisModifier = null,
            Axis scrollDirection = Axis.Vertical,
            ScrollController? controller = null,
            bool enableMouseDrag = true)
        {
            tester.PumpWidget(new MaterialApp(
                scrollBehavior: new NoScrollbarBehavior().CopyWith(
                    dragDevices: enableMouseDrag
                        ? Enum.GetValues<PointerDeviceKind>().ToHashSet()
                        : null,
                    pointerAxisModifiers: axisModifier),
                theme: new ThemeData(platform: platform),
                home: new CustomScrollView(
                    controller: controller,
                    reverse: reverse,
                    scrollDirection: scrollDirection,
                    physics: scrollable ? null : new NeverScrollableScrollPhysics(),
                    slivers: [
                        new SliverToBoxAdapter(child: new SizedBox(
                            height: scrollDirection == Axis.Vertical ? 2000.0 : null,
                            width: scrollDirection == Axis.Horizontal ? 2000.0 : null))
                    ])));
            tester.Pump(TimeSpan.FromSeconds(5)); // to let the theme animate
        }

        double dragOffset = 200.0;

        PumpTest(tester, TargetPlatform.Android);
        tester.Fling(Find.ByType<Scrollable>(), new Offset(0.0, -dragOffset), 1000.0);
        Assert.Equal(dragOffset, GetScrollOffset(tester));
        tester.Pump(); // trigger fling
        Assert.Equal(dragOffset, GetScrollOffset(tester));
        tester.Pump(TimeSpan.FromSeconds(5));
        double androidResult = GetScrollOffset(tester);

        ResetScrollOffset(tester);

        PumpTest(tester, TargetPlatform.IOS);
        tester.Fling(Find.ByType<Scrollable>(), new Offset(0.0, -dragOffset), 1000.0);
        // Scroll starts ease into the scroll on iOS.
        Near(197.16666666666669, GetScrollOffset(tester));
        tester.Pump(); // trigger fling
        Near(197.16666666666669, GetScrollOffset(tester));
        tester.Pump(TimeSpan.FromSeconds(5));
        double iOSResult = GetScrollOffset(tester);

        ResetScrollOffset(tester);

        PumpTest(tester, TargetPlatform.MacOS);
        tester.Fling(Find.ByType<Scrollable>(), new Offset(0.0, -dragOffset), 1000.0);
        // Scroll starts ease into the scroll on iOS.
        Near(197.16666666666669, GetScrollOffset(tester));
        tester.Pump(); // trigger fling
        Near(197.16666666666669, GetScrollOffset(tester));
        tester.Pump(TimeSpan.FromSeconds(5));
        double macOSResult = GetScrollOffset(tester);

        // Android is slipperier than MacOS, so the scroll offset should be greater.
        Assert.True(androidResult > macOSResult);
        // iOS is slipperier than Android, so the scroll offset should be greater.
        Assert.True(iOSResult > androidResult);
        // iOS is slipperier than MacOS, so the scroll offset should be greater.
        Assert.True(iOSResult > macOSResult);
    }

    [Fact(DisplayName = "Scrollbar doesn't show when tapping list")]
    public void ScrollbarDoesnTShowWhenTappingList()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildBoilerplate(child: new Center(child: new Container(
            decoration: new BoxDecoration(Border: Border.All(color: new Color(0xFFFFFF00))),
            height: 200.0,
            width: 300.0,
            child: new Scrollbar(child: new ListView(children: [
                new SizedBox(height: 40.0, child: new Text("0")),
                new SizedBox(height: 40.0, child: new Text("1")),
                new SizedBox(height: 40.0, child: new Text("2")),
                new SizedBox(height: 40.0, child: new Text("3")),
                new SizedBox(height: 40.0, child: new Text("4")),
                new SizedBox(height: 40.0, child: new Text("5")),
                new SizedBox(height: 40.0, child: new Text("6")),
                new SizedBox(height: 40.0, child: new Text("7"))
            ]))))));

        SchedulerBinding.Instance.DebugAssertNoTransientCallbacks(
            "Building a list with a scrollbar triggered an animation.");
        tester.Tap(Find.ByType<ListView>());
        SchedulerBinding.Instance.DebugAssertNoTransientCallbacks(
            "Tapping a block with a scrollbar triggered an animation.");
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));
        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -10.0));
        Assert.True(SchedulerBinding.Instance.TransientCallbackCount > 0);
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));
    }

    [Fact(DisplayName = "ScrollbarPainter does not divide by zero")]
    public void ScrollbarPainterDoesNotDivideByZero()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildBoilerplate(child: new SizedBox(
            height: 200.0,
            width: 300.0,
            child: new Scrollbar(child: new ListView(children: [
                new SizedBox(height: 40.0, child: new Text("0"))
            ])))));

        CustomPaint custom = tester.Widget<CustomPaint>(Find.Descendant(
            of: Find.ByType<Scrollbar>(),
            matching: Find.ByType<CustomPaint>()).First);
        var scrollPainter = Assert.IsAssignableFrom<ScrollbarPainter>(custom.ForegroundPainter);
        // Dragging makes the scrollbar first appear.
        tester.Drag(Find.Text("0"), new Offset(0.0, -10.0));
        tester.Pump(Ms(200));
        tester.Pump(Ms(200));

        var metrics = new FixedScrollMetrics(
            minScrollExtent: 0.0,
            maxScrollExtent: 0.0,
            pixels: 0.0,
            viewportDimension: 100.0,
            axisDirection: AxisDirection.Down,
            devicePixelRatio: tester.View.DevicePixelRatio);
        scrollPainter.Update(metrics, AxisDirection.Down);

        var context = new TestRecordingPaintingContext();
        scrollPainter.Paint(context.Canvas, new Size(10.0, 100.0));

        // Scrollbar is not supposed to draw anything if there isn't enough content.
        Assert.Empty(context.Calls);
    }

    [DebugOnlyFact(DisplayName =
        "When thumbVisibility is true, must pass a controller or find PrimaryScrollController")]
    public void WhenThumbVisibilityIsTrueMustPassAControllerOrFindPrimaryScrollController()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(),
                child: new Scrollbar(
                    thumbVisibility: true,
                    child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))));
        }

        tester.PumpWidget(ViewWithScroll());
        Assert.IsType<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName =
        "When thumbVisibility is true, must pass a controller that is attached to a scroll view or find "
        + "PrimaryScrollController")]
    public void WhenThumbVisibilityIsTrueMustPassAControllerThatIsAttachedToAScrollViewOrFindPrimaryScroll()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(),
                child: new Scrollbar(
                    thumbVisibility: true,
                    controller: controller,
                    child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))));
        }

        tester.PumpWidget(ViewWithScroll());
        Assert.IsType<FlutterError>(tester.TakeException());

        controller.Dispose();
    }

    [Fact(DisplayName = "On first render with thumbVisibility: true, the thumb shows")]
    public void OnFirstRenderWithThumbVisibilityTrueTheThumbShows()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(),
                child: new Scrollbar(
                    thumbVisibility: true,
                    controller: controller,
                    child: new SingleChildScrollView(
                        controller: controller,
                        child: new SizedBox(width: 4000.0, height: 4000.0)))));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName = "On first render with thumbVisibility: true, the thumb shows with PrimaryScrollController")]
    public void OnFirstRenderWithThumbVisibilityTrueTheThumbShowsWithPrimaryScrollController()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(),
                child: new PrimaryScrollController(
                    controller: controller,
                    child: new Builder(builder: _ =>
                    {
                        return new Scrollbar(
                            thumbVisibility: true,
                            child: new SingleChildScrollView(
                                primary: true,
                                child: new SizedBox(width: 4000.0, height: 4000.0)));
                    }))));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName = "On first render with thumbVisibility: false, the thumb is hidden")]
    public void OnFirstRenderWithThumbVisibilityFalseTheThumbIsHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(),
                child: new Scrollbar(
                    thumbVisibility: false,
                    controller: controller,
                    child: new SingleChildScrollView(
                        controller: controller,
                        child: new SizedBox(width: 4000.0, height: 4000.0)))));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName =
        "With thumbVisibility: true, fling a scroll. While it is still scrolling, set thumbVisibility: false. "
        + "The thumb should not fade out until the scrolling stops.")]
    public void WithThumbVisibilityTrueFlingAScrollWhileItIsStillScrollingSetThumbVisibilityFalseTheThumbS()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        bool thumbVisibility = true;
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Theme(
                    data: new ThemeData(),
                    child: new Scaffold(
                        floatingActionButton: new FloatingActionButton(
                            child: new Icon(Icons.ThreedRotation),
                            onPressed: () =>
                            {
                                setState(() =>
                                {
                                    thumbVisibility = !thumbVisibility;
                                });
                            }),
                        body: new Scrollbar(
                            thumbVisibility: thumbVisibility,
                            controller: controller,
                            child: new SingleChildScrollView(
                                controller: controller,
                                child: new SizedBox(width: 4000.0, height: 4000.0)))));
            }));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        tester.Fling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0), 10);
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();
        // Scrollbar is not showing after scroll finishes
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName =
        "With thumbVisibility: false, set thumbVisibility: true. The thumb should be always shown directly")]
    public void WithThumbVisibilityFalseSetThumbVisibilityTrueTheThumbShouldBeAlwaysShownDirectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        bool thumbVisibility = false;
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Theme(
                    data: new ThemeData(),
                    child: new Scaffold(
                        floatingActionButton: new FloatingActionButton(
                            child: new Icon(Icons.ThreedRotation),
                            onPressed: () =>
                            {
                                setState(() =>
                                {
                                    thumbVisibility = !thumbVisibility;
                                });
                            }),
                        body: new Scrollbar(
                            thumbVisibility: thumbVisibility,
                            controller: controller,
                            child: new SingleChildScrollView(
                                controller: controller,
                                child: new SizedBox(width: 4000.0, height: 4000.0)))));
            }));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();
        // Scrollbar is not showing after scroll finishes
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName =
        "With thumbVisibility: false, fling a scroll. While it is still scrolling, set thumbVisibility: true. "
        + "The thumb should not fade even after the scrolling stops")]
    public void WithThumbVisibilityFalseFlingAScrollWhileItIsStillScrollingSetThumbVisibilityTrueTheThumbS()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        bool thumbVisibility = false;
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Theme(
                    data: new ThemeData(),
                    child: new Scaffold(
                        floatingActionButton: new FloatingActionButton(
                            child: new Icon(Icons.ThreedRotation),
                            onPressed: () =>
                            {
                                setState(() =>
                                {
                                    thumbVisibility = !thumbVisibility;
                                });
                            }),
                        body: new Scrollbar(
                            thumbVisibility: thumbVisibility,
                            controller: controller,
                            child: new SingleChildScrollView(
                                controller: controller,
                                child: new SizedBox(width: 4000.0, height: 4000.0)))));
            }));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());
        tester.Fling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0), 10);
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.Pump();
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        // Wait for the timer delay to expire.
        tester.Pump(Ms(600)); // _kScrollbarTimeToFade
        tester.PumpAndSettle();
        // Scrollbar thumb is showing after scroll finishes and timer ends.
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName =
        "Toggling thumbVisibility while not scrolling fades the thumb in/out. This works even when you have "
        + "never scrolled at all yet")]
    public void TogglingThumbVisibilityWhileNotScrollingFadesTheThumbInOutThisWorksEvenWhenYouHaveNeverScr()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        bool thumbVisibility = true;
        Widget ViewWithScroll()
        {
            return BuildBoilerplate(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Theme(
                    data: new ThemeData(),
                    child: new Scaffold(
                        floatingActionButton: new FloatingActionButton(
                            child: new Icon(Icons.ThreedRotation),
                            onPressed: () =>
                            {
                                setState(() =>
                                {
                                    thumbVisibility = !thumbVisibility;
                                });
                            }),
                        body: new Scrollbar(
                            thumbVisibility: thumbVisibility,
                            controller: controller,
                            child: new SingleChildScrollView(
                                controller: controller,
                                child: new SizedBox(width: 4000.0, height: 4000.0)))));
            }));
        }

        tester.PumpWidget(ViewWithScroll());
        tester.PumpAndSettle();
        Finder materialScrollbar = Find.ByType<Scrollbar>();
        PaintAssert.Paints(materialScrollbar, PaintPattern.Paints.Rect());

        tester.Tap(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(materialScrollbar, PaintPattern.Paints.Rect());

        controller.Dispose();
    }

    [Fact(DisplayName = "Scrollbar respects thickness and radius")]
    public void ScrollbarRespectsThicknessAndRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget ViewWithScroll(Radius? radius = null)
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(),
                child: new Scrollbar(
                    controller: controller,
                    thickness: 20,
                    radius: radius,
                    child: new SingleChildScrollView(
                        controller: controller,
                        child: new SizedBox(width: 1600.0, height: 1200.0)))));
        }

        // Scroll a bit to cause the scrollbar thumb to be shown;
        // undo the scroll to put the thumb back at the top.
        tester.PumpWidget(ViewWithScroll());
        double scrollAmount = 10.0;
        TestGesture scrollGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            PointerDeviceKind.Touch);
        scrollGesture.MoveBy(new Offset(0.0, -scrollAmount));
        tester.Pump();
        tester.Pump(Ms(500));
        scrollGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.Pump();
        scrollGesture.Up();
        tester.Pump();

        // Long press on the scrollbar thumb and expect it to grow
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(780.0, 0.0, 800.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(780.0, 0.0),
                    p2: new Offset(780.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(780.0, 0.0, 800.0, 300.0), color: KAndroidThumbIdleColor));
        tester.PumpWidget(ViewWithScroll(radius: Radius.Circular(10)));
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromRectAndRadius(Rect.FromLTRB(780, 0.0, 800.0, 300.0), Radius.Circular(10))));

        tester.PumpAndSettle();

        controller.Dispose();
    }

    [Fact(DisplayName = "Tapping the track area pages the Scroll View")]
    public void TappingTheTrackAreaPagesTheScrollView()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Scrollbar(
                    interactive: true,
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 1000.0))))));

        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 360.0), color: KAndroidThumbIdleColor));

        // Tap on the track area below the thumb.
        tester.TapAt(new Offset(796.0, 550.0));
        tester.PumpAndSettle();

        Assert.Equal(400.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 240.0, 800.0, 600.0), color: KAndroidThumbIdleColor));

        // Tap on the track area above the thumb.
        tester.TapAt(new Offset(796.0, 50.0));
        tester.PumpAndSettle();

        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 360.0), color: KAndroidThumbIdleColor));

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Scrollbar never goes away until finger lift")]
    public void ScrollbarNeverGoesAwayUntilFingerLift()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scrollbar(child: new SingleChildScrollView(child: new SizedBox(
            width: 4000.0,
            height: 4000.0)))));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        tester.Pump();
        // Scrollbar fully showing
        tester.Pump(Ms(500));
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 3.0, 800.0, 93.0), color: KAndroidThumbIdleColor));

        tester.Pump(TimeSpan.FromSeconds(3));
        tester.Pump(TimeSpan.FromSeconds(3));
        // Still there.
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 3.0, 800.0, 93.0), color: KAndroidThumbIdleColor));

        gesture.Up();
        tester.Pump(KScrollbarTimeToFade);
        tester.Pump(KScrollbarFadeDuration * 0.5);

        // Opacity going down now.
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 3.0, 800.0, 93.0), color: new Color(0xc6bcbcbc)));
    }

    [Theory(DisplayName = "Scrollbar thumb color completes a hover animation")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void ScrollbarThumbColorCompletesAHoverAnimation(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                scrollbarTheme: new ScrollbarThemeData(thumbVisibility: WidgetStateProperty<bool?>.All(true))),
            home: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: new Color(0x80000000)));
    }

    [Fact(DisplayName = "Hover animation is not triggered by tap gestures")]
    public void HoverAnimationIsNotTriggeredByTapGestures()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Linux);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                scrollbarTheme: new ScrollbarThemeData(
                    thumbVisibility: WidgetStateProperty<bool?>.All(true),
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(
                        states => states.Contains(WidgetState.Hovered)))),
            home: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));
        tester.TapAt(new Offset(794.0, 5.0));
        tester.PumpAndSettle();

        // Tapping triggers a hover enter event. In this case, the Scrollbar should
        // be unchanged since it ignores hover events that aren't from a mouse.
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        // Now trigger hover with a mouse.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 5.0));
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(784.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(784.0, 0.0),
                    p2: new Offset(784.0, 600.0),
                    strokeWidth: 1.0,
                    color: KDefaultIdleThumbColor)
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(786.0, 0.0, 798.0, 90.0), KDefaultThumbRadius),
                    color: new Color(0x80000000)));
    }

    [Theory(DisplayName = "ScrollbarThemeData.thickness replaces hoverThickness")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void ScrollbarThemeDataThicknessReplacesHoverThickness(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                scrollbarTheme: new ScrollbarThemeData(
                    thumbVisibility: WidgetStateProperty<bool?>.ResolveWith(_ => true),
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(states =>
                    {
                        return states.Contains(WidgetState.Hovered);
                    }),
                    thickness: WidgetStateProperty<double?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Hovered))
                        {
                            return 40.0;
                        }
                        // Default thickness
                        return 8.0;
                    }))),
            home: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 5.0));
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(756.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(756.0, 0.0),
                    p2: new Offset(756.0, 600.0),
                    strokeWidth: 1.0,
                    color: KDefaultIdleThumbColor)
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(758.0, 0.0, 798.0, 90.0), KDefaultThumbRadius),
                    color: new Color(0x80000000)));
    }

    [Theory(DisplayName = "ScrollbarThemeData.trackVisibility")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void ScrollbarThemeDataTrackVisibility(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                scrollbarTheme: new ScrollbarThemeData(
                    thumbVisibility: WidgetStateProperty<bool?>.All(true),
                    trackVisibility: WidgetStateProperty<bool?>.ResolveWith(
                        states => states.Contains(WidgetState.Hovered)))),
            home: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(794.0, 5.0));
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(784.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(784.0, 0.0),
                    p2: new Offset(784.0, 600.0),
                    strokeWidth: 1.0,
                    color: KDefaultIdleThumbColor)
                .RRect(
                    rrect: RRect.FromRectAndRadius(Rect.FromLTRB(786.0, 0.0, 798.0, 90.0), KDefaultThumbRadius),
                    color: new Color(0x80000000)));
    }

    [Fact(DisplayName = "Adaptive scrollbar")]
    public void AdaptiveScrollbar()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget ViewWithScroll(TargetPlatform platform)
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(platform: platform),
                child: new Scrollbar(child: new SingleChildScrollView(child: new SizedBox(
                    width: 4000.0,
                    height: 4000.0)))));
        }

        tester.PumpWidget(ViewWithScroll(TargetPlatform.Android));
        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0));
        tester.Pump();
        // Scrollbar fully showing
        tester.Pump(Ms(500));
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        tester.PumpWidget(ViewWithScroll(TargetPlatform.IOS));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -10.0));
        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0));
        tester.Pump();
        tester.Pump(Ms(200));
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.RRect());
        PaintAssert.Paints(Find.ByType<CupertinoScrollbar>(), PaintPattern.Paints.RRect());
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Scrollbar passes controller to CupertinoScrollbar")]
    public void ScrollbarPassesControllerToCupertinoScrollbar()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        Widget ViewWithScroll(TargetPlatform? platform)
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(platform: platform),
                child: new Scrollbar(
                    controller: controller,
                    child: new SingleChildScrollView(
                        controller: controller,
                        child: new SizedBox(width: 4000.0, height: 4000.0)))));
        }

        tester.PumpWidget(ViewWithScroll(PlatformDefaults.DebugTargetPlatformOverride));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -10.0));
        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -10.0));
        tester.Pump();
        tester.Pump(Ms(200));
        PaintAssert.Paints(Find.ByType<CupertinoScrollbar>(), PaintPattern.Paints.RRect());
        CupertinoScrollbar scrollbar = tester.Widget<CupertinoScrollbar>(Find.ByType<CupertinoScrollbar>());
        Assert.NotNull(scrollbar.Controller);

        controller.Dispose();
    }

    [Theory(DisplayName = "Scrollbar doesn't show when scroll the inner scrollable widget")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ScrollbarDoesnTShowWhenScrollTheInnerScrollableWidget(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var key1 = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var key2 = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var outerKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var innerKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        var theme = ThemeData.Light;

        tester.PumpWidget(new Theme(
            data: theme,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new ScrollConfiguration(
                        behavior: new NoScrollbarBehavior(),
                        child: new Scrollbar(
                            key: key2,
                            child: new SingleChildScrollView(
                                key: outerKey,
                                child: new SizedBox(
                                    height: 1000.0,
                                    width: double.PositiveInfinity,
                                    child: new Column(children: [
                                        new Scrollbar(
                                            key: key1,
                                            child: new SizedBox(
                                                height: 300.0,
                                                width: double.PositiveInfinity,
                                                child: new SingleChildScrollView(
                                                    key: innerKey,
                                                    child: new SizedBox(
                                                        key: new ValueKey<string>("Inner scrollable"),
                                                        height: 1000.0,
                                                        width: double.PositiveInfinity))))
                                    ])))))))));

        // Drag the inner scrollable widget.
        tester.Drag(Find.ByKey(innerKey), new Offset(0.0, -25.0));
        tester.Pump();
        // Scrollbar fully showing.
        tester.Pump(Ms(500));

        switch (theme.Platform)
        {
            case TargetPlatform.Android:
                Assert.Equal(
                    2,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key2))).CountCalls("drawRect"));
                Assert.Equal(
                    0,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key2))).CountCalls("drawRRect"));
                Assert.Equal(
                    2,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key1))).CountCalls("drawRect"));
                Assert.Equal(
                    0,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key1))).CountCalls("drawRRect"));
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                Assert.Equal(
                    1,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key2))).CountCalls("drawRect"));
                Assert.Equal(
                    1,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key2))).CountCalls("drawRRect"));
                Assert.Equal(
                    1,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key1))).CountCalls("drawRect"));
                Assert.Equal(
                    1,
                    PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key1))).CountCalls("drawRRect"));
                break;
        }
    }

    [Fact(DisplayName = "Scrollbar dragging can be disabled")]
    public void ScrollbarDraggingCanBeDisabled()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Fuchsia);
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new PrimaryScrollController(
                controller: scrollController,
                child: new Scrollbar(
                    interactive: false,
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(788.0, 0.0, 800.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(788.0, 0.0),
                    p2: new Offset(788.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .RRect(
                    rrect: RRect.FromRectAndRadius(GetStartingThumbRect(isAndroid: false), KDefaultThumbRadius),
                    color: KDefaultIdleThumbColor));

        // Try to drag the thumb down.
        double scrollAmount = 10.0;
        TestGesture dragScrollbarThumbGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarThumbGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarThumbGesture.Up();
        tester.PumpAndSettle();
        // Dragging on the thumb does not change the offset.
        Assert.Equal(0.0, scrollController.Offset);

        // Drag in the track area to validate pass through to scrollable.
        TestGesture dragPassThroughTrack = tester.StartGesture(new Offset(797.0, 250.0), PointerDeviceKind.Touch);
        dragPassThroughTrack.MoveBy(new Offset(0.0, -scrollAmount));
        tester.PumpAndSettle();
        dragPassThroughTrack.Up();
        tester.PumpAndSettle();
        // The scroll view received the drag.
        Assert.Equal(scrollAmount, scrollController.Offset);

        // Tap on the track to validate the scroll view will not page.
        tester.TapAt(new Offset(797.0, 200.0));
        tester.PumpAndSettle();
        // The offset should not have changed.
        Assert.Equal(scrollAmount, scrollController.Offset);

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Scrollbar dragging is disabled by default on Android")]
    public void ScrollbarDraggingIsDisabledByDefaultOnAndroid()
    {
        using FrameworkDartTester tester = CreateTester();
        int tapCount = 0;
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(home: new PrimaryScrollController(
            controller: scrollController,
            child: new Scrollbar(
                thumbVisibility: true,
                controller: scrollController,
                child: new SingleChildScrollView(
                    dragStartBehavior: DragStartBehavior.Down,
                    child: new GestureDetector(
                        behavior: HitTestBehavior.Opaque,
                        onTap: () =>
                        {
                            tapCount += 1;
                        },
                        child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: GetStartingThumbRect(isAndroid: true), color: KAndroidThumbIdleColor));

        // Try to drag the thumb down.
        double scrollAmount = 50.0;
        tester.DragFrom(new Offset(797.0, 45.0), new Offset(0.0, scrollAmount), touchSlopY: 0.0);
        tester.PumpAndSettle();
        // Dragging on the thumb does not change the offset.
        Assert.Equal(0.0, scrollController.Offset);
        Assert.Equal(0, tapCount);

        // Try to drag up in the thumb area to validate pass through to scrollable.
        tester.DragFrom(new Offset(797.0, 45.0), new Offset(0.0, -scrollAmount));
        tester.PumpAndSettle();
        // The scroll view received the drag.
        Assert.Equal(scrollAmount, scrollController.Offset);
        Assert.Equal(0, tapCount);

        // Drag in the track area to validate pass through to scrollable.
        tester.DragFrom(new Offset(797.0, 45.0), new Offset(0.0, -scrollAmount), touchSlopY: 0.0);
        tester.PumpAndSettle();
        // The scroll view received the drag.
        Assert.Equal(scrollAmount * 2, scrollController.Offset);
        Assert.Equal(0, tapCount);

        // Tap on the thumb to validate the scroll view receives a click.
        tester.TapAt(new Offset(797.0, 45.0));
        tester.PumpAndSettle();
        Assert.Equal(1, tapCount);

        // Tap on the track to validate the scroll view will not page and receives a click.
        tester.TapAt(new Offset(797.0, 400.0));
        tester.PumpAndSettle();
        // The offset should not have changed.
        Assert.Equal(scrollAmount * 2, scrollController.Offset);
        Assert.Equal(2, tapCount);

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Simultaneous dragging and pointer scrolling does not cause a crash")]
    public void SimultaneousDraggingAndPointerScrollingDoesNotCauseACrash()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/70105
        var scrollController = new ScrollController();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new PrimaryScrollController(
                controller: scrollController,
                child: new Scrollbar(
                    interactive: true,
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: GetStartingThumbRect(isAndroid: true), color: KAndroidThumbIdleColor));

        // Drag the thumb down to scroll down.
        double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: KAndroidTrackDimensions, color: MaterialColors.Transparent)
                .Line(
                    p1: KTrackBorderPoint1,
                    p2: KTrackBorderPoint2,
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: GetStartingThumbRect(isAndroid: true), color: new Color(0x99000000)));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset > 10.0);
        double previousOffset = scrollController.Offset;
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(796.0, 0.0),
                    p2: new Offset(796.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 10.0, 800.0, 100.0), color: new Color(0x99000000)));

        // Execute a pointer scroll while dragging (drag gesture has not come up yet)
        var pointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        pointer.Hover(new Offset(798.0, 15.0));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 20.0)));
        tester.PumpAndSettle();

        // Scrolling while holding the drag on the scrollbar and still hovered over
        // the scrollbar should not have changed the scroll offset.
        Assert.Equal(new Offset(798.0, 15.0), pointer.Location);
        Assert.Equal(previousOffset, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(796.0, 0.0),
                    p2: new Offset(796.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 10.0, 800.0, 100.0), color: new Color(0x99000000)));
        // Drag is still being held, move pointer to be hovering over another area
        // of the scrollable (not over the scrollbar) and execute another pointer scroll
        pointer.Hover(tester.GetCenter(Find.ByType<SingleChildScrollView>()));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, -90.0)));
        tester.PumpAndSettle();
        // Scrolling while holding the drag on the scrollbar changed the offset
        Assert.Equal(new Offset(400.0, 300.0), pointer.Location);
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(796.0, 0.0),
                    p2: new Offset(796.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 90.0), color: new Color(0x99000000)));

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(796.0, 0.0),
                    p2: new Offset(796.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(796.0, 0.0, 800.0, 90.0), color: new Color(0xffbcbcbc)));

        scrollController.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "Scrollbar.thumbVisibility triggers assertion when multiple ScrollPositions are attached.")]
    public void ScrollbarThumbVisibilityTriggersAssertionWhenMultipleScrollPositionsAreAttached()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget GetTabContent(ScrollController? scrollController = null)
        {
            return new Scrollbar(
                thumbVisibility: true,
                controller: scrollController,
                child: ListView.Builder(
                    controller: scrollController,
                    itemCount: 200,
                    itemBuilder: (_, _) => new Text("Test")));
        }

        Widget BuildApp(string id, ScrollController? scrollController = null)
        {
            return new MaterialApp(
                key: new ValueKey<string>(id),
                home: new DefaultTabController(
                    length: 2,
                    child: new Scaffold(body: new TabBarView(children: [
                        GetTabContent(scrollController: scrollController),
                        GetTabContent(scrollController: scrollController)
                    ]))));
        }

        // Asserts when using the PrimaryScrollController.
        tester.PumpWidget(BuildApp(id: "PrimaryScrollController"));

        // Swipe to the second tab, resulting in two attached ScrollPositions during
        // the transition.
        tester.Drag(Find.Text("Test").First, new Offset(-100.0, 0.0));
        tester.Pump();

        var error = (FlutterError)tester.TakeException()!;
        Assert.Equal(
            "The PrimaryScrollController is attached to more than one ScrollPosition.\nThe Scrollbar requires "
                + "a single ScrollPosition in order to be painted.\nWhen Scrollbar.thumbVisibility is true, the "
                + "associated ScrollController must only have one ScrollPosition attached.\nIf a ScrollController "
                + "has not been provided, the PrimaryScrollController is used by default on mobile platforms for "
                + "ScrollViews with an Axis.vertical scroll direction.\nMore than one ScrollView may have tried to "
                + "use the PrimaryScrollController of the current context. ScrollView.primary can override this "
                + "behavior.",
            error.Message);

        // Asserts when using the ScrollController provided by the user.
        var scrollController = new ScrollController();
        tester.PumpWidget(BuildApp(id: "Provided ScrollController", scrollController: scrollController));

        // Swipe to the second tab, resulting in two attached ScrollPositions during
        // the transition.
        tester.Drag(Find.Text("Test").First, new Offset(-100.0, 0.0));
        tester.Pump();
        error = ((FlutterError)tester.TakeException()!);
        Assert.Equal(
            "The provided ScrollController is attached to more than one ScrollPosition.\nThe Scrollbar "
                + "requires a single ScrollPosition in order to be painted.\nWhen Scrollbar.thumbVisibility is true, "
                + "the associated ScrollController must only have one ScrollPosition attached.\nThe provided "
                + "ScrollController cannot be shared by multiple ScrollView widgets.",
            error.Message);

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Scrollbar scrollOrientation works correctly")]
    public void ScrollbarScrollOrientationWorksCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();

        Widget BuildScrollWithOrientation(ScrollbarOrientation orientation)
        {
            return BuildBoilerplate(child: new Theme(
                data: new ThemeData(platform: TargetPlatform.Android),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new Scrollbar(
                        interactive: true,
                        thumbVisibility: true,
                        scrollbarOrientation: orientation,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))))));
        }

        tester.PumpWidget(BuildScrollWithOrientation(ScrollbarOrientation.Left));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<Scrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(0.0, 0.0, 4.0, 600.0), color: MaterialColors.Transparent)
                .Line(
                    p1: new Offset(4.0, 0.0),
                    p2: new Offset(4.0, 600.0),
                    strokeWidth: 1.0,
                    color: MaterialColors.Transparent)
                .Rect(rect: Rect.FromLTRB(0.0, 0.0, 4.0, 90.0), color: KAndroidThumbIdleColor));

        scrollController.Dispose();
    }

    [Fact(DisplayName = "Scrollbar does not crash at zero area")]
    public void ScrollbarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(child: SizedBox.Shrink(child: new Scrollbar(child: new SingleChildScrollView())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Scrollbar>()));
    }

    private static readonly TimeSpan KScrollbarFadeDuration = Ms(300);

    private static readonly TimeSpan KScrollbarTimeToFade = Ms(600);

    private static readonly Color KAndroidThumbIdleColor = new(0xffbcbcbc);

    private static readonly Rect KAndroidTrackDimensions = Rect.FromLTRB(796.0, 0.0, 800.0, 600.0);

    private static readonly Radius KDefaultThumbRadius = Radius.Circular(8.0);

    private static readonly Color KDefaultIdleThumbColor = new(0x1a000000);

    private static readonly Offset KTrackBorderPoint1 = new(796.0, 0.0);

    private static readonly Offset KTrackBorderPoint2 = new(796.0, 600.0);

    private static Rect GetStartingThumbRect(bool isAndroid)
    {
        return isAndroid ? Rect.FromLTRB(796.0, 0.0, 800.0, 90.0) : Rect.FromLTRB(790.0, 0.0, 798.0, 90.0);
    }

    private static Widget BuildBoilerplate(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        EdgeInsets? padding = null)
    {
        EdgeInsets paddingValue = padding ?? EdgeInsets.Zero;
        return new Directionality(
            textDirection: textDirection,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: paddingValue),
                child: new ScrollConfiguration(behavior: new NoScrollbarBehavior(), child: child)));
    }

    private sealed class NoScrollbarBehavior : MaterialScrollBehavior
    {
        public NoScrollbarBehavior()
        {
        }

        public override Widget BuildScrollbar(BuildContext context, Widget child, ScrollableDetails details) => child;
    }
}
