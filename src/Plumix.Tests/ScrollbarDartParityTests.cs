using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/scrollbar_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollbarDartParityTests
{
    private static readonly Color KScrollbarColor = new Color(0xFF123456);

    private const double KThickness = 2.5;

    private const double KMinThumbExtent = 18.0;

    private static readonly TimeSpan KScrollbarFadeDuration = TimeSpan.FromMilliseconds(300);

    private static readonly TimeSpan KScrollbarTimeToFade = TimeSpan.FromMilliseconds(600);

    private readonly DrawRectOnceCanvas _testCanvas = new DrawRectOnceCanvas();

    private ScrollbarPainter _painter = null!;

    private Rect CaptureRect() => _testCanvas.Rects.RemoveLast();

    private RRect CaptureRRect() => _testCanvas.Rrects.RemoveLast();

    private void TearDown()
    {
        _testCanvas.Rects.Clear();
        _testCanvas.Rrects.Clear();
    }

    private static readonly IScrollMetrics DefaultMetrics = new FixedScrollMetrics(
        minScrollExtent: 0.0,
        maxScrollExtent: 0.0,
        pixels: 0.0,
        viewportDimension: 100.0,
        axisDirection: AxisDirection.Down,
        devicePixelRatio: 3.0);

    [Fact(DisplayName = "Scrollbar is not smaller than minLength with large scroll views, if minLength is small ")]
    public void ScrollbarIsNotSmallerThanMinLengthWithLargeScrollViewsIfMinLengthIsSmall()
    {
        try
        {
            const double minLen = 3.5;
            var size = new Size(600.0, 10.0);
            IScrollMetrics metrics = DefaultMetrics.CopyWith(
                maxScrollExtent: 100000.0,
                viewportDimension: size.Height);

            // When overscroll.
            _painter = BuildPainter(minLength: minLen, minOverscrollLength: minLen, scrollMetrics: metrics);

            _painter.Paint(_testCanvas, size);

            Rect rect0 = CaptureRect();
            Assert.Equal(0.0, rect0.Top);
            Assert.Equal(size.Width - KThickness, rect0.Left);
            Assert.Equal(KThickness, rect0.Width);
            Assert.True(rect0.Height >= minLen);

            // When scroll normally.
            const double newPixels = 1.0;

            _painter.Update(metrics.CopyWith(pixels: newPixels), metrics.AxisDirection);

            _painter.Paint(_testCanvas, size);

            Rect rect1 = CaptureRect();
            Assert.Equal(size.Width - KThickness, rect1.Left);
            Assert.Equal(KThickness, rect1.Width);
            Assert.True(rect1.Height >= minLen);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName =
        "When scrolling normally (no overscrolling), the size of the scrollbar stays the same, and it scrolls evenly")]
    public void WhenScrollingNormallyNoOverscrollingTheSizeOfTheScrollbarStaysTheSameAndItScroll()
    {
        try
        {
            const double viewportDimension = 23.0;
            const double maxExtent = 100.0;
            IScrollMetrics startingMetrics = DefaultMetrics.CopyWith(
                maxScrollExtent: maxExtent,
                viewportDimension: viewportDimension);
            var size = new Size(600.0, viewportDimension);
            const double minLen = 0.0;

            _painter = BuildPainter(minLength: minLen, minOverscrollLength: minLen, scrollMetrics: DefaultMetrics);

            List<IScrollMetrics> metricsList =
            [
                startingMetrics.CopyWith(pixels: 0.01),
                .. Enumerable.Range(0, (int)Math.Round((maxExtent / viewportDimension)))
                    .Select((int index) => startingMetrics.CopyWith(
                    pixels: (index + 1) * viewportDimension)).ToList().Where(metrics => !metrics.OutOfRange),
                startingMetrics.CopyWith(pixels: maxExtent - 0.01),
            ];

            double lastCoefficient = default;
            foreach (var metrics in metricsList)
            {
                _painter.Update(metrics, metrics.AxisDirection);
                _painter.Paint(_testCanvas, size);

                Rect rect = CaptureRect();
                double newCoefficient = metrics.Pixels / rect.Top;
                lastCoefficient = newCoefficient;

                Assert.True(rect.Top >= 0.0);
                Assert.True(rect.Bottom <= maxExtent);
                Assert.Equal(size.Width - KThickness, rect.Left);
                Assert.Equal(KThickness, rect.Width);
                Assert.True(PhysicsUtils.NearEqual(
                    rect.Height,
                    viewportDimension * viewportDimension / (viewportDimension + maxExtent),
                    0.001));
                Assert.True(PhysicsUtils.NearEqual(lastCoefficient, newCoefficient, 0.001));
            }
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "mainAxisMargin is respected")]
    public void MainAxisMarginIsRespected()
    {
        try
        {
            const double viewportDimension = 23.0;
            const double maxExtent = 100.0;
            IScrollMetrics startingMetrics = DefaultMetrics.CopyWith(
                maxScrollExtent: maxExtent,
                viewportDimension: viewportDimension);
            var size = new Size(600.0, viewportDimension);
            const double minLen = 0.0;

            List<double> margins = [-10.0, 1.0, viewportDimension / 2.0 - 0.01];
            foreach (double margin in margins)
            {
                _painter = BuildPainter(mainAxisMargin: margin, minLength: minLen, scrollMetrics: DefaultMetrics);

                // Overscroll to double.negativeInfinity (top).
                _painter.Update(
                    startingMetrics.CopyWith(pixels: double.NegativeInfinity),
                    startingMetrics.AxisDirection);

                _painter.Paint(_testCanvas, size);
                Assert.Equal(margin, CaptureRect().Top);

                // Overscroll to double.infinity (down).
                _painter.Update(
                    startingMetrics.CopyWith(pixels: double.PositiveInfinity),
                    startingMetrics.AxisDirection);

                _painter.Paint(_testCanvas, size);
                Assert.Equal(margin, size.Height - CaptureRect().Bottom);
            }
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "crossAxisMargin & text direction are respected")]
    public void CrossAxisMarginTextDirectionAreRespected()
    {
        try
        {
            const double viewportDimension = 23.0;
            const double maxExtent = 100.0;
            IScrollMetrics startingMetrics = DefaultMetrics.CopyWith(
                maxScrollExtent: maxExtent,
                viewportDimension: viewportDimension);
            var size = new Size(600.0, viewportDimension);
            const double margin = 4.0;

            foreach (TextDirection textDirection in Enum.GetValues<TextDirection>())
            {
                _painter = BuildPainter(
                    crossAxisMargin: margin,
                    scrollMetrics: startingMetrics,
                    textDirection: textDirection);

                foreach (AxisDirection direction in Enum.GetValues<AxisDirection>())
                {
                    _painter.Update(startingMetrics.CopyWith(axisDirection: direction), direction);

                    _painter.Paint(_testCanvas, size);
                    Rect rect = CaptureRect();

                    switch (ScrollDirectionUtils.AxisDirectionToAxis(direction))
                    {
                        case Axis.Vertical:
                        {
                            Assert.Equal(
                                textDirection switch
                                {
                                    TextDirection.Ltr => size.Width - rect.Right,
                                    TextDirection.Rtl => rect.Left,
                                },
                                margin);
                            break;
                        }
                        case Axis.Horizontal:
                        {
                            Assert.Equal(size.Height - rect.Bottom, margin);
                            break;
                        }
                    }
                }
            }
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "scrollbarOrientation are respected")]
    public void ScrollbarOrientationAreRespected()
    {
        try
        {
            const double viewportDimension = 23.0;
            const double maxExtent = 100.0;
            IScrollMetrics startingMetrics = DefaultMetrics.CopyWith(
                maxScrollExtent: maxExtent,
                viewportDimension: viewportDimension);
            var size = new Size(600.0, viewportDimension);

            foreach (ScrollbarOrientation scrollbarOrientation in Enum.GetValues<ScrollbarOrientation>())
            {
                AxisDirection axisDirection = default;
                if (scrollbarOrientation == ScrollbarOrientation.Left
                    || scrollbarOrientation == ScrollbarOrientation.Right)
                {
                    axisDirection = AxisDirection.Down;
                }
                else
                {
                    axisDirection = AxisDirection.Right;
                }

                _painter = BuildPainter(scrollMetrics: startingMetrics, scrollbarOrientation: scrollbarOrientation);

                _painter.Update(startingMetrics.CopyWith(axisDirection: axisDirection), axisDirection);

                _painter.Paint(_testCanvas, size);
                Rect rect = CaptureRect();

                switch (scrollbarOrientation)
                {
                    case ScrollbarOrientation.Left:
                    {
                        Assert.Equal(0.0, rect.Left);
                        Assert.Equal(0.0, rect.Top);
                        Assert.Equal(KThickness, rect.Right);
                        Assert.Equal(KMinThumbExtent, rect.Bottom);
                        break;
                    }
                    case ScrollbarOrientation.Right:
                    {
                        Assert.Equal(600.0 - KThickness, rect.Left);
                        Assert.Equal(0.0, rect.Top);
                        Assert.Equal(600.0, rect.Right);
                        Assert.Equal(KMinThumbExtent, rect.Bottom);
                        break;
                    }
                    case ScrollbarOrientation.Top:
                    {
                        Assert.Equal(0.0, rect.Left);
                        Assert.Equal(0.0, rect.Top);
                        Assert.Equal(KMinThumbExtent, rect.Right);
                        Assert.Equal(KThickness, rect.Bottom);
                        break;
                    }
                    case ScrollbarOrientation.Bottom:
                    {
                        Assert.Equal(0.0, rect.Left);
                        Assert.Equal(23.0 - KThickness, rect.Top);
                        Assert.Equal(KMinThumbExtent, rect.Right);
                        Assert.Equal(23.0, rect.Bottom);
                        break;
                    }
                }
            }
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "scrollbarOrientation default values are correct")]
    public void ScrollbarOrientationDefaultValuesAreCorrect()
    {
        try
        {
            const double viewportDimension = 23.0;
            const double maxExtent = 100.0;
            IScrollMetrics startingMetrics = DefaultMetrics.CopyWith(
                maxScrollExtent: maxExtent,
                viewportDimension: viewportDimension);
            var size = new Size(600.0, viewportDimension);
            Rect rect = default;

            // Vertical scroll with TextDirection.ltr
            _painter = BuildPainter(scrollMetrics: startingMetrics);
            _painter.Update(startingMetrics.CopyWith(axisDirection: AxisDirection.Down), AxisDirection.Down);
            _painter.Paint(_testCanvas, size);
            rect = CaptureRect();
            Assert.Equal(600.0 - KThickness, rect.Left);
            Assert.Equal(0.0, rect.Top);
            Assert.Equal(600.0, rect.Right);
            Assert.Equal(KMinThumbExtent, rect.Bottom);

            // Vertical scroll with TextDirection.rtl
            _painter = BuildPainter(scrollMetrics: startingMetrics, textDirection: TextDirection.Rtl);
            _painter.Update(startingMetrics.CopyWith(axisDirection: AxisDirection.Down), AxisDirection.Down);
            _painter.Paint(_testCanvas, size);
            rect = CaptureRect();
            Assert.Equal(0.0, rect.Left);
            Assert.Equal(0.0, rect.Top);
            Assert.Equal(KThickness, rect.Right);
            Assert.Equal(KMinThumbExtent, rect.Bottom);

            // Horizontal scroll
            _painter = BuildPainter(scrollMetrics: startingMetrics);
            _painter.Update(startingMetrics.CopyWith(axisDirection: AxisDirection.Right), AxisDirection.Right);
            _painter.Paint(_testCanvas, size);
            rect = CaptureRect();
            Assert.Equal(0.0, rect.Left);
            Assert.Equal(23.0 - KThickness, rect.Top);
            Assert.Equal(KMinThumbExtent, rect.Right);
            Assert.Equal(23.0, rect.Bottom);
        }
        finally
        {
            TearDown();
        }
    }

    private static readonly EdgeInsets Padding = EdgeInsets.FromLTRB(1.0, 2.0, 3.0, 4.0);

    private Size _size = new Size(60.0, 80.0);

    private static readonly IScrollMetrics Metrics = DefaultMetrics.CopyWith(
        minScrollExtent: -100.0,
        maxScrollExtent: 240.0,
        axisDirection: AxisDirection.Down);

    private readonly ScrollbarPainter _paddingWorksForAllScrollDirectionsPainter = BuildPainter(
        padding: Padding,
        scrollMetrics: Metrics);

    [Fact(DisplayName = "Padding works for all scroll directions down")]
    public void PaddingWorksForAllScrollDirectionsDown()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(viewportDimension: _size.Height, pixels: double.NegativeInfinity),
            AxisDirection.Down);

        // Top overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect0 = CaptureRect();
        Assert.Equal(Padding.Top, rect0.Top);
        Assert.Equal(Padding.Right, _size.Width - rect0.Right);

        // Bottom overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(viewportDimension: _size.Height, pixels: double.PositiveInfinity),
            AxisDirection.Down);

        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect1 = CaptureRect();
        Assert.Equal(Padding.Bottom, _size.Height - rect1.Bottom);
        Assert.Equal(Padding.Right, _size.Width - rect1.Right);
    }

    [Fact(DisplayName = "Padding works for all scroll directions up")]
    public void PaddingWorksForAllScrollDirectionsUp()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(
                viewportDimension: _size.Height,
                pixels: double.PositiveInfinity,
                axisDirection: AxisDirection.Up),
            AxisDirection.Up);

        // Top overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect0 = CaptureRect();
        Assert.Equal(Padding.Top, rect0.Top);
        Assert.Equal(Padding.Right, _size.Width - rect0.Right);

        // Bottom overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(
                viewportDimension: _size.Height,
                pixels: double.NegativeInfinity,
                axisDirection: AxisDirection.Up),
            AxisDirection.Up);

        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect1 = CaptureRect();
        Assert.Equal(Padding.Bottom, _size.Height - rect1.Bottom);
        Assert.Equal(Padding.Right, _size.Width - rect1.Right);
    }

    [Fact(DisplayName = "Padding works for all scroll directions left")]
    public void PaddingWorksForAllScrollDirectionsLeft()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(
                viewportDimension: _size.Width,
                pixels: double.NegativeInfinity,
                axisDirection: AxisDirection.Left),
            AxisDirection.Left);

        // Right overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect0 = CaptureRect();
        Assert.Equal(Padding.Bottom, _size.Height - rect0.Bottom);
        Assert.Equal(Padding.Right, _size.Width - rect0.Right);

        // Left overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(
                viewportDimension: _size.Width,
                pixels: double.PositiveInfinity,
                axisDirection: AxisDirection.Left),
            AxisDirection.Left);

        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect1 = CaptureRect();
        Assert.Equal(Padding.Bottom, _size.Height - rect1.Bottom);
        Assert.Equal(Padding.Left, rect1.Left);
    }

    [Fact(DisplayName = "Padding works for all scroll directions right")]
    public void PaddingWorksForAllScrollDirectionsRight()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(
                viewportDimension: _size.Width,
                pixels: double.PositiveInfinity,
                axisDirection: AxisDirection.Right),
            AxisDirection.Right);

        // Right overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect0 = CaptureRect();
        Assert.Equal(Padding.Bottom, _size.Height - rect0.Bottom);
        Assert.Equal(Padding.Right, _size.Width - rect0.Right);

        // Left overscroll.
        _paddingWorksForAllScrollDirectionsPainter.Update(
            Metrics.CopyWith(
                viewportDimension: _size.Width,
                pixels: double.NegativeInfinity,
                axisDirection: AxisDirection.Right),
            AxisDirection.Right);

        _paddingWorksForAllScrollDirectionsPainter.Paint(_testCanvas, _size);
        Rect rect1 = CaptureRect();
        Assert.Equal(Padding.Bottom, _size.Height - rect1.Bottom);
        Assert.Equal(Padding.Left, rect1.Left);
    }

    [Fact(DisplayName = "thumb resizes gradually on overscroll")]
    public void ThumbResizesGraduallyOnOverscroll()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var padding = EdgeInsets.FromLTRB(1.0, 2.0, 3.0, 4.0);
        var size = new Size(60.0, 300.0);
        double scrollExtent = size.Height * 10.0;
        IScrollMetrics metrics = DefaultMetrics.CopyWith(
            minScrollExtent: 0.0,
            maxScrollExtent: scrollExtent,
            axisDirection: AxisDirection.Down,
            viewportDimension: size.Height);

        const double minOverscrollLength = 8.0;
        ScrollbarPainter painter = BuildPainter(
            padding: padding,
            scrollMetrics: metrics,
            minLength: 36.0,
            minOverscrollLength: 8.0);

        // No overscroll gives a full sized thumb.
        painter.Update(metrics.CopyWith(pixels: 0.0), AxisDirection.Down);
        painter.Paint(_testCanvas, size);
        double fullThumbExtent = CaptureRect().Height;
        Assert.True(fullThumbExtent > KMinThumbExtent);

        // Scrolling to the middle also gives a full sized thumb.
        painter.Update(metrics.CopyWith(pixels: scrollExtent / 2.0), AxisDirection.Down);
        painter.Paint(_testCanvas, size);
        Assert.Equal(fullThumbExtent, CaptureRect().Height, 1e-6);

        // Scrolling just to the very end also gives a full sized thumb.
        painter.Update(metrics.CopyWith(pixels: scrollExtent), AxisDirection.Down);
        painter.Paint(_testCanvas, size);
        Assert.Equal(fullThumbExtent, CaptureRect().Height, 1e-6);

        // Scrolling just past the end shrinks the thumb slightly.
        painter.Update(metrics.CopyWith(pixels: scrollExtent * 1.001), AxisDirection.Down);
        painter.Paint(_testCanvas, size);
        Assert.Equal(fullThumbExtent, CaptureRect().Height, 2.0);

        // Scrolling way past the end shrinks the thumb to minimum.
        painter.Update(metrics.CopyWith(pixels: double.PositiveInfinity), AxisDirection.Down);
        painter.Paint(_testCanvas, size);
        Assert.Equal(minOverscrollLength, CaptureRect().Height);
    }

    [Fact(DisplayName = "should scroll towards the right direction")]
    public void ShouldScrollTowardsTheRightDirection()
    {
        try
        {
            var size = new Size(60.0, 80.0);
            const double maxScrollExtent = 240.0;
            const double minScrollExtent = -100.0;
            IScrollMetrics startingMetrics = DefaultMetrics.CopyWith(
                minScrollExtent: minScrollExtent,
                maxScrollExtent: maxScrollExtent,
                axisDirection: AxisDirection.Down,
                viewportDimension: size.Height);

            foreach (double minLength in (double[])[KMinThumbExtent, double.PositiveInfinity])
            {
                // Disregard `minLength` and `minOverscrollLength` to keep
                // scroll direction correct, if needed
                _painter = BuildPainter(
                    minLength: minLength,
                    minOverscrollLength: minLength,
                    scrollMetrics: startingMetrics);

                IEnumerable<IScrollMetrics> metricsList =
                    Enumerable.Range(0, 9999).Select((int index) => startingMetrics.CopyWith(
                    pixels: minScrollExtent + index * size.Height / 3.0)).TakeWhile(metrics => !metrics.OutOfRange);

                Rect? previousRect = null;

                foreach (var metrics in metricsList)
                {
                    _painter.Update(metrics, metrics.AxisDirection);
                    _painter.Paint(_testCanvas, size);
                    Rect rect = CaptureRect();
                    if (previousRect != null)
                    {
                        if (rect.Height == size.Height)
                        {
                            // Size of the scrollbar is too large for the view port
                            Assert.True(previousRect.Value.Top <= rect.Top);
                            Assert.True(previousRect.Value.Bottom <= rect.Bottom);
                        }
                        else
                        {
                            // The scrollbar can fit in the view port.
                            Assert.True(previousRect.Value.Top < rect.Top);
                            Assert.True(previousRect.Value.Bottom < rect.Bottom);
                        }
                    }

                    previousRect = rect;
                }
            }
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "trackRadius and radius is respected")]
    public void TrackRadiusAndRadiusIsRespected()
    {
        try
        {
            const double minLen = 3.5;
            var size = new Size(600.0, 10.0);
            IScrollMetrics metrics = DefaultMetrics.CopyWith(
                maxScrollExtent: 100000.0,
                viewportDimension: size.Height);

            _painter = BuildPainter(
                trackRadius: Radius.Circular(2.0),
                radius: Radius.Circular(3.0),
                minLength: minLen,
                minOverscrollLength: minLen,
                scrollMetrics: metrics);

            _painter.Paint(_testCanvas, size);

            RRect thumbRRect = CaptureRRect();
            // thumb
            Assert.Equal(Radius.Circular(3.0), thumbRRect.BlRadius);
            Assert.Equal(Radius.Circular(3.0), thumbRRect.BrRadius);
            Assert.Equal(Radius.Circular(3.0), thumbRRect.TlRadius);
            Assert.Equal(Radius.Circular(3.0), thumbRRect.TrRadius);

            RRect trackRRect = CaptureRRect();
            // track
            Assert.Equal(Radius.Circular(2.0), trackRRect.BlRadius);
            Assert.Equal(Radius.Circular(2.0), trackRRect.BrRadius);
            Assert.Equal(Radius.Circular(2.0), trackRRect.TlRadius);
            Assert.Equal(Radius.Circular(2.0), trackRRect.TrRadius);
        }
        finally
        {
            TearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "ScrollbarPainter asserts if no TextDirection has been provided")]
    public void ScrollbarPainterAssertsIfNoTextDirectionHasBeenProvided()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var painter = new ScrollbarPainter(
            color: KScrollbarColor,
            fadeoutOpacityAnimation: AnimationConstants.KAlwaysCompleteAnimation);
        var size = new Size(60.0, 80.0);
        IScrollMetrics scrollMetrics = DefaultMetrics.CopyWith(
            maxScrollExtent: 100000.0,
            viewportDimension: size.Height);
        painter.Update(scrollMetrics, scrollMetrics.AxisDirection);
        // Try to paint the scrollbar
        try
        {
            painter.Paint(_testCanvas, size);
        }
        catch (AssertionError error)
        {
            Assert.Equal("A TextDirection must be provided before a Scrollbar can be painted.", error.Message);
        }
    }

    [Fact(DisplayName = "Tapping the track area pages the Scroll View")]
    public void TappingTheTrackAreaPagesTheScrollView()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 1000.0))))));

        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 360.0), color: new Color(0x66BCBCBC)));

        // Tap on the track area below the thumb.
        tester.TapAt(new Offset(796.0, 550.0));
        tester.PumpAndSettle();

        Assert.Equal(400.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 240.0, 800.0, 600.0), color: new Color(0x66BCBCBC)));

        // Tap on the track area above the thumb.
        tester.TapAt(new Offset(796.0, 50.0));
        tester.PumpAndSettle();

        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 360.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "Scrollbar never goes away until finger lift")]
    public void ScrollbarNeverGoesAwayUntilFingerLift()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(child: new SingleChildScrollView(child: new SizedBox(
                    width: 4000.0,
                    height: 4000.0))))));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        tester.Pump();
        // Scrollbar fully showing
        tester.Pump(TimeSpan.FromMilliseconds(500));
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x66BCBCBC)));

        tester.Pump(TimeSpan.FromSeconds(3));
        tester.Pump(TimeSpan.FromSeconds(3));
        // Still there.
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x66BCBCBC)));

        gesture.Up();
        tester.Pump(KScrollbarTimeToFade);
        tester.Pump(KScrollbarFadeDuration * 0.5);

        // Opacity going down now.
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x4fbcbcbc)));
    }

    [Fact(DisplayName = "Scrollbar does not fade away while hovering")]
    public void ScrollbarDoesNotFadeAwayWhileHovering()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(child: new SingleChildScrollView(child: new SizedBox(
                    width: 4000.0,
                    height: 4000.0))))));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        tester.Pump();
        // Scrollbar fully showing
        tester.Pump(TimeSpan.FromMilliseconds(500));
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x66BCBCBC)));

        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Hover over the thumb to prevent the scrollbar from fading out.
        testPointer.Hover(new Offset(790.0, 5.0));
        gesture.Up();
        tester.Pump(TimeSpan.FromSeconds(3));

        // Still there.
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "Scrollbar will fade back in when hovering over known track area")]
    public void ScrollbarWillFadeBackInWhenHoveringOverKnownTrackArea()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(child: new SingleChildScrollView(child: new SizedBox(
                    width: 4000.0,
                    height: 4000.0))))));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        tester.Pump();
        // Scrollbar fully showing
        tester.Pump(TimeSpan.FromMilliseconds(500));
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x66BCBCBC)));
        gesture.Up();
        tester.Pump(KScrollbarTimeToFade);
        tester.Pump(KScrollbarFadeDuration * 0.5);

        // Scrollbar is fading out
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x4fbcbcbc)));

        // Hover over scrollbar with mouse to bring opacity back up
        TestGesture mouseGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        mouseGesture.AddPointer();
        tester.AddTearDown(() => mouseGesture.RemovePointer());
        mouseGesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();
        // Scrollbar should be visible
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 3.0, 800.0, 93.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "Scrollbar will show on hover without needing to scroll first for metrics")]
    public void ScrollbarWillShowOnHoverWithoutNeedingToScrollFirstForMetrics()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(child: new SingleChildScrollView(child: new SizedBox(
                    width: 4000.0,
                    height: 4000.0))))));
        tester.Pump();

        // Hover over scrollbar with mouse. Even though we have not scrolled, the
        // ScrollMetricsNotification will have informed the Scrollbar's hit testing.
        TestGesture mouseGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        mouseGesture.AddPointer();
        tester.AddTearDown(() => mouseGesture.RemovePointer());
        mouseGesture.MoveTo(new Offset(794.0, 5.0));
        tester.PumpAndSettle();
        // Scrollbar should have appeared in response to hover event.
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "Scrollbar thumb can be dragged")]
    public void ScrollbarThumbCanBeDragged()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        // Drag the thumb down to scroll down.
        const double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // The view has scrolled more than it would have by a swipe gesture of the
        // same distance.
        Assert.True(scrollController.Offset > scrollAmount * 2.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 10.0, 800.0, 100.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "Scrollbar thumb cannot be dragged into overscroll if the physics do not allow")]
    public void ScrollbarThumbCannotBeDraggedIntoOverscrollIfThePhysicsDoNotAllow()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        // Try to drag the thumb into overscroll.
        const double scrollAmount = -10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        // The physics should not have allowed us to enter overscroll.
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));
    }

    [Theory(DisplayName = "Scrollbar thumb cannot be dragged into overscroll if the platform does not allow it")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void ScrollbarThumbCannotBeDraggedIntoOverscrollIfThePlatformDoesNotAllowIt(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(
                        scrollbars: false,
                        physics: new AlwaysScrollableScrollPhysics()),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new SingleChildScrollView(
                                primary: true,
                                child: new SizedBox(width: 4000.0, height: 4000.0))))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        // Try to drag the thumb into overscroll.
        const double scrollAmount = -10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        // The platform drag handling should not have allowed us to enter overscroll.
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
    }

    [Theory(DisplayName = "Scrollbar thumb can be dragged into overscroll if the platform allows it")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void ScrollbarThumbCanBeDraggedIntoOverscrollIfThePlatformAllowsIt(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(
                        scrollbars: false,
                        physics: new AlwaysScrollableScrollPhysics()),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        // Try to drag the thumb into overscroll.
        const double scrollAmount = -10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        // The platform drag handling should have allowed us to enter overscroll.
        Assert.True(scrollController.Offset < -66.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 80.0), color: new Color(0x66BCBCBC)));

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "RawScrollbar doesn't show when scroll the inner scrollable widget")]
    public void RawScrollbarDoesntShowWhenScrollTheInnerScrollableWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var key1 = new LabeledGlobalKey<State>(null);
        var key2 = new LabeledGlobalKey<State>(null);
        var outerKey = new LabeledGlobalKey<State>(null);
        var innerKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    key: key2,
                    thumbColor: new Color(0x11111111),
                    child: new SingleChildScrollView(
                        key: outerKey,
                        child: new SizedBox(
                            height: 1000.0,
                            width: double.PositiveInfinity,
                            child: new Column(
                                children:
                                [
                                    new RawScrollbar(
                                        key: key1,
                                        thumbColor: new Color(0x22222222),
                                        child: new SizedBox(
                                            height: 300.0,
                                            width: double.PositiveInfinity,
                                            child: new SingleChildScrollView(
                                                key: innerKey,
                                                child: new SizedBox(
                                                    key: new ValueKey<string>("Inner scrollable"),
                                                    height: 1000.0,
                                                    width: double.PositiveInfinity)))),
                                ])))))));

        // Drag the inner scrollable widget.
        tester.Drag(Find.ByKey(innerKey), new Offset(0.0, -25.0));
        tester.Pump();
        // Scrollbar fully showing.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(
            2,
            PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key2))).CountCalls("drawRect"));

        Assert.Equal(
            2,
            PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(key1))).CountCalls("drawRect"));
    }

    [Fact(DisplayName = "Scrollbar hit test area adjusts for PointerDeviceKind")]
    public void ScrollbarHitTestAreaAdjustsForPointerDeviceKind()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        // Drag the scrollbar just outside of the painted thumb with touch input.
        // The hit test area is padded to meet the minimum interactive size.
        const double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(790.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        // The scrollbar moved by scrollAmount, and the scrollOffset moved forward.
        Assert.True(scrollController.Offset > 0.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 10.0, 800.0, 100.0), color: new Color(0x66BCBCBC)));

        // Move back to reset.
        dragScrollbarGesture.MoveBy(new Offset(0.0, -scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));

        // The same should not be possible with a mouse since it is more precise,
        // the padding it not necessary.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.Down(new Offset(790.0, 45.0));
        tester.Pump();
        gesture.MoveTo(new Offset(790.0, 55.0));
        gesture.Up();
        tester.PumpAndSettle();
        // The scrollbar/scrollable should not have moved.
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "hit test")]
    public void HitTest()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/99324
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        bool onTap = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        trackVisibility: true,
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new GestureDetector(
                            onTap: () => onTap = true,
                            child: SizedBox.Square(
                                dimension: 4000.0,
                                child: new ColoredBox(color: new Color(0x00000000))))))))));
        tester.PumpAndSettle();
        Assert.False(onTap);

        // Tap on track area.
        tester.TapAt(new Offset(795.0, 550.0));
        tester.PumpAndSettle();
        Assert.False(onTap);

        // Tap on thumb area.
        tester.TapAt(new Offset(795.0, 10.0));
        tester.PumpAndSettle();
        Assert.False(onTap);

        // Tap on content area.
        tester.TapAt(new Offset(400.0, 300.0));
        tester.PumpAndSettle();
        Assert.True(onTap);
    }

    [DebugOnlyFact(DisplayName = "RawScrollbar.thumbVisibility asserts that a ScrollPosition is attached")]
    public void RawScrollbarThumbVisibilityAssertsThatAScrollPositionIsAttached()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        FlutterExceptionHandler? handler = FlutterError.OnError;
        FlutterErrorDetails? error = null;
        FlutterError.OnError = details => error = details;
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    thumbVisibility: true,
                    controller: controller,
                    thumbColor: new Color(0x11111111),
                    child: new SingleChildScrollView(child: new SizedBox(height: 1000.0, width: 50.0))))));
        tester.PumpAndSettle();

        Assert.NotNull(error);
        var exception = (AssertionError)error!.Exception;
        Assert.Contains("The Scrollbar's ScrollController has no ScrollPosition attached.", exception.Message);

        FlutterError.OnError = handler;
    }

    [DebugOnlyFact(DisplayName = "RawScrollbar.thumbVisibility asserts that a ScrollPosition is attached")]
    public void RawScrollbarThumbVisibilityAssertsThatAScrollPositionIsAttached2()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        FlutterExceptionHandler? handler = FlutterError.OnError;
        FlutterErrorDetails? error = null;
        FlutterError.OnError = details => error = details;
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    thumbVisibility: true,
                    controller: controller,
                    thumbColor: new Color(0x11111111),
                    child: new SingleChildScrollView(child: new SizedBox(height: 1000.0, width: 50.0))))));
        tester.PumpAndSettle();

        Assert.NotNull(error);
        var exception = (AssertionError)error!.Exception;
        Assert.Contains("The Scrollbar's ScrollController has no ScrollPosition attached.", exception.Message);

        FlutterError.OnError = handler;
    }

    [DebugOnlyFact(DisplayName = "Interactive scrollbars should have a valid scroll controller")]
    public void InteractiveScrollbarsShouldHaveAValidScrollController()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var primaryScrollController = new ScrollController();
        tester.AddTearDown(primaryScrollController.Dispose);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: primaryScrollController,
                    child: new RawScrollbar(child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(height: 1000.0, width: 1000.0)))))));

        tester.PumpAndSettle();

        var exception = (AssertionError?)tester.TakeException()!;
        // The scrollbar is not visible and cannot be interacted with, so no assertion.
        Assert.Null(exception);
        // Scroll to trigger the scrollbar to come into view.
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<SingleChildScrollView>()),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        exception = (AssertionError)tester.TakeException()!;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Equal(
            "The Scrollbar's ScrollController has no ScrollPosition attached.\n"
                + "A Scrollbar cannot be painted without a ScrollPosition.\n"
                + "The Scrollbar attempted to use the PrimaryScrollController. This ScrollController should be "
                + "associated with the ScrollView that the Scrollbar is being applied to.\n"
                + "If a ScrollController has not been provided, the PrimaryScrollController is used by default on "
                + "mobile platforms for ScrollViews with an Axis.vertical scroll direction.\n"
                + "To use the PrimaryScrollController explicitly, set ScrollView.primary to true on the Scrollable "
                + "widget.",
            exception.Message);
    }

    [DebugOnlyFact(DisplayName = "Scrollbars assert on multiple scroll positions")]
    public void ScrollbarsAssertOnMultipleScrollPositions()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new Row(
                        children:
                        [
                            new RawScrollbar(
                                controller: scrollController,
                                child: new SingleChildScrollView(child: new SizedBox(width: 10.0, height: 4000.0))),
                            new RawScrollbar(
                                controller: scrollController,
                                child: new SingleChildScrollView(child: new SizedBox(width: 10.0, height: 4000.0))),
                        ])))));
        tester.PumpAndSettle();

        var exception = (AssertionError?)tester.TakeException()!;
        // The scrollbar is not visible and cannot be interacted with, so no assertion.
        Assert.Null(exception);
        // Scroll to trigger the scrollbar to come into view.
        Finder scrollViews = Find.ByType<SingleChildScrollView>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(scrollViews.First), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -20.0));
        exception = (AssertionError)tester.TakeException()!;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Equal(
            "The provided ScrollController is attached to more than one ScrollPosition.\n"
                + "The Scrollbar requires a single ScrollPosition in order to be painted.\n"
                + "When the scrollbar is interactive, the associated ScrollController must only have one "
                + "ScrollPosition attached.\n"
                + "The provided ScrollController cannot be shared by multiple ScrollView widgets.",
            exception.Message);
    }

    [Fact(DisplayName = "Simultaneous dragging and pointer scrolling does not cause a crash")]
    public void SimultaneousDraggingAndPointerScrollingDoesNotCauseACrash()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/70105
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66bcbcbc)));

        // Drag the thumb down to scroll down.
        const double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66bcbcbc)));

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset > 10.0);
        double previousOffset = scrollController.Offset;
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(794.0, 10.0, 800.0, 100.0), color: new Color(0x66bcbcbc)));

        // Execute a pointer scroll while dragging (drag gesture has not come up yet)
        var pointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        pointer.Hover(new Offset(798.0, 15.0));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 20.0)));
        tester.PumpAndSettle();

        if (!false)
        {
            // Scrolling while holding the drag on the scrollbar and still hovered over
            // the scrollbar should not have changed the scroll offset.
            Assert.Equal(new Offset(798.0, 15.0), pointer.Location);
            Assert.Equal(previousOffset, scrollController.Offset);
            PaintAssert.Paints(
                Find.ByType<RawScrollbar>(),
                PaintPattern.Paints
                    .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                    .Line(
                        p1: new Offset(794.0, 0.0),
                        p2: new Offset(794.0, 600.0),
                        strokeWidth: 1.0,
                        color: new Color(0x00000000))
                    .Rect(rect: Rect.FromLTRB(794.0, 10.0, 800.0, 100.0), color: new Color(0x66bcbcbc)));
        }
        else
        {
            Assert.Equal(new Offset(798.0, 15.0), pointer.Location);
            Assert.Equal(previousOffset + 20.0, scrollController.Offset);
        }

        // Drag is still being held, move pointer to be hovering over another area
        // of the scrollable (not over the scrollbar) and execute another pointer scroll
        pointer.Hover(tester.GetCenter(Find.ByType<SingleChildScrollView>()));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, -90.0)));
        tester.PumpAndSettle();
        // Scrolling while holding the drag on the scrollbar changed the offset
        Assert.Equal(new Offset(400.0, 300.0), pointer.Location);
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66bcbcbc)));

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x00000000))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x00000000))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66bcbcbc)));
    }

    [Fact(DisplayName = "Scrollbar thumb can be dragged in reverse")]
    public void ScrollbarThumbCanBeDraggedInReverse()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(
                            reverse: true,
                            child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 510.0, 800.0, 600.0), color: new Color(0x66BCBCBC)));

        // Drag the thumb up to scroll up.
        const double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(
            new Offset(797.0, 550.0),
            kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, -scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // The view has scrolled more than it would have by a swipe gesture of the
        // same distance.
        Assert.True(scrollController.Offset > scrollAmount * 2.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 500.0, 800.0, 590.0), color: new Color(0x66BCBCBC)));
    }

    [DebugOnlyFact(DisplayName = "ScrollbarPainter asserts if scrollbarOrientation is used with wrong axisDirection")]
    public void ScrollbarPainterAssertsIfScrollbarOrientationIsUsedWithWrongAxisDirection()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var painter = new ScrollbarPainter(
            color: KScrollbarColor,
            fadeoutOpacityAnimation: AnimationConstants.KAlwaysCompleteAnimation,
            textDirection: TextDirection.Ltr,
            scrollbarOrientation: ScrollbarOrientation.Left);
        var size = new Size(60.0, 80.0);
        IScrollMetrics scrollMetrics = DefaultMetrics.CopyWith(
            maxScrollExtent: 100.0,
            viewportDimension: size.Height,
            axisDirection: AxisDirection.Right);
        painter.Update(scrollMetrics, scrollMetrics.AxisDirection);

        Assert.ThrowsAny<AssertionError>(() => painter.Paint(_testCanvas, size));
    }

    [Fact(DisplayName = "RawScrollbar mainAxisMargin property works properly")]
    public void RawScrollbarMainAxisMarginPropertyWorksProperly()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    mainAxisMargin: 10.0,
                    thumbVisibility: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 1000.0))))));

        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 10.0, 800.0, 358.0)));
    }

    [Fact(DisplayName = "shape property of RawScrollbar can draw a BeveledRectangleBorder")]
    public void ShapePropertyOfRawScrollbarCanDrawABeveledRectangleBorder()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0))),
                    controller: scrollController,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(height: 1000.0))))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Path(
                    includes: [new Offset(797.0, 0.0), new Offset(797.0, 18.0)],
                    excludes: [new Offset(796.0, 0.0), new Offset(798.0, 0.0)]));
    }

    [Fact(DisplayName = "minThumbLength property of RawScrollbar is respected")]
    public void MinThumbLengthPropertyOfRawScrollbarIsRespected()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    controller: scrollController,
                    minThumbLength: 21.0,
                    minOverscrollLength: 8.0,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 50000.0))))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 21.0)));
    }

    [Fact(DisplayName = "shape property of RawScrollbar can draw a CircleBorder")]
    public void ShapePropertyOfRawScrollbarCanDrawACircleBorder()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    shape: new CircleBorder(side: new BorderSide(width: 2.0)),
                    thickness: 36.0,
                    controller: scrollController,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(height: 1000.0, width: 1000.0))))));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Circle(x: 782.0, y: 180.0, radius: 18.0, style: PaintingStyle.Fill)
                .Circle(x: 782.0, y: 180.0, radius: 17.0, style: PaintingStyle.Stroke, strokeWidth: 2.0));
    }

    [Fact(DisplayName = "crossAxisMargin property of RawScrollbar is respected")]
    public void CrossAxisMarginPropertyOfRawScrollbarIsRespected()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    controller: scrollController,
                    crossAxisMargin: 30.0,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 1000.0))))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(734.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(764.0, 0.0, 770.0, 360.0)));
    }

    [Fact(DisplayName = "shape property of RawScrollbar can draw a RoundedRectangleBorder")]
    public void ShapePropertyOfRawScrollbarCanDrawARoundedRectangleBorder()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    thickness: 20.0,
                    shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Only(topLeft: Radius.Circular(8.0))),
                    controller: scrollController,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(height: 1000.0, width: 1000.0))))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(780.0, 0.0, 800.0, 600.0))
                .RRect(rrect: RRect.FromRectAndCorners(
                    Rect.FromLTRB(780.0, 0.0, 800.0, 360.0),
                    topLeft: Radius.Circular(8.0))));
    }

    [Fact(DisplayName = "minOverscrollLength property of RawScrollbar is respected")]
    public void MinOverscrollLengthPropertyOfRawScrollbarIsRespected()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    controller: scrollController,
                    thumbVisibility: true,
                    minOverscrollLength: 8.0,
                    minThumbLength: 36.0,
                    child: new SingleChildScrollView(
                        physics: new BouncingScrollPhysics(),
                        controller: scrollController,
                        child: new SizedBox(height: 10000.0))))));
        tester.PumpAndSettle();
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<RawScrollbar>()),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 1000.0));
        tester.Pump();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 8.0)));
    }

    [Fact(DisplayName = "not passing any shape or radius to RawScrollbar will draw the usual rectangular thumb")]
    public void NotPassingAnyShapeOrRadiusToRawScrollbarWillDrawTheUsualRectangularThumb()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    controller: scrollController,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(height: 1000.0))))));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 360.0)));
    }

    [Fact(DisplayName = "The bar can show or hide when the viewport size change")]
    public void TheBarCanShowOrHideWhenTheViewportSizeChange()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        Widget BuildFrame(double height)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        controller: scrollController,
                        thumbVisibility: true,
                        child: new SingleChildScrollView(
                            controller: scrollController,
                            child: new SizedBox(width: double.PositiveInfinity, height: height)))));
        }

        tester.PumpWidget(BuildFrame(600.0));
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect());
        // Not shown.
        tester.PumpWidget(BuildFrame(600.1));
        tester.PumpAndSettle();
        PaintAssert.Paints(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect());
        // Show the bar.
        tester.PumpWidget(BuildFrame(600.0));
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect());
    }

    [Fact(DisplayName = "The bar can show or hide when the view size change")]
    public void TheBarCanShowOrHideWhenTheViewSizeChange()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        tester.AddTearDown(tester.View.Reset);

        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        Widget BuildFrame()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new SingleChildScrollView(child: new SizedBox(
                                width: double.PositiveInfinity,
                                height: 600.0))))));
        }

        tester.View.PhysicalSize = new Size(800.0, 600.0);
        tester.View.DevicePixelRatio = 1.0;

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.DoesNotPaint(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect());
        // Not shown.
        tester.View.PhysicalSize = new Size(800.0, 599.0);
        tester.PumpAndSettle();
        PaintAssert.Paints(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect().Rect());
        // Show the bar.
        tester.View.PhysicalSize = new Size(800.0, 600.0);
        tester.PumpAndSettle();
        PaintAssert.DoesNotPaint(Find.ByType<RawScrollbar>(), PaintPattern.Paints.Rect());
    }

    [Fact(DisplayName = "Scrollbar will not flip axes based on notification is there is a scroll controller")]
    public void ScrollbarWillNotFlipAxesBasedOnNotificationIsThereIsAScrollController()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/87697
        var verticalScrollController = new ScrollController();
        tester.AddTearDown(verticalScrollController.Dispose);
        var horizontalScrollController = new ScrollController();
        tester.AddTearDown(horizontalScrollController.Dispose);
        Widget BuildFrame()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: verticalScrollController,
                        notificationPredicate: notification => notification.Depth <= 1,
                        child: new SingleChildScrollView(
                            controller: verticalScrollController,
                            child: new SingleChildScrollView(
                                scrollDirection: Axis.Horizontal,
                                controller: horizontalScrollController,
                                child: new SizedBox(width: 1000.0, height: 1000.0))))));
        }

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(0.0, verticalScrollController.Offset);
        Assert.Equal(0.0, horizontalScrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 360.0), color: new Color(0x66BCBCBC)));

        // Move the horizontal scroll view. The vertical scrollbar should not flip.
        horizontalScrollController.JumpTo(10.0);
        Assert.Equal(0.0, verticalScrollController.Offset);
        Assert.Equal(10.0, horizontalScrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 360.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "notificationPredicate depth test.")]
    public void NotificationPredicateDepthTest()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        List<int> depths = [];
        Widget BuildFrame()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        notificationPredicate: notification =>
                        {
                            depths.Add(notification.Depth);
                            return notification.Depth == 0;
                        },
                        controller: scrollController,
                        thumbVisibility: true,
                        child: new SingleChildScrollView(
                            controller: scrollController,
                            child: new SingleChildScrollView()))));
        }

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();

        // `notificationPredicate` should be called twice with different `depth`
        // because there are two scrollable widgets.
        Assert.Equal(2, depths.Count);
        Assert.Equal(1, depths[0]);
        Assert.Equal(0, depths[1]);
    }

    [Fact(DisplayName = "Do not crash when resize from scrollable to non-scrollable.")]
    public void DoNotCrashWhenResizeFromScrollableToNonScrollable()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        Widget BuildFrame(double height)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        controller: scrollController,
                        interactive: true,
                        thumbVisibility: true,
                        child: new SingleChildScrollView(
                            controller: scrollController,
                            child: new Container(width: 100.0, height: height, color: new Color(0xFF000000))))));
        }

        tester.PumpWidget(BuildFrame(700.0));
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(600.0));
        tester.PumpAndSettle();

        // Try to drag the thumb.
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(798.0, 5.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, 5.0));
        tester.PumpAndSettle();
    }

    [Theory(DisplayName =
        "Scrollbar thumb can be dragged when the scrollable widget has a negative minScrollExtent - desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void ScrollbarThumbCanBeDraggedWhenTheScrollableWidgetHasANegativeMinScrollExtentDesk(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/95840
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        var uniqueKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(scrollbars: false),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new CustomScrollView(
                                primary: true,
                                center: uniqueKey,
                                slivers:
                                [
                                    new SliverToBoxAdapter(child: new Container(height: 600.0)),
                                    new SliverToBoxAdapter(key: uniqueKey, child: new Container(height: 600.0)),
                                    new SliverToBoxAdapter(child: new Container(height: 600.0)),
                                ])))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 200.0, 800.0, 400.0), color: new Color(0x66BCBCBC)));

        // Drag the thumb up to scroll up.
        const double scrollAmount = -10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(
            new Offset(797.0, 300.0),
            kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // The view has scrolled more than it would have by a swipe gesture of the
        // same distance.
        Assert.True(scrollController.Offset < scrollAmount * 2.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 190.0, 800.0, 390.0), color: new Color(0x66BCBCBC)));
    }

    [Theory(DisplayName =
        "Scrollbar thumb can be dragged when the scrollable widget has a negative minScrollExtent - mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void ScrollbarThumbCanBeDraggedWhenTheScrollableWidgetHasANegativeMinScrollExtentMobi(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/95840
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        var uniqueKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(scrollbars: false),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new CustomScrollView(
                                center: uniqueKey,
                                slivers:
                                [
                                    new SliverToBoxAdapter(child: new Container(height: 600.0)),
                                    new SliverToBoxAdapter(key: uniqueKey, child: new Container(height: 600.0)),
                                    new SliverToBoxAdapter(child: new Container(height: 600.0)),
                                ])))))));
        tester.PumpAndSettle();

        // Rectangle for the track of scrollbar.
        // The default thickness of thumb is 6.0, hence topLeft = 800.0 - 6.0 = 794.0
        var trackRect = Rect.FromLTRB(794.0, 0.0, 800.0, 600.0);

        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: trackRect)
                .Rect(rect: Rect.FromLTRB(794.0, 200.0, 800.0, 400.0), color: new Color(0x66BCBCBC)));

        // Drag the thumb up to scroll up.
        const double scrollAmount = -10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(
            new Offset(797.0, 300.0),
            kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // The view has scrolled more than it would have by a swipe gesture of the
        // same distance.
        Assert.True(scrollController.Offset < scrollAmount * 2.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: trackRect)
                .Rect(rect: Rect.FromLTRB(794.0, 190.0, 800.0, 390.0), color: new Color(0x66BCBCBC)));

        // Regression test for issue: https://github.com/flutter/flutter/issues/170246
        // First scroll to the top, then drag the thumb to scroll down.
        double minScrollExtent = scrollController.Position.MinScrollExtent;
        // -600
        scrollController.JumpTo(minScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(minScrollExtent, scrollController.Offset);
        var thumbRectBefore = Rect.FromLTRB(794.0, 0.0, 800.0, 200.0);
        // Scrollbar thumb
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints.Rect(rect: trackRect).Rect(rect: thumbRectBefore, color: new Color(0x66BCBCBC)));

        // Drag the thumb to scroll down.
        const double scrollDownAmount = 20.0;
        Offset thumbCenter = thumbRectBefore.Center;
        TestGesture dragGesture = tester.StartGesture(thumbCenter, kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragGesture.MoveBy(new Offset(0.0, scrollDownAmount));
        tester.PumpAndSettle();
        dragGesture.Up();
        tester.PumpAndSettle();

        // The view should have scrolled by the amount dragged.
        Assert.Equal(1800.0 * scrollDownAmount / 600.0, scrollController.Offset - minScrollExtent);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: trackRect)
                .Rect(rect: thumbRectBefore.Shift(new Offset(0.0, scrollDownAmount)), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "ScrollbarPainter.shouldRepaint returns true when any of the properties changes")]
    public void ScrollbarPainterShouldRepaintReturnsTrueWhenAnyOfThePropertiesChanges()
    {
        try
        {
            ScrollbarPainter CreatePainter(
                Color? color = null,
                Animation<double>? fadeoutOpacityAnimation = null,
                Color? trackColor = null,
                Color? trackBorderColor = null,
                TextDirection textDirection = TextDirection.Ltr,
                double thickness = KThickness,
                EdgeInsets? padding = null,
                double mainAxisMargin = 0.0,
                double crossAxisMargin = 0.0,
                Radius? radius = null,
                Radius? trackRadius = null,
                OutlinedBorder? shape = null,
                double minLength = KMinThumbExtent,
                double? minOverscrollLength = null,
                ScrollbarOrientation scrollbarOrientation = ScrollbarOrientation.Top)
            {
                color ??= new Color(0xFF000000);
                fadeoutOpacityAnimation ??= AnimationConstants.KAlwaysCompleteAnimation;
                trackColor ??= new Color(0x00000000);
                trackBorderColor ??= new Color(0x00000000);
                EdgeInsets effectivePadding = padding ?? EdgeInsets.Zero;
                return new ScrollbarPainter(
                    color: color,
                    fadeoutOpacityAnimation: fadeoutOpacityAnimation,
                    trackColor: trackColor,
                    trackBorderColor: trackBorderColor,
                    textDirection: textDirection,
                    thickness: thickness,
                    padding: effectivePadding,
                    mainAxisMargin: mainAxisMargin,
                    crossAxisMargin: crossAxisMargin,
                    radius: radius,
                    trackRadius: trackRadius,
                    shape: shape,
                    minLength: minLength,
                    minOverscrollLength: minOverscrollLength,
                    scrollbarOrientation: scrollbarOrientation);
            }

            ScrollbarPainter painter = CreatePainter();
            Assert.False(painter.ShouldRepaint(CreatePainter()));
            Assert.True(painter.ShouldRepaint(CreatePainter(color: new Color(0xFFFFFFFF))));
            Assert.True(painter.ShouldRepaint(CreatePainter(
                fadeoutOpacityAnimation: AnimationConstants.KAlwaysDismissedAnimation)));
            Assert.True(painter.ShouldRepaint(CreatePainter(trackColor: new Color(0xFFFFFFFF))));
            Assert.True(painter.ShouldRepaint(CreatePainter(trackBorderColor: new Color(0xFFFFFFFF))));
            Assert.True(painter.ShouldRepaint(CreatePainter(textDirection: TextDirection.Rtl)));
            Assert.True(painter.ShouldRepaint(CreatePainter(thickness: KThickness + 1.0)));
            Assert.True(painter.ShouldRepaint(CreatePainter(padding: EdgeInsets.All(1.0))));
            Assert.True(painter.ShouldRepaint(CreatePainter(mainAxisMargin: 1.0)));
            Assert.True(painter.ShouldRepaint(CreatePainter(crossAxisMargin: 1.0)));
            Assert.True(painter.ShouldRepaint(CreatePainter(radius: Radius.Circular(1.0))));
            Assert.True(painter.ShouldRepaint(CreatePainter(trackRadius: Radius.Circular(1.0))));
            Assert.True(painter.ShouldRepaint(CreatePainter(shape: new CircleBorder(side: new BorderSide(
                width: 2.0)))));
            Assert.True(painter.ShouldRepaint(CreatePainter(minLength: KMinThumbExtent + 1.0)));
            Assert.True(painter.ShouldRepaint(CreatePainter(minOverscrollLength: 1.0)));
            Assert.True(painter.ShouldRepaint(CreatePainter(scrollbarOrientation: ScrollbarOrientation.Bottom)));
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "Scrollbar track can be drawn")]
    public void ScrollbarTrackCanBeDrawn()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        trackVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0x08000000))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0x1a000000))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "RawScrollbar correctly assigns colors")]
    public void RawScrollbarCorrectlyAssignsColors()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        thumbColor: new Color(0xFFF44336),
                        trackVisibility: true,
                        trackColor: new Color(0xFF2196F3),
                        trackBorderColor: new Color(0xFFFFEB3B),
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0), color: new Color(0xFF2196F3))
                .Line(
                    p1: new Offset(794.0, 0.0),
                    p2: new Offset(794.0, 600.0),
                    strokeWidth: 1.0,
                    color: new Color(0xFFFFEB3B))
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 90.0), color: new Color(0xFFF44336)));
    }

    [Fact(DisplayName = "trackRadius and radius properties of RawScrollbar can draw RoundedRectangularRect")]
    public void TrackRadiusAndRadiusPropertiesOfRawScrollbarCanDrawRoundedRectangularRect()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        trackVisibility: true,
                        trackRadius: Radius.Circular(1.0),
                        radius: Radius.Circular(2.0),
                        controller: scrollController,
                        child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromLTRBR(794.0, 0.0, 800.0, 600.0, Radius.Circular(1.0)),
                    color: new Color(0x08000000))
                .RRect(
                    rrect: RRect.FromLTRBR(794.0, 0.0, 800.0, 90.0, Radius.Circular(2.0)),
                    color: new Color(0x66bcbcbc)));
    }

    [DebugOnlyFact(DisplayName = "Scrollbar asserts that a visible track has a visible thumb")]
    public void ScrollbarAssertsThatAVisibleTrackHasAVisibleThumb()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        Widget BuildApp()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: false,
                            trackVisibility: true,
                            controller: scrollController,
                            child: new SingleChildScrollView(child: new SizedBox(width: 4000.0, height: 4000.0))))));
        }

        Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(BuildApp()));
    }

    [Fact(DisplayName = "Skip the ScrollPosition check if the bar was unmounted")]
    public void SkipTheScrollPositionCheckIfTheBarWasUnmounted()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/103939
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        Widget BuildApp(bool buildBar)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(InvertColors: buildBar),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new LayoutBuilder(builder: (context, constraints) =>
                        {
                            Widget content = new SingleChildScrollView(child: new SizedBox(
                                width: 4000.0,
                                height: 4000.0));
                            if (buildBar)
                            {
                                content = new RawScrollbar(thumbVisibility: true, child: content);
                            }
                            return content;
                        }))));
        }

        tester.PumpWidget(BuildApp(true));

        tester.PumpWidget(BuildApp(false));
    }

    [Fact(DisplayName = "Track offset respects MediaQuery padding")]
    public void TrackOffsetRespectsMediaQueryPadding()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/106834
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.All(50.0)),
                child: new RawScrollbar(
                    controller: scrollController,
                    minThumbLength: 21.0,
                    minOverscrollLength: 8.0,
                    thumbVisibility: true,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 50000.0))))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(744.0, 50.0, 750.0, 550.0))
                .Rect(rect: Rect.FromLTRB(744.0, 50.0, 750.0, 71.0)));
    }

    [Fact(DisplayName = "RawScrollbar.padding replaces MediaQueryData.padding")]
    public void RawScrollbarPaddingReplacesMediaQueryDataPadding()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.All(50.0)),
                child: new RawScrollbar(
                    controller: scrollController,
                    minThumbLength: 21.0,
                    minOverscrollLength: 8.0,
                    thumbVisibility: true,
                    padding: EdgeInsets.All(100.0),
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(width: 1000.0, height: 50000.0))))));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(694.0, 100.0, 700.0, 500.0))
                .Rect(rect: Rect.FromLTRB(694.0, 100.0, 700.0, 121.0)));
    }

    [Fact(DisplayName = "Scrollbar respect the NeverScrollableScrollPhysics physics")]
    public void ScrollbarRespectTheNeverScrollableScrollPhysicsPhysics()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new SingleChildScrollView(
                            physics: new NeverScrollableScrollPhysics(),
                            child: new SizedBox(width: 4000.0, height: 4000.0)))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Drag the thumb down to scroll down.
        const double scrollAmount = 10.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(0.0, scrollController.Offset);

        // Tap on the track area below the thumb.
        tester.TapAt(new Offset(797.0, 550.0));
        tester.PumpAndSettle();

        Assert.Equal(0.0, scrollController.Offset);
    }

    [Fact(DisplayName = "The thumb should follow the pointer when the scroll metrics changed during dragging")]
    public void TheThumbShouldFollowThePointerWhenTheScrollMetricsChangedDuringDragging()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/112072
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new CustomScrollView(
                            controller: scrollController,
                            slivers:
                            [
                                SliverList.Builder(
                                    itemCount: 100,
                                    itemBuilder: (context, index) =>
                                    {
                                        double height = default;
                                        if (index < 10)
                                        {
                                            height = 100.0;
                                        }
                                        else
                                        {
                                            height = 500.0;
                                        }
                                        return new SizedBox(height: height, child: new Text($"{index}"));
                                    }),
                            ]))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Drag the thumb down to scroll down.
        const double scrollAmount = 100.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 5.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        // The view has scrolled more than it would have by a swipe gesture of the
        // same distance.
        Assert.True(scrollController.Offset > (100.0 * 10.0 + 500.0 * 90.0) / 3.0);
        PaintAssert.Paints(
            Find.ByType<RawScrollbar>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(794.0, 0.0, 800.0, 600.0))
                .Rect(rect: Rect.FromLTRB(794.0, 200.0, 800.0, 218.0), color: new Color(0x66BCBCBC)));
    }

    [Fact(DisplayName = "The scrollable should not stutter when the scroll metrics shrink during dragging")]
    public void TheScrollableShouldNotStutterWhenTheScrollMetricsShrinkDuringDragging()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/121574
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new PrimaryScrollController(
                    controller: scrollController,
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: scrollController,
                        child: new CustomScrollView(
                            controller: scrollController,
                            slivers:
                            [
                                SliverList.Builder(
                                    itemCount: 100,
                                    itemBuilder: (context, index) =>
                                    {
                                        double height = default;
                                        if (index < 10)
                                        {
                                            height = 500.0;
                                        }
                                        else
                                        {
                                            height = 100.0;
                                        }
                                        return new SizedBox(height: height, child: new Text($"{index}"));
                                    }),
                            ]))))));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Drag the thumb down to scroll down.
        const double scrollAmount = 100.0;
        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 5.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        double lastPosition = scrollController.Offset;
        // The view has scrolled more than it would have by a swipe gesture of the
        // same distance.
        Assert.True(lastPosition > (100.0 * 10.0 + 500.0 * 90.0) / 6.0);

        dragScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();

        Assert.True(scrollController.Offset > lastPosition);
    }

    [Theory(DisplayName = "The bar supports mouse wheel event")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TheBarSupportsMouseWheelEvent(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/pull/109659
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);
        Widget BuildFrame()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new SingleChildScrollView(
                                primary: true,
                                child: new SizedBox(width: double.PositiveInfinity, height: 1200.0))))));
        }

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Execute a pointer scroll hover on the scroll bar
        var pointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        pointer.Hover(new Offset(798.0, 15.0));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 30.0)));
        tester.PumpAndSettle();

        Assert.Equal(30.0, scrollController.Offset);

        // Execute a pointer scroll outside the scroll bar
        pointer.Hover(new Offset(198.0, 15.0));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 70.0)));
        tester.PumpAndSettle();

        Assert.Equal(100.0, scrollController.Offset);
    }

    [Theory(DisplayName =
        "Flinging a vertical scrollbar thumb does not cause a ballistic scroll - non-mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void FlingingAVerticalScrollbarThumbDoesNotCauseABallisticScrollNonMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        bool IsMobilePlatform()
        {
            return platform is TargetPlatform.IOS or TargetPlatform.Android;
        }

        Widget BuildFrame(bool reverse)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new CustomScrollView(
                                controller: scrollController,
                                reverse: reverse,
                                slivers:
                                [
                                    SliverList.Builder(
                                        itemCount: 10,
                                        itemBuilder: (context, index) => new Container(
                                            height: 100.0,
                                            alignment: Alignment.Center,
                                            child: new Text($"{index}"))),
                                ])))));
        }

        tester.PumpWidget(BuildFrame(reverse: false));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Try flinging downward. The flingFrom() method generates 50 moves of about 2
        // pixels and then a fling with the indicated velocity.
        tester.FlingFrom(new Offset(797.0, 45.0), new Offset(0.0, 60.0), 500.0);
        tester.PumpAndSettle();

        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset > 100.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(100.0, scrollController.Offset);
        }

        // Tap at the top of the track to scroll back to the origin.
        tester.TapAt(new Offset(797.0, 5.0));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Drag the thumb to the bottom.
        tester.DragFrom(new Offset(797.0, 45.0), new Offset(0.0, 1000.0));
        tester.PumpAndSettle();
        Assert.Equal(400.0, scrollController.Offset);

        // Try flinging upward.
        tester.FlingFrom(new Offset(797.0, 545.0), new Offset(0.0, -60.0), 500.0);
        tester.PumpAndSettle();
        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset < 300.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(300.0, scrollController.Offset);
        }

        // Tap at the top of the track to scroll back to the origin.
        tester.TapAt(new Offset(797.0, 5.0));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Same tests with reverse: true
        tester.PumpWidget(BuildFrame(reverse: true));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Try flinging upward.
        tester.FlingFrom(new Offset(797.0, 545.0), new Offset(0.0, -60.0), 500.0);
        tester.PumpAndSettle();
        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset > 100.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(100.0, scrollController.Offset);
        }

        // Tap at the top of the track to scroll to the limit
        tester.TapAt(new Offset(797.0, 5.0));
        tester.PumpAndSettle();
        Assert.Equal(400.0, scrollController.Offset);

        // Try flinging downward.
        tester.FlingFrom(new Offset(797.0, 45.0), new Offset(0.0, 60.0), 500.0);
        tester.PumpAndSettle();
        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset < 300.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(300.0, scrollController.Offset);
        }
    }

    [Theory(DisplayName =
        "Flinging a horizontal scrollbar thumb does not cause a ballistic scroll - non-mobile platforms")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void FlingingAHorizontalScrollbarThumbDoesNotCauseABallisticScrollNonMobilePlatforms(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        bool IsMobilePlatform()
        {
            return platform is TargetPlatform.IOS or TargetPlatform.Android;
        }

        Widget BuildFrame(bool reverse)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: scrollController,
                            child: new CustomScrollView(
                                controller: scrollController,
                                reverse: reverse,
                                scrollDirection: Axis.Horizontal,
                                slivers:
                                [
                                    SliverList.Builder(
                                        itemCount: 10,
                                        itemBuilder: (context, index) => new Container(
                                            width: 100.0,
                                            alignment: Alignment.Center,
                                            child: new Text($"{index}"))),
                                ])))));
        }

        tester.PumpWidget(BuildFrame(reverse: false));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Try flinging to the right.
        tester.FlingFrom(new Offset(45.0, 597.0), new Offset(80.0, 0.0), 500.0);
        tester.PumpAndSettle();
        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset > 100.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(100.0, scrollController.Offset);
        }

        // Tap at the end of the track to scroll to the limit.
        tester.TapAt(new Offset(794.0, 597.0));
        tester.PumpAndSettle();
        Assert.Equal(200.0, scrollController.Offset);

        // Try flinging to the left.
        tester.FlingFrom(new Offset(794.0, 597.0), new Offset(-80.0, 0.0), 500.0);
        tester.PumpAndSettle();
        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset < 100.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(100.0, scrollController.Offset);
        }

        // Tap at the beginning of the track to scroll back to the origin.
        tester.TapAt(new Offset(6.0, 597.0));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Same tests with reverse: true
        tester.PumpWidget(BuildFrame(reverse: true));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Try flinging to the left.
        tester.FlingFrom(new Offset(794.0, 597.0), new Offset(-80.0, 0.0), 500.0);
        tester.PumpAndSettle();
        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset > 100.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(100.0, scrollController.Offset);
        }

        // Tap at the beginning of the track to scroll to the limit.
        tester.TapAt(new Offset(6.0, 597.0));
        tester.PumpAndSettle();
        Assert.Equal(200.0, scrollController.Offset);

        // Try flinging to the right.
        tester.FlingFrom(new Offset(6.0, 597.0), new Offset(80.0, 0.0), 500.0);
        tester.PumpAndSettle();

        if (IsMobilePlatform())
        {
            Assert.True(
                scrollController.Offset < 100.0,
                $"Ballistic scroll expected on {PlatformDefaults.DebugDefaultTargetPlatform}");
        }
        else
        {
            Assert.Equal(100.0, scrollController.Offset);
        }
    }

    [Fact(DisplayName = "Safe to drag trackpad when maxScrollExtent is 0 (scrollbar is not painted)")]
    public void SafeToDragTrackpadWhenMaxScrollExtentIs0ScrollbarIsNotPainted()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/149803
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        Widget BuildFrame(double sizedBoxHeight)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        controller: scrollController,
                        child: new SingleChildScrollView(
                            controller: scrollController,
                            child: new SizedBox(width: 100.0, height: sizedBoxHeight)))));
        }

        tester.PumpWidget(BuildFrame(100.0));
        // Test viewport has height=600
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        Assert.Equal(0.0, scrollController.Position.MaxScrollExtent);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -100.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, 100.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        tester.PumpWidget(BuildFrame(700.0));
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        Assert.Equal(100.0, scrollController.Position.MaxScrollExtent);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -100.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(100.0, scrollController.Offset);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, 100.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
    }

    [Theory(DisplayName = "Desktop trackpad drag direction: -X,-Y produces positive scroll offset changes")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DesktopTrackpadDragDirectionXYProducesPositiveScrollOffsetChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/149999.
        // This test doesn't strictly test the scrollbar: trackpad flings
        // that begin in the center of the scrollable are handled by the
        // scrollable, not the scrollbar. However: the scrollbar widget does
        // contain the scrollable and this test verifies that it doesn't
        // inadvertently handle thumb down/start/update/end gestures due
        // to trackpad pan/zoom events. Those callbacks are prevented by
        // the overrides of isPointerPanZoomAllowed in the scrollbar
        // gesture recognizers.
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        Widget BuildFrame(Axis scrollDirection)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        controller: scrollController,
                        child: new SingleChildScrollView(
                            scrollDirection: scrollDirection,
                            controller: scrollController,
                            child: new SizedBox(width: 1600.0, height: 1200.0)))));
        }

        // Vertical scrolling: -Y trackpad motion produces positive scroll offset change
        tester.PumpWidget(BuildFrame(Axis.Vertical));
        Assert.Equal(0.0, scrollController.Offset);
        Assert.Equal(600.0, scrollController.Position.MaxScrollExtent);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -600.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(600.0, scrollController.Offset);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, 600.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Overscroll is OK for (vertical) trackpad gestures.
        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -100.0), 500.0);
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset > 100);
        scrollController.JumpTo(600.0);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(0.0, 100.0), 500.0);
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset < 500);
        scrollController.JumpTo(0.0);

        // Horizontal scrolling: -X trackpad motion produces positive scroll offset change
        tester.PumpWidget(BuildFrame(Axis.Horizontal));
        Assert.Equal(0.0, scrollController.Offset);
        Assert.Equal(800.0, scrollController.Position.MaxScrollExtent);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(-800.0, 0.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(800.0, scrollController.Offset);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(800.0, 0.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);

        // Overscroll is OK for (horizontal) trackpad gestures.
        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(-100.0, 0.0), 500.0);
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset > 100);
        scrollController.JumpTo(800.0);

        tester.TrackpadFling(Find.ByType<SingleChildScrollView>(), new Offset(100.0, 0.0), 500.0);
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset < 700);
        scrollController.JumpTo(0.0);
    }

    [Theory(DisplayName = "Desktop trackpad, nested ListViews, no explicit scrollbars, horizontal drag succeeds")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void DesktopTrackpadNestedListViewsNoExplicitScrollbarsHorizontalDragSucceeds(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/150236.
        // This test is similar to "Desktop trackpad drag direction: -X,-Y...".
        // It's really only verifying that trackpad gestures are being handled
        // by the scrollable, not the scrollbar.
        Key outerListViewKey = new UniqueKey();
        var scrollControllerY = new ScrollController();
        var scrollControllerX = new ScrollController();
        tester.AddTearDown(scrollControllerY.Dispose);
        tester.AddTearDown(scrollControllerX.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ListView(
                    key: outerListViewKey,
                    controller: scrollControllerY,
                    children:
                    [
                        new SizedBox(width: 200.0, height: 200.0),
                        new SizedBox(
                            height: 200.0,
                            child: new ListView(
                                scrollDirection: Axis.Horizontal,
                                controller: scrollControllerX,
                                children: Enumerable.Range(0, 5).Select((int index) => new SizedBox(
                                    width: 200.0,
                                    child: new Center(child: new Text($"item {index}")))).ToList())),
                        new SizedBox(width: 200.0, height: 200.0),
                        new SizedBox(width: 200.0, height: 200.0),
                        new SizedBox(width: 200.0, height: 200.0),
                    ]))));

        Finder OuterListView() => Find.ByKey(outerListViewKey);

        // 800x600 viewport content is 1000x1000
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(OuterListView()));
        Assert.Equal(0.0, scrollControllerY.Offset);
        Assert.Equal(400.0, scrollControllerY.Position.MaxScrollExtent);
        Assert.Equal(0.0, scrollControllerX.Offset);
        Assert.Equal(200.0, scrollControllerX.Position.MaxScrollExtent);

        // Vertical scrolling: -Y trackpad motion produces positive scroll offset change
        tester.TrackpadFling(OuterListView(), new Offset(0.0, -600.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(400.0, scrollControllerY.Offset);
        tester.TrackpadFling(OuterListView(), new Offset(0.0, 600.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollControllerY.Offset);

        // Horizontal scrolling: -X trackpad motion produces positive scroll offset change
        tester.TrackpadFling(OuterListView(), new Offset(-800.0, 0.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(200.0, scrollControllerX.Offset);
        tester.TrackpadFling(OuterListView(), new Offset(800.0, 0.0), 500.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollControllerX.Offset);
    }

    [Fact(DisplayName = "Desktop trackpad, nested ListViews, no explicit scrollbars, horizontal drag succeeds")]
    public void DesktopTrackpadNestedListViewsNoExplicitScrollbarsHorizontalDragSucceeds2()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/150342
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        Size childSize = default;
        StateSetter rebuildScrollViewChild = null!;

        Widget BuildFrame(Axis scrollDirection)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        controller: scrollController,
                        child: new SingleChildScrollView(
                            controller: scrollController,
                            scrollDirection: scrollDirection,
                            child: new StatefulBuilder(builder: (context, setState) =>
                            {
                                rebuildScrollViewChild = setState;
                                return new SizedBox(width: childSize.Width, height: childSize.Height);
                            })))));
        }

        RawGestureDetector GetScrollbarGestureDetector()
        {
            return tester.Widget<RawGestureDetector>(
                Find.Descendant(of: Find.ByType<RawScrollbar>(), matching: Find.ByType<RawGestureDetector>()).First);
        }

        // Vertical scrollDirection
        childSize = new Size(800.0, 600.0);
        tester.PumpWidget(BuildFrame(Axis.Vertical));
        // Scrolling isn't possible, so there are no scrollbar gesture recognizers.
        Assert.Equal(0, GetScrollbarGestureDetector().Gestures.Count);

        rebuildScrollViewChild(() => childSize = new Size(800.0, 800.0));
        tester.PumpAndSettle();
        // Scrolling is now possible, so there are scrollbar (thumb and track) gesture recognizers.
        Assert.True(GetScrollbarGestureDetector().Gestures.Count > 1);

        // Horizontal scrollDirection
        childSize = new Size(800.0, 600.0);
        tester.PumpWidget(BuildFrame(Axis.Horizontal));
        tester.PumpAndSettle();
        // Scrolling isn't possible, so there are no scrollbar gesture recognizers.
        Assert.Equal(0, GetScrollbarGestureDetector().Gestures.Count);

        rebuildScrollViewChild(() => childSize = new Size(1000.0, 600.0));
        tester.PumpAndSettle();
        // Scrolling is now possible, so there are scrollbar (thumb and track) gesture recognizers.
        Assert.True(GetScrollbarGestureDetector().Gestures.Count > 1);
    }

    [Fact(DisplayName = "Scrollbar gestures disabled when maxScrollExtent == minScrollExtent")]
    public void ScrollbarGesturesDisabledWhenMaxScrollExtentMinScrollExtent()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Test for the condition: maxScrollExtent > minScrollExtent
        // When maxScrollExtent == minScrollExtent, gestures should be disabled.
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        RawGestureDetector GetScrollbarGestureDetector()
        {
            return tester.Widget<RawGestureDetector>(
                Find.Descendant(of: Find.ByType<RawScrollbar>(), matching: Find.ByType<RawGestureDetector>()).First);
        }

        // Content that fits exactly (maxScrollExtent == minScrollExtent == 0.0)
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new RawScrollbar(
                    interactive: true,
                    controller: scrollController,
                    child: new SingleChildScrollView(
                        controller: scrollController,
                        child: new SizedBox(height: 600.0, width: 800.0))))));
        tester.PumpAndSettle();

        // When maxScrollExtent == minScrollExtent, gestures should be disabled.
        Assert.Equal(0, GetScrollbarGestureDetector().Gestures.Count);
    }

    [Fact(DisplayName = "Scrollbar gestures enabled when maxScrollExtent > minScrollExtent by any amount")]
    public void ScrollbarGesturesEnabledWhenMaxScrollExtentMinScrollExtentByAnyAmount()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        RawGestureDetector GetScrollbarGestureDetector()
        {
            return tester.Widget<RawGestureDetector>(
                Find.Descendant(of: Find.ByType<RawScrollbar>(), matching: Find.ByType<RawGestureDetector>()).First);
        }

        // Use CustomScrollView with center to create negative minScrollExtent.
        var uniqueKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(scrollbars: false),
                    child: new PrimaryScrollController(
                        controller: scrollController,
                        child: new RawScrollbar(
                            interactive: true,
                            controller: scrollController,
                            child: new CustomScrollView(
                                center: uniqueKey,
                                slivers:
                                [
                                    new SliverToBoxAdapter(child: new Container(height: 300.0)),
                                    new SliverToBoxAdapter(key: uniqueKey, child: new Container(height: 300.0)),
                                    new SliverToBoxAdapter(child: new Container(height: 300.0)),
                                ])))))));
        tester.PumpAndSettle();

        Assert.True(scrollController.Position.MinScrollExtent < 0.0);
        Assert.True(scrollController.Position.MaxScrollExtent > scrollController.Position.MinScrollExtent);

        Assert.True(scrollController.Position.MaxScrollExtent <= 0.0);

        Assert.True(GetScrollbarGestureDetector().Gestures.Count > 0);
    }

    [Fact(DisplayName = "Drag horizontal and vertical scrollbars")]
    public void DragHorizontalAndVerticalScrollbars()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/87697
        var verticalScrollController = new ScrollController();
        tester.AddTearDown(verticalScrollController.Dispose);
        var horizontalScrollController = new ScrollController();
        tester.AddTearDown(horizontalScrollController.Dispose);

        var key1 = new LabeledGlobalKey<State>(null);
        Widget BuildFrame()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new RawScrollbar(
                        thumbVisibility: true,
                        controller: verticalScrollController,
                        child: new RawScrollbar(
                            thumbVisibility: true,
                            controller: horizontalScrollController,
                            key: key1,
                            notificationPredicate: notification => notification.Depth == 1,
                            child: new SingleChildScrollView(
                                controller: verticalScrollController,
                                child: new SingleChildScrollView(
                                    scrollDirection: Axis.Horizontal,
                                    controller: horizontalScrollController,
                                    child: new SizedBox(width: 1000.0, height: 1000.0)))))));
        }

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();

        Assert.Equal(0.0, verticalScrollController.Offset);
        Assert.Equal(0.0, horizontalScrollController.Offset);

        const double scrollAmount = 10.0;

        TestGesture verticalScrollbarGesture = tester.StartGesture(
            new Offset(797.0, 45.0),
            kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        verticalScrollbarGesture.MoveBy(new Offset(0.0, scrollAmount));
        tester.PumpAndSettle();
        verticalScrollbarGesture.Up();
        tester.PumpAndSettle();

        TestGesture horizontalScrollbarGesture = tester.StartGesture(
            new Offset(45.0, 597.0),
            kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        horizontalScrollbarGesture.MoveBy(new Offset(scrollAmount, 0.0));
        tester.PumpAndSettle();
        horizontalScrollbarGesture.Up();
        tester.PumpAndSettle();

        Assert.True(verticalScrollController.Offset > 0.0);
        Assert.True(horizontalScrollController.Offset > 0.0);
    }

    [Theory(DisplayName = "Scrollbar should not shown due to precision error on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void ScrollbarShouldNotShownDueToPrecisionErrorOnDesktop(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        Widget BuildFrame(Size size)
        {
            tester.View.PhysicalSize = size;
            tester.View.DevicePixelRatio = 1.0;
            tester.AddTearDown(tester.View.Reset);
            var dialog = new Plumix.Material.DatePickerDialog(
                initialDate: new DateTime(2020, 5, 1),
                firstDate: new DateTime(2010, 1, 1),
                lastDate: new DateTime(2030, 1, 1));
            return new Plumix.Material.MaterialApp(
                home: new Plumix.Material.Scaffold(body: new Center(child: dialog)));
        }

        var screenSizePortrait = new Size(400.0, 600.0);
        tester.PumpWidget(BuildFrame(screenSizePortrait));
        tester.PumpAndSettle();

        // Scrollbar is not shown.
        Finds.OneWidget(Find.ByType<Plumix.Material.Scrollbar>());
        PaintAssert.DoesNotPaint(Find.ByType<Plumix.Material.Scrollbar>(), PaintPattern.Paints.Rect());

        // Scroll on the Scrollbar.
        var pointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        pointer.Hover(tester.GetCenter(Find.ByType<Plumix.Material.Scrollbar>()));
        tester.SendEventToBinding(pointer.Scroll(new Offset(0.0, 10.0)));
        tester.PumpAndSettle();

        // Scrollbar is still not shown.
        Finds.OneWidget(Find.ByType<Plumix.Material.Scrollbar>());
        PaintAssert.DoesNotPaint(Find.ByType<Plumix.Material.Scrollbar>(), PaintPattern.Paints.Rect());
    }

    [Fact(DisplayName = "with EdgeInsetsDirectional")]
    public void WithEdgeInsetsDirectional()
    {
        try
        {
            var size = new Size(60.0, 80.0);
            IScrollMetrics metrics = DefaultMetrics.CopyWith(
                minScrollExtent: -100.0,
                maxScrollExtent: 240.0,
                axisDirection: AxisDirection.Down);

            ScrollbarPainter ltrPainter = BuildPainter(
                padding: EdgeInsetsDirectional.FromSTEB(1.0, 2.0, 3.0, 4.0),
                scrollMetrics: metrics);

            ltrPainter.Update(
                metrics.CopyWith(viewportDimension: size.Height, pixels: double.NegativeInfinity),
                AxisDirection.Down);

            // Top overscroll.
            ltrPainter.Paint(_testCanvas, size);
            Rect ltrRect0 = CaptureRect();
            Assert.Equal(2.0, ltrRect0.Top);
            Assert.Equal(3.0, size.Width - ltrRect0.Right);

            // Bottom overscroll.
            ltrPainter.Update(
                metrics.CopyWith(viewportDimension: size.Height, pixels: double.PositiveInfinity),
                AxisDirection.Down);

            ltrPainter.Paint(_testCanvas, size);
            Rect ltrRect1 = CaptureRect();
            Assert.Equal(4.0, size.Height - ltrRect1.Bottom);
            Assert.Equal(3.0, size.Width - ltrRect1.Right);

            ScrollbarPainter rtlPainter = BuildPainter(
                padding: EdgeInsetsDirectional.FromSTEB(1.0, 2.0, 3.0, 4.0),
                scrollMetrics: metrics,
                textDirection: TextDirection.Rtl);

            rtlPainter.Update(
                metrics.CopyWith(viewportDimension: size.Height, pixels: double.NegativeInfinity),
                AxisDirection.Down);

            // Top overscroll.
            rtlPainter.Paint(_testCanvas, size);
            Rect rtlRect0 = CaptureRect();
            Assert.Equal(2.0, rtlRect0.Top);
            Assert.Equal(3.0, rtlRect0.Left);

            // Bottom overscroll.
            rtlPainter.Update(
                metrics.CopyWith(viewportDimension: size.Height, pixels: double.PositiveInfinity),
                AxisDirection.Down);

            rtlPainter.Paint(_testCanvas, size);
            Rect rtlRect1 = CaptureRect();
            Assert.Equal(4.0, size.Height - rtlRect1.Bottom);
            Assert.Equal(3.0, rtlRect1.Left);
        }
        finally
        {
            TearDown();
        }
    }

    [Fact(DisplayName = "RawScrollbar does not assert when dynamically assigning controller with thumbVisibility true")]
    public void RawScrollbarDoesNotAssertWhenDynamicallyAssigningControllerWithThumbVisibilityTr()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(TearDown);
        // This test reproduces the issue from https://github.com/flutter/flutter/issues/172614
        // where dynamically assigning a controller and setting thumbVisibility to true
        // in the same frame caused an assertion failure.
        var scrollController = new ScrollController();
        tester.AddTearDown(scrollController.Dispose);

        bool useController = false;
        bool thumbVisible = false;
        bool interactive = false;

        tester.PumpWidget(new StatefulBuilder(builder: (context, setState) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new Column(
                    children:
                    [
                        new GestureDetector(
                            onTap: () => setState(() =>
                            {
                                // This reproduces the exact scenario from the linked issue:
                                // Initially the controller is null, thumbVisibility is false, and interactive is false.
                                // Then, in the next frame, the controller is non-null, thumbVisibility is true, and
                                // interactive is true.
                                useController = true;
                                thumbVisible = true;
                                interactive = true;
                            }),
                            child: new Text("Enable Scrollbar")),
                        new Expanded(child: new RawScrollbar(
                            controller: useController ? scrollController : null,
                            thumbVisibility: thumbVisible,
                            interactive: interactive,
                            child: new SingleChildScrollView(
                                controller: useController ? scrollController : null,
                                child: new SizedBox(height: 2000.0, width: 100.0)))),
                    ])))));

        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<RawScrollbar>());

        tester.Tap(Find.Text("Enable Scrollbar"));
        tester.PumpAndSettle();

        // Verify scrollbar is now working properly and doesn't throw an assertion.
        Finder scrollbarFinder = Find.ByType<RawScrollbar>();
        Finds.OneWidget(scrollbarFinder);
        Assert.Equal(0.0, scrollController.Offset);

        // Test that scrolling works without assertions.
        tester.Drag(Find.ByType<SingleChildScrollView>(), new Offset(0.0, -100.0));
        tester.PumpAndSettle();

        // Verify the scroll happened.
        Assert.True(scrollController.Offset > 0.0);
    }

    private static ScrollbarPainter BuildPainter(
        IScrollMetrics scrollMetrics,
        TextDirection textDirection = TextDirection.Ltr,
        EdgeInsetsGeometry? padding = null,
        Color? color = null,
        double thickness = KThickness,
        double mainAxisMargin = 0.0,
        double crossAxisMargin = 0.0,
        Radius? radius = null,
        Radius? trackRadius = null,
        double minLength = KMinThumbExtent,
        double? minOverscrollLength = null,
        ScrollbarOrientation? scrollbarOrientation = null)
    {
        EdgeInsetsGeometry effectivePadding = padding ?? EdgeInsets.Zero;
        color ??= KScrollbarColor;
        return DartMatchers.Also(
            new ScrollbarPainter(
                color: color,
                textDirection: textDirection,
                thickness: thickness,
                padding: effectivePadding,
                mainAxisMargin: mainAxisMargin,
                crossAxisMargin: crossAxisMargin,
                radius: radius,
                trackRadius: trackRadius,
                minLength: minLength,
                minOverscrollLength: minOverscrollLength ?? minLength,
                fadeoutOpacityAnimation: AnimationConstants.KAlwaysCompleteAnimation,
                scrollbarOrientation: scrollbarOrientation),
            it =>
            {
                it.Update(scrollMetrics, scrollMetrics.AxisDirection);
            });
    }

    private sealed class DrawRectOnceCanvas() : Canvas(new PictureRecorder())
    {
        public List<Rect> Rects { get; set; } = [];

        public List<RRect> Rrects { get; set; } = [];

        public override void DrawRect(Rect rect, Paint paint)
        {
            Rects.Add(rect);
        }

        public override void DrawRRect(RRect rrect, Paint paint)
        {
            Rrects.Add(rrect);
        }

        public override void DrawLine(Offset p1, Offset p2, Paint paint)
        {
        }
    }
}
