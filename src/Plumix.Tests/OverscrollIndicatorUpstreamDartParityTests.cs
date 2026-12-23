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

// Dart parity source: flutter/packages/flutter/test/widgets/overscroll_indicator_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverscrollIndicatorUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Overscroll indicator color")]
    public void OverscrollIndicatorColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2000.0))])));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());

        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());

        // the scroll gesture from tester.scroll happens in zero time, so nothing should appear:
        tester.Drag(Find.ByType<Scrollable>(), new Offset(0.0, 100.0));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
        tester.Pump();
        // allow the ticker to register itself
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
        tester.Pump(TimeSpan.FromMilliseconds(100));
        // animate
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());

        TestGesture gesture = tester.StartGesture(new Offset(200.0, 200.0), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        // animate
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
        gesture.Up();
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());

        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        PaintAssert.Paints(painter, PaintPattern.Paints.Circle(color: new Color(0x0DFFFFFF)));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Overscroll indicator changes side when you drag on the other side")]
    public void OverscrollIndicatorChangesSideWhenYouDragOnTheOtherSide()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2000.0))])));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());

        SlowDrag(tester, new Offset(400.0, 200.0), new Offset(0.0, 10.0));
        PaintAssert.Paints(painter, PaintPattern.Paints.Circle(x: 400.0));
        SlowDrag(tester, new Offset(100.0, 200.0), new Offset(0.0, 10.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints
                .Something(call =>
                {
                    if (call.Method != "drawCircle")
                    {
                        return false;
                    }
                    Offset center = call.Center!.Value;
                    if (center.Dx < 400.0)
                    {
                        return true;
                    }
                    throw new Exception("Dragging on left hand side did not overscroll on left hand side.");
                }));
        SlowDrag(tester, new Offset(700.0, 200.0), new Offset(0.0, 10.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints
                .Something(call =>
                {
                    if (call.Method != "drawCircle")
                    {
                        return false;
                    }
                    Offset center = call.Center!.Value;
                    if (center.Dx > 400.0)
                    {
                        return true;
                    }
                    throw new Exception("Dragging on right hand side did not overscroll on right hand side.");
                }));

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Overscroll indicator changes side when you shift sides")]
    public void OverscrollIndicatorChangesSideWhenYouShiftSides()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2000.0))])));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        TestGesture gesture = tester.StartGesture(new Offset(300.0, 200.0), kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 10.0));
        tester.Pump(TimeSpan.FromMilliseconds(20));
        double oldX = 0.0;
        for (int index = 0; index < 10; index += 1)
        {
            gesture.MoveBy(new Offset(50.0, 50.0));
            tester.Pump(TimeSpan.FromMilliseconds(20));
            PaintAssert.Paints(
                painter,
                PaintPattern.Paints
                    .Something(call =>
                    {
                        if (call.Method != "drawCircle")
                        {
                            return false;
                        }
                        Offset center = call.Center!.Value;
                        if (center.Dx <= oldX)
                        {
                            throw new Exception(
                                "Sliding to the right did not make the center of the radius slide to the right.");
                        }
                        oldX = center.Dx;
                        return true;
                    }));
        }
        gesture.Up();

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Flipping direction of scrollable doesn't change overscroll behavior down")]
    public void FlippingDirectionOfScrollableDoesntChangeOverscrollBehaviorDown()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                physics: new AlwaysScrollableScrollPhysics(),
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 20.0))])));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Save().Circle().Restore().Save().Scale(y: -1.0).Restore().Restore());

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Flipping direction of scrollable doesn't change overscroll behavior up")]
    public void FlippingDirectionOfScrollableDoesntChangeOverscrollBehaviorUp()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                reverse: true,
                physics: new AlwaysScrollableScrollPhysics(),
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 20.0))])));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Save().Scale(y: -1.0).Restore().Save().Circle().Restore().Restore());

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Overscroll ignored from alternate axis")]
    public void OverscrollIgnoredFromAlternateAxis()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScrollConfiguration(
                behavior: new TestScrollBehaviorNoGlow(),
                child: new GlowingOverscrollIndicator(
                    axisDirection: AxisDirection.Right,
                    color: new Color(0xFF0000FF),
                    child: new CustomScrollView(
                        physics: new AlwaysScrollableScrollPhysics(),
                        slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 20.0))])))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, -5.0));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Overscroll horizontally")]
    public void OverscrollHorizontally()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                scrollDirection: Axis.Horizontal,
                physics: new AlwaysScrollableScrollPhysics(),
                slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 20.0))])));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(5.0, 0.0));
        PaintAssert.Paints(painter, PaintPattern.Paints.Rotate(angle: Math.PI / 2.0).Circle().SaveRestore());
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle().Circle());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(-5.0, 0.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Rotate(angle: Math.PI / 2.0).Circle().Rotate(angle: Math.PI / 2.0).Circle());

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle());
    }

    [Fact(DisplayName = "Nested overscrolls do not throw exceptions")]
    public void NestedOverscrollsDoNotThrowExceptions()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new PageView(
                children:
                [
                    new ListView(
                        children: [new Container(width: 2000.0, height: 2000.0, color: new Color(0xFF00FF00))]),
                ])));

        tester.DragFrom(new Offset(100.0, 100.0), new Offset(0.0, 2000.0));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Changing settings")]
    public void ChangingSettings()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderObject painter = null!;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScrollConfiguration(
                behavior: new TestScrollBehavior1(),
                child: new CustomScrollView(
                    scrollDirection: Axis.Horizontal,
                    physics: new AlwaysScrollableScrollPhysics(),
                    reverse: true,
                    slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 20.0))]))));
        painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(5.0, 0.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Rotate(angle: Math.PI / 2.0).Circle(color: new Color(0x0A00FF00)));
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle().Circle());

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScrollConfiguration(
                behavior: new TestScrollBehavior2(),
                child: new CustomScrollView(
                    scrollDirection: Axis.Horizontal,
                    physics: new AlwaysScrollableScrollPhysics(),
                    slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 20.0))]))));
        painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(5.0, 0.0));
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Rotate(angle: Math.PI / 2.0).Circle(color: new Color(0x0A0000FF)).SaveRestore());
        PaintAssert.DoesNotPaint(painter, PaintPattern.Paints.Circle().Circle());
    }

    [Fact(DisplayName = "CustomScrollView overscroll indicator works if there is sliver before center")]
    public void CustomScrollViewOverscrollIndicatorWorksIfThereIsSliverBeforeCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        Key centerKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScrollConfiguration(
                behavior: new TestScrollBehavior2(),
                child: new CustomScrollView(
                    center: centerKey,
                    physics: new AlwaysScrollableScrollPhysics(),
                    slivers:
                    [
                        SliverList.Builder(
                            itemCount: 2,
                            itemBuilder: (context, index) => new Text($"First sliver {index}")),
                        SliverList.Builder(
                            key: centerKey,
                            itemCount: 5,
                            itemBuilder: (context, index) => new Text($"Second sliver {index}")),
                    ]))));

        Finds.Nothing(Find.Text("First sliver 1"));

        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 300.0));
        Finds.OneWidget(Find.Text("First sliver 1"));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        // The scroll offset and paint extend should cancel out each other.
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 0.0).Scale().Circle());
    }

    [Fact(DisplayName =
        "CustomScrollView overscroll indicator works well with [CustomScrollView.center] and "
        + "[OverscrollIndicatorNotification.paintOffset]")]
    public void CustomScrollViewOverscrollIndicatorWorksWellWithCustomScrollViewCenterAndOverscr()
    {
        using FrameworkDartTester tester = CreateTester();
        Key centerKey = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScrollConfiguration(
                behavior: new TestScrollBehavior2(),
                child: new NotificationListener<OverscrollIndicatorNotification>(
                    onNotification: notification =>
                    {
                        if (notification.Leading)
                        {
                            notification.PaintOffset = 50.0;
                        }
                        return false;
                    },
                    child: new CustomScrollView(
                        center: centerKey,
                        physics: new AlwaysScrollableScrollPhysics(),
                        slivers:
                        [
                            SliverList.Builder(
                                itemCount: 2,
                                itemBuilder: (context, index) => new Text($"First sliver {index}")),
                            SliverList.Builder(
                                key: centerKey,
                                itemCount: 5,
                                itemBuilder: (context, index) => new Text($"Second sliver {index}")),
                        ])))));

        Finds.Nothing(Find.Text("First sliver 1"));

        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        // offset will be magnified ten times
        Finds.OneWidget(Find.Text("First sliver 1"));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        // The OverscrollIndicator should respect the [OverscrollIndicatorNotification.paintOffset] setting.
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0).Scale().Circle());
    }

    [Fact(DisplayName = "The OverscrollIndicator should not overflow the scrollable view edge")]
    public void TheOverscrollIndicatorShouldNotOverflowTheScrollableViewEdge()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regressing test for https://github.com/flutter/flutter/issues/64149
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollIndicatorNotification>(
                onNotification: notification =>
                {
                    notification.PaintOffset = 50.0;
                    // both the leading and trailing indicator have a 50.0 pixels offset.
                    return false;
                },
                child: new CustomScrollView(slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2000.0))]))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0).Scale().Circle());
        // Reverse scroll (30 pixels), and the offset < notification.paintOffset.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, -30.0));
        tester.Pump();
        // The OverscrollIndicator should move with the CustomScrollView.
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0 - 30.0).Scale().Circle());

        // Reverse scroll (30+20 pixels) and offset == notification.paintOffset.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, -20.0));
        tester.Pump();
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0 - 50.0).Scale().Circle());

        // Reverse scroll (30+20+10 pixels) and offset > notification.paintOffset.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, -10.0));
        tester.Pump();
        // The OverscrollIndicator should not overflow the CustomScrollView's edge.
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0 - 50.0).Scale().Circle());

        tester.PumpAndSettle();
        // Finish the leading indicator.
        // trigger the trailing indicator
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, -200.0));
        PaintAssert.Paints(painter, PaintPattern.Paints.Scale(y: -1.0).Save().Translate(y: 50.0).Scale().Circle());

        // Reverse scroll (30 pixels), and the offset < notification.paintOffset.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, 30.0));
        tester.Pump();
        // The OverscrollIndicator should move with the CustomScrollView.
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Scale(y: -1.0).Save().Translate(y: 50.0 - 30.0).Scale().Circle());

        // Reverse scroll (30+20 pixels) and offset == notification.paintOffset.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, 20.0));
        tester.Pump();
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Scale(y: -1.0).Save().Translate(y: 50.0 - 50.0).Scale().Circle());

        // Reverse scroll (30+20+10 pixels) and offset > notification.paintOffset.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, 10.0));
        tester.Pump();
        // The OverscrollIndicator should not overflow the CustomScrollView's edge.
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Scale(y: -1.0).Save().Translate(y: 50.0 - 50.0).Scale().Circle());
    }

    [Fact(DisplayName = "[OverscrollIndicatorNotification.paintOffset] test Leading")]
    public void Leading()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollIndicatorNotification>(
                onNotification: notification =>
                {
                    if (notification.Leading)
                    {
                        notification.PaintOffset = 50.0;
                    }
                    return false;
                },
                child: new CustomScrollView(slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2000.0))]))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, 5.0));
        // The OverscrollIndicator should respect the [OverscrollIndicatorNotification.paintOffset] setting.
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0).Scale().Circle());
        // Reverse scroll direction.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, -30.0));
        tester.Pump();
        // The OverscrollIndicator should move with the CustomScrollView.
        PaintAssert.Paints(painter, PaintPattern.Paints.Save().Translate(y: 50.0 - 30.0).Scale().Circle());
    }

    [Fact(DisplayName = "[OverscrollIndicatorNotification.paintOffset] test Trailing")]
    public void Trailing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NotificationListener<OverscrollIndicatorNotification>(
                onNotification: notification =>
                {
                    if (!notification.Leading)
                    {
                        notification.PaintOffset = 50.0;
                    }
                    return false;
                },
                child: new CustomScrollView(slivers: [new SliverToBoxAdapter(child: new SizedBox(height: 2000.0))]))));
        RenderObject painter = tester.RenderObject<RenderObject>(Find.ByType<CustomPaint>());
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(200.0, -10000.0));
        tester.Pump();
        SlowDrag(tester, new Offset(200.0, 200.0), new Offset(0.0, -5.0));
        // The OverscrollIndicator should respect the [OverscrollIndicatorNotification.paintOffset] setting.
        PaintAssert.Paints(painter, PaintPattern.Paints.Scale(y: -1.0).Save().Translate(y: 50.0).Scale().Circle());
        // Reverse scroll direction.
        tester.DragFrom(new Offset(200.0, 200.0), new Offset(0.0, 30.0));
        tester.Pump();
        // The OverscrollIndicator should move with the CustomScrollView.
        PaintAssert.Paints(
            painter,
            PaintPattern.Paints.Scale(y: -1.0).Save().Translate(y: 50.0 - 30.0).Scale().Circle());
    }

    [Fact(DisplayName = "StretchingOverscrollIndicator does not crash when child is null")]
    public void StretchingOverscrollIndicatorDoesNotCrashWhenChildIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StretchingOverscrollIndicator(axisDirection: AxisDirection.Down)));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "StretchingOverscrollIndicator does not crash at zero area")]
    public void StretchingOverscrollIndicatorDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new StretchingOverscrollIndicator(
                axisDirection: AxisDirection.Down,
                child: new ListView())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<StretchingOverscrollIndicator>()));
    }

    private static void SlowDrag(FrameworkDartTester tester, Offset start, Offset offset)
    {
        TestGesture gesture = tester.StartGesture(start, kind: PointerDeviceKind.Touch);
        for (int index = 0; index < 10; index += 1)
        {
            gesture.MoveBy(offset);
            tester.Pump(TimeSpan.FromMilliseconds(20));
        }
        gesture.Up();
    }

    private sealed class TestScrollBehavior1 : ScrollBehavior
    {
        public TestScrollBehavior1()
        {
        }

        public override Widget BuildOverscrollIndicator(BuildContext context, Widget child, ScrollableDetails details)
        {
            return new GlowingOverscrollIndicator(
                axisDirection: details.Direction,
                color: new Color(0xFF00FF00),
                child: child);
        }
    }

    private sealed class TestScrollBehavior2 : ScrollBehavior
    {
        public TestScrollBehavior2()
        {
        }

        public override Widget BuildOverscrollIndicator(BuildContext context, Widget child, ScrollableDetails details)
        {
            return new GlowingOverscrollIndicator(
                axisDirection: details.Direction,
                color: new Color(0xFF0000FF),
                child: child);
        }
    }

    private sealed class TestScrollBehaviorNoGlow : ScrollBehavior
    {
        public TestScrollBehaviorNoGlow()
        {
        }

        public override Widget BuildOverscrollIndicator(BuildContext context, Widget child, ScrollableDetails details)
        {
            return child;
        }
    }
}
