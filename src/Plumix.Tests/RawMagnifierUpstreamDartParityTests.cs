using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/magnifier_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RawMagnifierUpstreamDartParityTests
{
    private static void RunFakeAsync(Action<FakeGestureTimers> f)
    {
        using var time = new FakeGestureTimers();
        f(time);
    }

    [Fact(DisplayName = "Raw Magnifier should render with correct focal point and decoration")]
    public void ShouldRenderWithCorrectFocalPointAndDecoration()
    {
        using var tester = new FrameworkDartTester();
        Key appKey = new UniqueKey();
        var magnifierSize = new Size(100.0, 100.0);
        var magnifierFocalPoint = new Offset(50.0, 50.0);
        var magnifierPosition = new Offset(200.0, 200.0);
        const double magnificationScale = 2.0;

        tester.PumpWidget(new TestWidgetsApp(
            key: appKey,
            home: new Container(
                color: new Color(0xFF0000FF),
                width: double.PositiveInfinity,
                height: double.PositiveInfinity,
                child: new Stack(
                    children:
                    [
                        new Positioned(
                            left: magnifierPosition.Dx + magnifierFocalPoint.Dx,
                            top: magnifierPosition.Dy + magnifierFocalPoint.Dy,
                            child: new Container(
                                color: new Color(0xFF000000),
                                width: (magnifierSize.Width * 1.5) / magnificationScale,
                                height: (magnifierSize.Height * 1.5) / magnificationScale)),
                        new Positioned(
                            left: magnifierPosition.Dx,
                            top: magnifierPosition.Dy,
                            child: new RawMagnifier(
                                size: magnifierSize,
                                focalPointOffset: magnifierFocalPoint,
                                magnificationScale: magnificationScale,
                                clipBehavior: Clip.HardEdge,
                                decoration: new MagnifierDecoration(
                                    shadows:
                                    [
                                        new BoxShadow(
                                            spreadRadius: 10.0,
                                            blurRadius: 10.0,
                                            color: new Color(0xFFFFFF00),
                                            offset: new Offset(5.0, 5.0)),
                                    ],
                                    opacity: 0.5))),
                    ]))));
    }

    private readonly AnimationController _animationController = new AnimationController(
        vsync: new TestVSync(),
        duration: TimeSpan.FromMinutes(2));

    private readonly MagnifierController _magnifierController = new MagnifierController();

    private void RawMagnifierTransitionStatesTearDown()
    {
        _animationController.SetValue(0.0);
        _magnifierController.Hide();

        _magnifierController.RemoveFromOverlay();
    }

    [Fact(DisplayName =
        "Raw Magnifier transition states should immediately remove from overlay on no animation controller")]
    public void ShouldImmediatelyRemoveFromOverlayOnNoAnimationController()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(RawMagnifierTransitionStatesTearDown);
        RunFakeAsync(@async =>
        {
            var testMagnifier = new RawMagnifier(size: new Size(100.0, 100.0));

            tester.PumpWidget(new TestWidgetsApp(home: new Placeholder()));

            BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

            _magnifierController.Show(context: context, builder: context => testMagnifier);

            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();

            Assert.NotNull(_magnifierController.OverlayEntry);

            _magnifierController.Hide();
            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();

            Assert.Null(_magnifierController.OverlayEntry);
        });
    }

    [Fact(DisplayName = "Raw Magnifier transition states should update shown based on animation status")]
    public void ShouldUpdateShownBasedOnAnimationStatus()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(RawMagnifierTransitionStatesTearDown);
        RunFakeAsync(@async =>
        {
            var magnifierController = new MagnifierController(animationController: _animationController);

            var testMagnifier = new RawMagnifier(size: new Size(100.0, 100.0));

            tester.PumpWidget(new TestWidgetsApp(home: new Placeholder()));

            BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

            magnifierController.Show(context: context, builder: context => testMagnifier);

            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();

            // No time has passed, so the animation controller has not completed.
            Assert.Equal(AnimationStatus.Forward, magnifierController.AnimationController?.Status);
            Assert.True(magnifierController.Shown);

            @async.Elapse(_animationController.Duration!.Value);
            tester.PumpAndSettle();

            Assert.Equal(AnimationStatus.Completed, magnifierController.AnimationController?.Status);
            Assert.True(magnifierController.Shown);

            magnifierController.Hide();

            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();

            Assert.Equal(AnimationStatus.Reverse, magnifierController.AnimationController?.Status);
            Assert.False(magnifierController.Shown);

            @async.Elapse(_animationController.Duration.Value);
            tester.PumpAndSettle();

            Assert.Equal(AnimationStatus.Dismissed, magnifierController.AnimationController?.Status);
            Assert.False(magnifierController.Shown);
        });
    }

    private readonly MagnifierController _magnifierControllerMagnifierController = new MagnifierController();

    private void MagnifierControllerTearDown()
    {
        _magnifierControllerMagnifierController.RemoveFromOverlay();
    }

    [Fact(DisplayName = "magnifier controller show should insert below below widget")]
    public void ShouldInsertBelowBelowWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(MagnifierControllerTearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new Text("text")));

        BuildContext context = tester.FirstElement(Find.ByType<Text>());

        Widget fakeMagnifier = new Placeholder(key: new UniqueKey());
        Widget fakeBefore = new Placeholder(key: new UniqueKey());

        var fakeBeforeOverlayEntry = new OverlayEntry(builder: _ => fakeBefore);
        tester.AddTearDown(() => DartMatchers.Also(
            fakeBeforeOverlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        Overlay.Of(context).Insert(fakeBeforeOverlayEntry);
        _magnifierControllerMagnifierController.Show(
            context: context,
            builder: _ => fakeMagnifier,
            below: fakeBeforeOverlayEntry);

        SchedulerBinding.Instance.ScheduleFrame();
        tester.PumpAndSettle();

        IEnumerable<Element> allOverlayChildren = Find.Descendant(
            of: Find.ByType<Overlay>(),
            matching: Find.ByType<Placeholder>()).Evaluate();

        // Expect the magnifier to be the first child, even though it was inserted
        // after the fakeBefore.
        Assert.Equal(fakeBefore.Key, allOverlayChildren.Last().Widget.Key);
        Assert.Equal(fakeMagnifier.Key, allOverlayChildren.First().Widget.Key);
    }

    [Fact(DisplayName =
        "magnifier controller show should insert newly built widget without animating out if overlay != null")]
    public void ShouldInsertNewlyBuiltWidgetWithoutAnimatingOutIfOverlayNull()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(MagnifierControllerTearDown);
        RunFakeAsync(@async =>
        {
            var animationController = new MockAnimationController();
            tester.AddTearDown(() => animationController.Dispose());

            var testMagnifier = new RawMagnifier(size: new Size(100.0, 100.0));
            var testMagnifier2 = new RawMagnifier(size: new Size(100.0, 100.0));

            tester.PumpWidget(new TestWidgetsApp(home: new Placeholder()));

            BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

            _magnifierControllerMagnifierController.Show(context: context, builder: context => testMagnifier);

            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();

            @async.Elapse(animationController.Duration!.Value);
            tester.PumpAndSettle();

            _magnifierControllerMagnifierController.Show(context: context, builder: _ => testMagnifier2);

            SchedulerBinding.Instance.ScheduleFrame();
            tester.Pump();

            Assert.Equal(0, animationController.ReverseCalls);

            Finds.OneWidget(Find.ByWidget(testMagnifier2));
        });
    }

    private readonly List<Rect> _boundsRects =
    [
        Rect.FromLTRB(0.0, 0.0, 100.0, 100.0),
        Rect.FromLTRB(0.0, 0.0, 100.0, 100.0),
        Rect.FromLTRB(0.0, 0.0, 100.0, 100.0),
        Rect.FromLTRB(0.0, 0.0, 100.0, 100.0),
    ];

    private readonly List<Rect> _inputRects =
    [
        Rect.FromLTRB(-100.0, -100.0, -80.0, -80.0),
        Rect.FromLTRB(0.0, 0.0, 20.0, 20.0),
        Rect.FromLTRB(110.0, 0.0, 120.0, 10.0),
        Rect.FromLTRB(110.0, 110.0, 120.0, 120.0),
    ];

    private readonly List<Rect> _outputRects =
    [
        Rect.FromLTRB(0.0, 0.0, 20.0, 20.0),
        Rect.FromLTRB(0.0, 0.0, 20.0, 20.0),
        Rect.FromLTRB(90.0, 0.0, 100.0, 10.0),
        Rect.FromLTRB(90.0, 90.0, 100.0, 100.0),
    ];

    [Theory(DisplayName = "magnifier controller shift within bounds should shift rect inside bounds")]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ShiftWithinBoundsShiftsRectInsideBounds(int index)
    {
        Rect outputRect = MagnifierController.ShiftWithinBounds(
            bounds: _boundsRects[index],
            rect: _inputRects[index]);
        Assert.Equal(_outputRects[index], outputRect);
    }

    [Fact(DisplayName = "MagnifierInfo.toString")]
    public void MagnifierInfoToString()
    {
        using var tester = new FrameworkDartTester();
        Assert.Equal(
            "MagnifierInfo(position: Offset(0.0, 0.0), line: Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), "
                + "caret: Rect.fromLTRB(0.0, 0.0, 0.0, 0.0), field: Rect.fromLTRB(0.0, 0.0, 0.0, 0.0))",
            MagnifierInfo.Empty.ToString()!);
    }

    private sealed class MockAnimationController : AnimationController
    {
        public int ForwardCalls { get; set; } = 0;

        public int ReverseCalls { get; set; } = 0;

        public MockAnimationController() : base(duration: TimeSpan.FromMinutes(1), vsync: new TestVSync())
        {
        }

        public override TickerFuture Forward(double? from = null)
        {
            ForwardCalls++;
            return base.Forward(from: from);
        }

        public override TickerFuture Reverse(double? from = null)
        {
            ReverseCalls++;
            return base.Reverse(from: from);
        }
    }
}
