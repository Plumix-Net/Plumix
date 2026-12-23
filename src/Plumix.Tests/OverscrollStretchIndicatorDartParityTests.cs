using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/overscroll_stretch_indicator_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverscrollStretchIndicatorDartParityTests
{
    private static Widget BuildTest(
        GlobalKey box1Key,
        GlobalKey box2Key,
        GlobalKey box3Key,
        ScrollController controller,
        Axis axis = Axis.Vertical,
        bool reverse = false,
        TextDirection textDirection = TextDirection.Ltr,
        double boxHeight = 250.0,
        double boxWidth = 300.0,
        ScrollPhysics? physics = null)
    {
        AxisDirection axisDirection = default;
        switch (axis)
        {
            case Axis.Horizontal:
            {
                axisDirection = textDirection switch
                {
                    TextDirection.Rtl => reverse ? AxisDirection.Right : AxisDirection.Left,
                    TextDirection.Ltr => reverse ? AxisDirection.Left : AxisDirection.Right,
                };
                break;
            }
            case Axis.Vertical:
            {
                axisDirection = reverse ? AxisDirection.Up : AxisDirection.Down;
                break;
            }
        }

        return new Directionality(
            textDirection: textDirection,
            child: new MediaQuery(
                data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(overscroll: false),
                    child: new StretchingOverscrollIndicator(
                        axisDirection: axisDirection,
                        child: new CustomScrollView(
                            physics: physics,
                            reverse: reverse,
                            scrollDirection: axis,
                            controller: controller,
                            slivers:
                            [
                                new SliverToBoxAdapter(child: new Container(
                                    color: new Color(0xD0FF0000),
                                    key: box1Key,
                                    height: boxHeight,
                                    width: boxWidth)),
                                new SliverToBoxAdapter(child: new Container(
                                    color: new Color(0xFFFFFF00),
                                    key: box2Key,
                                    height: boxHeight,
                                    width: boxWidth)),
                                new SliverToBoxAdapter(child: new Container(
                                    color: new Color(0xFF6200EA),
                                    key: box3Key,
                                    height: boxHeight,
                                    width: boxWidth)),
                            ])))));
    }

    private static StretchEffect FindStretchEffect(FrameworkDartTester tester)
    {
        return tester.Widget<StretchEffect>(Find.ByType<StretchEffect>());
    }

    [Fact(DisplayName = "Stretch overscroll will do nothing when axes do not match")]
    public void StretchOverscrollWillDoNothingWhenAxesDoNotMatch()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(overscroll: false),
                    child: new StretchingOverscrollIndicator(
                        axisDirection: AxisDirection.Right,
                        child: new CustomScrollView(
                            controller: controller,
                            slivers:
                            [
                                new SliverToBoxAdapter(child: new Container(
                                    color: new Color(0xD0FF0000),
                                    key: box1Key,
                                    height: 250.0)),
                                new SliverToBoxAdapter(child: new Container(
                                    color: new Color(0xFFFFFF00),
                                    key: box2Key,
                                    height: 250.0,
                                    width: 300.0)),
                            ]))))));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start, no stretching occurs.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(250.0, box2.LocalToGlobal(Offset.Zero).Dy);

        gesture.Up();
        tester.PumpAndSettle();

        // Overscroll released
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Stretch overscroll vertically")]
    public void StretchOverscrollVertically()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));
        _ = 0 /* golden 'overscroll_stretch.vertical.start.png' */;

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy > 255.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy > 510.0);
        _ = 0 /* golden 'overscroll_stretch.vertical.start.stretched.png' */;

        gesture.Up();
        tester.PumpAndSettle();

        // Stretch released back to the start
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        // Jump to end of the list
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(150.0, controller.Offset);
        Assert.Equal(-150.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(100.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(350.0, box3.LocalToGlobal(Offset.Zero).Dy);
        _ = 0 /* golden 'overscroll_stretch.vertical.end.png' */;

        gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the end
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dy < -165);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy < 90.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy < 350.0);
        _ = 0 /* golden 'overscroll_stretch.vertical.end.stretched.png' */;

        gesture.Up();
        tester.PumpAndSettle();

        // Stretch released back
        Assert.Equal(-150.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(100.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(350.0, box3.LocalToGlobal(Offset.Zero).Dy);
    }

    [Fact(DisplayName = "Stretch overscroll works in reverse - vertical")]
    public void StretchOverscrollWorksInReverseVertical()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller, reverse: true));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(new Offset(0.0, 350.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 100.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, -150.0), box3.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dy < 350.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy < 100.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy < -150.0);
        _ = 0 /* golden 'overscroll_stretch.vertical.reverse.png' */;
    }

    [Fact(DisplayName = "Stretch overscroll works in reverse - horizontal")]
    public void StretchOverscrollWorksInReverseHorizontal()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller, axis: Axis.Horizontal, reverse: true));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(new Offset(500.0, 0.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(200.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(-100.0, 0.0), box3.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll
        gesture.MoveBy(new Offset(-200.0, 0.0));
        tester.PumpAndSettle();
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dx < 500.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx < 200.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx < -100.0);
        _ = 0 /* golden 'overscroll_stretch.horizontal.reverse.png' */;
    }

    [Fact(DisplayName = "Stretch overscroll works in reverse - horizontal - RTL")]
    public void StretchOverscrollWorksInReverseHorizontalRTL()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(
            box1Key,
            box2Key,
            box3Key,
            controller,
            axis: Axis.Horizontal,
            reverse: true,
            textDirection: TextDirection.Rtl));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(300.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 0.0), box3.LocalToGlobal(Offset.Zero));
        _ = 0 /* golden 'overscroll_stretch.horizontal.reverse.rtl.start.png' */;

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start
        gesture.MoveBy(new Offset(200.0, 0.0));
        tester.PumpAndSettle();

        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx > 305.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx > 610.0);
        _ = 0 /* golden 'overscroll_stretch.horizontal.reverse.rtl.start.stretched.png' */;

        gesture.Up();
        tester.PumpAndSettle();

        // Stretch released back to the start
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(300.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 0.0), box3.LocalToGlobal(Offset.Zero));

        // Jump to end of the list
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(100.0, controller.Offset);
        Assert.Equal(-100.0, box1.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(200.0, box2.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(500.0, box3.LocalToGlobal(Offset.Zero).Dx);
        _ = 0 /* golden 'overscroll_stretch.horizontal.reverse.rtl.end.png' */;

        gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the end
        gesture.MoveBy(new Offset(-200.0, 0.0));
        tester.PumpAndSettle();
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dx < -116.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx < 190.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx < 500.0);
        _ = 0 /* golden 'overscroll_stretch.horizontal.reverse.rtl.end.stretched.png' */;

        gesture.Up();
        tester.PumpAndSettle();

        // Stretch released back
        Assert.Equal(-100.0, box1.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(200.0, box2.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(500.0, box3.LocalToGlobal(Offset.Zero).Dx);
    }

    [Fact(DisplayName = "Stretch overscroll horizontally")]
    public void StretchOverscrollHorizontally()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller, axis: Axis.Horizontal));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(300.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 0.0), box3.LocalToGlobal(Offset.Zero));
        _ = 0 /* golden 'overscroll_stretch.horizontal.start.png' */;

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start
        gesture.MoveBy(new Offset(200.0, 0.0));
        tester.PumpAndSettle();
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx > 305.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx > 610.0);
        _ = 0 /* golden 'overscroll_stretch.horizontal.start.stretched.png' */;

        gesture.Up();
        tester.PumpAndSettle();

        // Stretch released back to the start
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(300.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(600.0, 0.0), box3.LocalToGlobal(Offset.Zero));

        // Jump to end of the list
        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.PumpAndSettle();
        Assert.Equal(100.0, controller.Offset);
        Assert.Equal(-100.0, box1.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(200.0, box2.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(500.0, box3.LocalToGlobal(Offset.Zero).Dx);
        _ = 0 /* golden 'overscroll_stretch.horizontal.end.png' */;

        gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the end
        gesture.MoveBy(new Offset(-200.0, 0.0));
        tester.PumpAndSettle();
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dx < -116.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx < 190.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx < 500.0);
        _ = 0 /* golden 'overscroll_stretch.horizontal.end.stretched.png' */;

        gesture.Up();
        tester.PumpAndSettle();

        // Stretch released back
        Assert.Equal(-100.0, box1.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(200.0, box2.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(500.0, box3.LocalToGlobal(Offset.Zero).Dx);
    }

    [Fact(DisplayName = "Stretch overscroll horizontally RTL")]
    public void StretchOverscrollHorizontallyRTL()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(
            box1Key,
            box2Key,
            box3Key,
            controller,
            axis: Axis.Horizontal,
            textDirection: TextDirection.Rtl));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(new Offset(500.0, 0.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(200.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(-100.0, 0.0), box3.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll
        gesture.MoveBy(new Offset(-200.0, 0.0));
        tester.PumpAndSettle();
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dx < 500.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx < 200.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx < -100.0);
        _ = 0 /* golden 'overscroll_stretch.horizontal.rtl.png' */;
    }

    [Fact(DisplayName = "Disallow stretching overscroll")]
    public void DisallowStretchingOverscroll()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        double indicatorNotification = 0.0;
        tester.PumpWidget(new NotificationListener<OverscrollIndicatorNotification>(
            onNotification: notification =>
            {
                notification.DisallowIndicator();
                indicatorNotification += 1.0;
                return false;
            },
            child: BuildTest(box1Key, box2Key, box3Key, controller)));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, indicatorNotification);
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start, should not stretch
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Assert.Equal(1.0, indicatorNotification);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Disallow stretching overscroll during a fling")]
    public void DisallowStretchingOverscrollDuringAFling()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        double indicatorNotification = 0.0;
        tester.PumpWidget(new NotificationListener<OverscrollIndicatorNotification>(
            onNotification: notification =>
            {
                notification.DisallowIndicator();
                indicatorNotification += 1.0;
                return false;
            },
            child: BuildTest(box1Key, box2Key, box3Key, controller)));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        Assert.Equal(0.0, indicatorNotification);

        controller.JumpTo(controller.Position.MaxScrollExtent);
        tester.Pump();

        IDrag drag = controller.Position.Drag(new DragStartDetails(), () => { });
        drag.Update(new DragUpdateDetails(
            GlobalPosition: Offset.Zero,
            LocalPosition: Offset.Zero,
            Delta: new Offset(0.0, -5000.0),
            PrimaryDelta: -5000.0));
        drag.End(new DragEndDetails(
            velocity: new Velocity(PixelsPerSecond: new Offset(0.0, -5000.0)),
            primaryVelocity: -5000.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));

        Assert.Equal(1.0, indicatorNotification);
        Assert.Equal(0.0, FindStretchEffect(tester).StretchStrength);
    }

    [Fact(DisplayName = "Disallowed stretch does not persist into a new scroll sequence")]
    public void DisallowedStretchDoesNotPersistIntoANewScrollSequence()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        bool disallowStretch = true;
        double indicatorNotification = 0.0;
        tester.PumpWidget(new NotificationListener<OverscrollIndicatorNotification>(
            onNotification: notification =>
            {
                if (disallowStretch)
                {
                    notification.DisallowIndicator();
                }
                indicatorNotification += 1.0;
                return false;
            },
            child: BuildTest(box1Key, box2Key, box3Key, controller)));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        Assert.Equal(0.0, indicatorNotification);

        TestGesture disallowedGesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        disallowedGesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        disallowedGesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(1.0, indicatorNotification);
        Assert.Equal(0.0, FindStretchEffect(tester).StretchStrength);

        disallowStretch = false;
        controller.JumpTo(controller.Position.MaxScrollExtent / 2.0);
        tester.Pump();

        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -50.0), 10000.0);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(2.0, indicatorNotification);
        Assert.NotEqual(0.0, FindStretchEffect(tester).StretchStrength);
    }

    [Fact(DisplayName = "Stretch does not overflow bounds of container")]
    public void StretchDoesNotOverflowBoundsOfContainer()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/90197
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(overscroll: false),
                    child: new Column(
                        children:
                        [
                            new StretchingOverscrollIndicator(
                                axisDirection: AxisDirection.Down,
                                child: new SizedBox(
                                    height: 300.0,
                                    child: ListView.Builder(
                                        itemCount: 20,
                                        itemBuilder: (context, index) => new Padding(
                                            insets: EdgeInsets.All(10.0),
                                            child: new Text($"Index {index}"))))),
                            new Opacity(
                                opacity: 0.5,
                                child: new Container(color: new Color(0xD0FF0000), height: 100.0)),
                        ])))));

        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(51.0, tester.GetCenter(Find.Text("Index 1")).Dy);

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > 0);
        // Image should not show the text overlapping the red area below the list.
        _ = 0 /* golden 'overscroll_stretch.no_overflow.png' */;

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Clip behavior is updated as needed")]
    public void ClipBehaviorIsUpdatedAsNeeded()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/97867
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(overscroll: false),
                    child: new Column(
                        children:
                        [
                            new StretchingOverscrollIndicator(
                                axisDirection: AxisDirection.Down,
                                child: new SizedBox(
                                    height: 300.0,
                                    child: ListView.Builder(
                                        itemCount: 20,
                                        itemBuilder: (context, index) => new Padding(
                                            insets: EdgeInsets.All(10.0),
                                            child: new Text($"Index {index}"))))),
                            new Opacity(
                                opacity: 0.5,
                                child: new Container(color: new Color(0xD0FF0000), height: 100.0)),
                        ])))));

        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(51.0, tester.GetCenter(Find.Text("Index 1")).Dy);
        RenderClipRect renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Currently not clipping
        Assert.Equal(Clip.None, renderClip.ClipBehavior);

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > 0);
        renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Now clipping
        Assert.Equal(Clip.HardEdge, renderClip.ClipBehavior);

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "clipBehavior parameter updates overscroll clipping behavior")]
    public void ClipBehaviorParameterUpdatesOverscrollClippingBehavior()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/103491
        Widget BuildFrame(Clip clipBehavior)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new ScrollConfiguration(
                        behavior: new ScrollBehavior().CopyWith(overscroll: false),
                        child: new Column(
                            children:
                            [
                                new StretchingOverscrollIndicator(
                                    axisDirection: AxisDirection.Down,
                                    clipBehavior: clipBehavior,
                                    child: new SizedBox(
                                        height: 300.0,
                                        child: ListView.Builder(
                                            itemCount: 20,
                                            itemBuilder: (context, index) => new Padding(
                                                insets: EdgeInsets.All(10.0),
                                                child: new Text($"Index {index}"))))),
                                new Opacity(
                                    opacity: 0.5,
                                    child: new Container(color: new Color(0xD0FF0000), height: 100.0)),
                            ]))));
        }

        tester.PumpWidget(BuildFrame(Clip.None));

        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(51.0, tester.GetCenter(Find.Text("Index 1")).Dy);
        RenderClipRect renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Currently not clipping
        Assert.Equal(Clip.None, renderClip.ClipBehavior);

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start.
        gesture.MoveBy(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > 0);
        renderClip = tester.AllRenderObjects.OfType<RenderClipRect>().First();
        // Now clipping
        Assert.Equal(Clip.None, renderClip.ClipBehavior);

        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Stretch limit")]
    public void StretchLimit()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/99264
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(overscroll: false),
                    child: new StretchingOverscrollIndicator(
                        axisDirection: AxisDirection.Down,
                        child: new SizedBox(
                            height: 300.0,
                            child: ListView.Builder(
                                itemCount: 20,
                                itemBuilder: (context, index) => new Padding(
                                    insets: EdgeInsets.All(10.0),
                                    child: new Text($"Index {index}")))))))));
        const double maxStretchLocation = 52.63178407049861;

        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(51.0, tester.GetCenter(Find.Text("Index 1")).Dy);

        TestGesture pointer = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Overscroll beyond the limit (the viewport is 600.0).
        pointer.MoveBy(new Offset(0.0, 610.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(maxStretchLocation, tester.GetCenter(Find.Text("Index 1")).Dy);

        pointer = tester.StartGesture(tester.GetCenter(Find.Text("Index 1")), kind: PointerDeviceKind.Touch);
        // Overscroll way way beyond the limit
        pointer.MoveBy(new Offset(0.0, 1000.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(maxStretchLocation, tester.GetCenter(Find.Text("Index 1")).Dy);

        pointer.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Multiple pointers will not exceed stretch limit")]
    public void MultiplePointersWillNotExceedStretchLimit()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/99264
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(),
                child: new ScrollConfiguration(
                    behavior: new ScrollBehavior().CopyWith(overscroll: false),
                    child: new StretchingOverscrollIndicator(
                        axisDirection: AxisDirection.Down,
                        child: new SizedBox(
                            height: 300.0,
                            child: ListView.Builder(
                                itemCount: 20,
                                itemBuilder: (context, index) => new Padding(
                                    insets: EdgeInsets.All(10.0),
                                    child: new Text($"Index {index}")))))))));
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(51.0, tester.GetCenter(Find.Text("Index 1")).Dy);

        TestGesture pointer1 = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start.
        pointer1.MoveBy(new Offset(0.0, 210.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        double lastStretchedLocation = tester.GetCenter(Find.Text("Index 1")).Dy;
        Assert.True(lastStretchedLocation > 51.0);

        TestGesture pointer2 = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Add overscroll from an additional pointer
        pointer2.MoveBy(new Offset(0.0, 210.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > lastStretchedLocation);
        lastStretchedLocation = tester.GetCenter(Find.Text("Index 1")).Dy;

        TestGesture pointer3 = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Add overscroll from an additional pointer, exceeding the max stretch (600)
        pointer3.MoveBy(new Offset(0.0, 210.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.True(tester.GetCenter(Find.Text("Index 1")).Dy > lastStretchedLocation);
        lastStretchedLocation = tester.GetCenter(Find.Text("Index 1")).Dy;

        TestGesture pointer4 = tester.StartGesture(
            tester.GetCenter(Find.Text("Index 1")),
            kind: PointerDeviceKind.Touch);
        // Since we have maxed out the overscroll, it should not have stretched
        // further, regardless of the number of pointers.
        pointer4.MoveBy(new Offset(0.0, 210.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Index 1"));
        Assert.Equal(lastStretchedLocation, tester.GetCenter(Find.Text("Index 1")).Dy);

        pointer1.Up();
        pointer2.Up();
        pointer3.Up();
        pointer4.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Stretch overscroll vertically, change direction mid scroll")]
    public void StretchOverscrollVerticallyChangeDirectionMidScroll()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(
            box1Key,
            box2Key,
            box3Key,
            controller,
            boxHeight: 100.0,
            physics: new AlwaysScrollableScrollPhysics()));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 100.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 200.0), box3.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start
        gesture.MoveBy(new Offset(0.0, 600.0));
        tester.PumpAndSettle();

        // The boxes should now be at different locations because of the scaling.
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy > 103.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy > 206.0);

        // Move the pointer up a miniscule amount to trigger a directional change.
        gesture.MoveBy(new Offset(0.0, -20.0));
        tester.PumpAndSettle();

        // The boxes should remain roughly at the same locations, since the pointer
        // didn't move far.
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy > 103.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy > 206.0);

        // Now make the pointer overscroll to the end
        gesture.MoveBy(new Offset(0.0, -1200.0));
        tester.PumpAndSettle();

        Assert.True(box1.LocalToGlobal(Offset.Zero).Dy < -19.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy < 85.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy < 188.0);

        // Release the pointer
        gesture.Up();
        tester.PumpAndSettle();

        // Now the boxes should be back to their original locations.
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 100.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 200.0), box3.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Stretch overscroll horizontally, change direction mid scroll")]
    public void StretchOverscrollHorizontallyChangeDirectionMidScroll()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(
            box1Key,
            box2Key,
            box3Key,
            controller,
            boxWidth: 100.0,
            physics: new AlwaysScrollableScrollPhysics(),
            axis: Axis.Horizontal));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(100.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(200.0, 0.0), box3.LocalToGlobal(Offset.Zero));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll the start
        gesture.MoveBy(new Offset(600.0, 0.0));
        tester.PumpAndSettle();

        // The boxes should now be at different locations because of the scaling.
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx > 102.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx > 205.0);

        // Move the pointer up a miniscule amount to trigger a directional change.
        gesture.MoveBy(new Offset(-20.0, 0.0));
        tester.PumpAndSettle();

        // The boxes should remain roughly at the same locations, since the pointer
        // didn't move far.
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx > 102.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx > 205.0);

        // Now make the pointer overscroll to the end
        gesture.MoveBy(new Offset(-1200.0, 0.0));
        tester.PumpAndSettle();

        Assert.True(box1.LocalToGlobal(Offset.Zero).Dx < -19.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dx < 85.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dx < 188.0);

        // Release the pointer
        gesture.Up();
        tester.PumpAndSettle();

        // Now the boxes should be back to their original locations.
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(100.0, 0.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(200.0, 0.0), box3.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "Fling toward the trailing edge causes stretch toward the leading edge")]
    public void FlingTowardTheTrailingEdgeCausesStretchTowardTheLeadingEdge()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -50.0), 10000.0);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // The boxes should now be at different locations because of the scaling.
        Assert.Equal(150.0, controller.Offset);
        Assert.True(box1.LocalToGlobal(Offset.Zero).Dy < -160.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy < 93.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy < 347.0);

        tester.PumpAndSettle();

        // The boxes should now be at their final position.
        Assert.Equal(150.0, controller.Offset);
        Assert.Equal(-150.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(100.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(350.0, box3.LocalToGlobal(Offset.Zero).Dy);
    }

    [Fact(DisplayName = "Fling toward the leading edge causes stretch toward the trailing edge")]
    public void FlingTowardTheLeadingEdgeCausesStretchTowardTheTrailingEdge()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        // We fling to the trailing edge and let it settle.
        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle();

        // We are now at the trailing edge
        Assert.Equal(150.0, controller.Offset);
        Assert.Equal(-150.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(100.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(350.0, box3.LocalToGlobal(Offset.Zero).Dy);

        // Now fling to the leading edge
        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, 50.0), 10000.0);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // The boxes should now be at different locations because of the scaling.
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy > 250.9);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy > 500.9);

        tester.PumpAndSettle();

        // The boxes should now be at their final position.
        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(0.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(250.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(500.0, box3.LocalToGlobal(Offset.Zero).Dy);
    }

    [Fact(DisplayName = "changing scroll direction during recede animation will not change the stretch direction")]
    public void ChangingScrollDirectionDuringRecedeAnimationWillNotChangeTheStretchDirection()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller, boxHeight: 205.0));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        // Fling to the trailing edge
        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle();

        Assert.Equal(-15.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(190.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(395.0, box3.LocalToGlobal(Offset.Zero).Dy);

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll to the trailing edge
        gesture.MoveBy(new Offset(0.0, -200.0));
        tester.PumpAndSettle();

        Assert.True(box1.LocalToGlobal(Offset.Zero).Dy < -25.0);
        Assert.True(box2.LocalToGlobal(Offset.Zero).Dy < 185.0);
        Assert.True(box3.LocalToGlobal(Offset.Zero).Dy < 392.0);

        // This will trigger the recede animation
        // The y offset of the boxes should be increasing, since the boxes were stretched
        // toward the leading edge.
        gesture.MoveBy(new Offset(0.0, 150.0));
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // Explicitly check that the box1 offset is not 0.0, since this would probably mean that
        // the stretch direction is wrong.
        Assert.NotEqual(0.0, FindStretchEffect(tester).StretchStrength);

        gesture.Up();
        tester.Pump(TimeSpan.FromMilliseconds(100));

        // At this point, the stretchStrength should be close to 0.
        Assert.True(Math.Abs(FindStretchEffect(tester).StretchStrength) < 0.01);

        tester.PumpAndSettle();

        // The recede animation is done now, we should now be at the leading edge.
        Assert.Equal(0.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(205.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(410.0, box3.LocalToGlobal(Offset.Zero).Dy);
    }

    [Fact(DisplayName = "Stretch overscroll only uses image filter during stretch effect")]
    public void StretchOverscrollOnlyUsesImageFilterDuringStretchEffect()
    {
        using var tester = new FrameworkDartTester();
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller, axis: Axis.Horizontal));

        Assert.DoesNotContain(tester.Layers, x => x is ImageFilterLayer);

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<CustomScrollView>()),
            kind: PointerDeviceKind.Touch);
        // Overscroll
        gesture.MoveBy(new Offset(200.0, 0.0));
        tester.PumpAndSettle();

        Assert.Contains(tester.Layers, x => x is ImageFilterLayer);
    }

    [Fact(DisplayName = "Stretching animation completes after fling under scroll physics with high friction")]
    public void StretchingAnimationCompletesAfterFlingUnderScrollPhysicsWithHighFriction()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/146277
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        OverscrollNotification overscrollNotification = null!;
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(new NotificationListener<OverscrollNotification>(
            child: BuildTest(box1Key, box2Key, box3Key, controller, physics: new HighFrictionClampingScrollPhysics()),
            onNotification: notification =>
            {
                overscrollNotification = notification;
                return false;
            }));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        // We fling to the trailing edge and let it settle.
        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -50.0), 10000.0);
        tester.PumpAndSettle(TimeSpan.FromMilliseconds(300));

        // We are now at the trailing edge
        Assert.True(overscrollNotification.Velocity < 25);
        Assert.Equal(150.0, controller.Offset);
        Assert.Equal(-150.0, box1.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(100.0, box2.LocalToGlobal(Offset.Zero).Dy);
        Assert.Equal(350.0, box3.LocalToGlobal(Offset.Zero).Dy);
    }

    [Fact(DisplayName = "Fling overscroll triggers stretching animation correctly")]
    public void FlingOverscrollTriggersStretchingAnimationCorrectly()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/169659
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(Offset.Zero, box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 250.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 500.0), box3.LocalToGlobal(Offset.Zero));

        // Simulates a fast and short user fling.
        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, 50.0), 1000.0);

        // Records the current stretch strength of the StretchEffect widget
        // before pumping additional frames, so it can be compared later
        // to verify that the stretch increases after the fling.
        double progressStrength = FindStretchEffect(tester).StretchStrength;

        tester.PumpFrames(tester.Widget<Widget>(Find.ByType<Directionality>()), TimeSpan.FromMilliseconds(50));

        // Verifies that the stretchStrength has increased compared to the
        // previously recorded value, ensuring the fling triggers stretching.
        Assert.True(FindStretchEffect(tester).StretchStrength > progressStrength);

        tester.PumpAndSettle();
        Assert.Equal(0.0, Math.Abs(FindStretchEffect(tester).StretchStrength));
    }

    [Fact(DisplayName = "Fling overscroll triggers stretching animation correctly in reverse")]
    public void FlingOverscrollTriggersStretchingAnimationCorrectlyInReverse()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/169659
        var box1Key = new LabeledGlobalKey<State>(null);
        var box2Key = new LabeledGlobalKey<State>(null);
        var box3Key = new LabeledGlobalKey<State>(null);
        var controller = new ScrollController();
        tester.AddTearDown(controller.Dispose);

        tester.PumpWidget(BuildTest(box1Key, box2Key, box3Key, controller, reverse: true));

        Finds.OneWidget(Find.ByType<StretchingOverscrollIndicator>());
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(box1Key));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(box2Key));
        RenderBox box3 = tester.RenderObject<RenderBox>(Find.ByKey(box3Key));

        Assert.Equal(0.0, controller.Offset);
        Assert.Equal(new Offset(0.0, 350.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, 100.0), box2.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(0.0, -150.0), box3.LocalToGlobal(Offset.Zero));

        // Simulates a fast and short user fling.
        tester.Fling(Find.ByType<CustomScrollView>(), new Offset(0.0, -50.0), 1000.0);

        // Records the current stretch strength of the StretchEffect widget
        // before pumping additional frames, so it can be compared later
        // to verify that the stretch increases after the fling.
        double progressStrength = FindStretchEffect(tester).StretchStrength;

        tester.PumpFrames(tester.Widget<Widget>(Find.ByType<Directionality>()), TimeSpan.FromMilliseconds(50));

        // Verifies that the stretchStrength has increased compared to the
        // previously recorded value, ensuring the fling triggers stretching.
        Assert.True(FindStretchEffect(tester).StretchStrength < progressStrength);

        tester.PumpAndSettle();
        Assert.Equal(0.0, Math.Abs(FindStretchEffect(tester).StretchStrength));
    }

    private sealed class HighFrictionClampingScrollPhysics : ScrollPhysics
    {
        public HighFrictionClampingScrollPhysics(ScrollPhysics? parent = null) : base(parent: parent)
        {
        }

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor)
        {
            return new HighFrictionClampingScrollPhysics(parent: BuildParent(ancestor));
        }

        public override Simulation? CreateBallisticSimulation(IScrollMetrics position, double velocity)
        {
            return new ClampingScrollSimulation(
                position: position.Pixels,
                velocity: velocity,
                friction: 0.94,
                tolerance: ToleranceFor(position));
        }
    }
}
