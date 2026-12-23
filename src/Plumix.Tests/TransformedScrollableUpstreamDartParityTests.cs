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

// Dart parity source: flutter/packages/flutter/test/widgets/transformed_scrollable_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformedScrollableUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color KBlue = new Color(0xFF0000FF);

    private static readonly Color KRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "Scrollable scaled up")]
    public void ScrollableScaledUp()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new TestWidgetsApp(home: Transform.Scale(
            scale: 2.0,
            child: new Center(child: new SizedBox(
                width: 200.0,
                child: ListView.Builder(
                    controller: controller,
                    cacheExtent: 0.0,
                    itemBuilder: (context, index) => new Container(
                        height: 100.0,
                        color: index % 2 == 0 ? KBlue : KRed,
                        child: new Text($"Tile {index}"))))))));
        Assert.Equal(0.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -100.0));
        tester.Pump();
        Assert.Equal(50.0, controller.Offset);
        // 100.0 / 2.0
        tester.Drag(Find.ByType<ListView>(), new Offset(80.0, -70.0));
        tester.Pump();
        Assert.Equal(85.0, controller.Offset);
        // 50.0 + (70.0 / 2)
        tester.Drag(Find.ByType<ListView>(), new Offset(100.0, 0.0));
        tester.Pump();
        Assert.Equal(85.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 85.0));
        tester.Pump();
        Assert.Equal(42.5, controller.Offset);
    }

    [Fact(DisplayName = "Scrollable scaled down")]
    public void ScrollableScaledDown()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new TestWidgetsApp(home: Transform.Scale(
            scale: 0.5,
            child: new Center(child: new SizedBox(
                width: 200.0,
                child: ListView.Builder(
                    controller: controller,
                    cacheExtent: 0.0,
                    itemBuilder: (context, index) => new Container(
                        height: 100.0,
                        color: index % 2 == 0 ? KBlue : KRed,
                        child: new Text($"Tile {index}"))))))));
        Assert.Equal(0.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -100.0));
        tester.Pump();
        Assert.Equal(200.0, controller.Offset);
        // 100.0 * 2.0
        tester.Drag(Find.ByType<ListView>(), new Offset(80.0, -70.0));
        tester.Pump();
        Assert.Equal(340.0, controller.Offset);
        // 200.0 + (70.0 * 2)
        tester.Drag(Find.ByType<ListView>(), new Offset(100.0, 0.0));
        tester.Pump();
        Assert.Equal(340.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, 170.0));
        tester.Pump();
        Assert.Equal(0.0, controller.Offset);
    }

    [Fact(DisplayName = "Scrollable rotated 90 degrees")]
    public void ScrollableRotated90Degrees()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new TestWidgetsApp(home: Transform.Rotate(
            angle: Math.PI / 2.0,
            child: new Center(child: new SizedBox(
                width: 200.0,
                child: ListView.Builder(
                    controller: controller,
                    cacheExtent: 0.0,
                    itemBuilder: (context, index) => new Container(
                        height: 100.0,
                        color: index % 2 == 0 ? KBlue : KRed,
                        child: new Text($"Tile {index}"))))))));
        Assert.Equal(0.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(100.0, 0.0));
        tester.Pump();
        Assert.Equal(100.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(0.0, -100.0));
        tester.Pump();
        Assert.Equal(100.0, controller.Offset);

        tester.Drag(Find.ByType<ListView>(), new Offset(-70.0, -50.0));
        tester.Pump();
        Assert.Equal(30.0, controller.Offset);
    }

    [Fact(DisplayName = "Perspective transform on scrollable")]
    public void PerspectiveTransformOnScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();

        tester.PumpWidget(new TestWidgetsApp(home: new Transform(
            transform: DartMatchers.Also(
                Matrix4.Identity(),
                it =>
                {
                    it.SetEntry(3, 2, 0.001);
                    it.RotateX(Math.PI / 4.0);
                }),
            child: new Center(child: new SizedBox(
                width: 200.0,
                child: ListView.Builder(
                    controller: controller,
                    cacheExtent: 0.0,
                    itemBuilder: (context, index) => new Container(
                        height: 100.0,
                        color: index % 2 == 0 ? KBlue : KRed,
                        child: new Text($"Tile {index}"))))))));
        Assert.Equal(0.0, controller.Offset);

        // We want to test that the point in the ListView that the finger touches
        // on the screen stays under the finger as the finger scrolls the ListView
        // in vertical direction. For this, we pick a point in the ListView (here
        // the center of Tile 5) and calculate its position in the coordinate space
        // of the screen. We then place our finger on that point and drag that
        // point up in vertical direction. After the scroll activity is done,
        // we verify that - in the coordinate space of the screen (!) - the point
        // has moved the same distance as the finger. Due to the perspective
        // transform the point will have moved more distance in the *local*
        // coordinate system of the ListView.
        // Calculate where the center of Tile 5 is located in the coordinate
        // space of the screen. We cannot use `tester.getCenter` because it
        // does not properly remove the perspective component from the transform
        // to give us the place on the screen at which we need to touch the screen
        // to have the center of Tile 5 directly under our finger.
        RenderBox tile5 = tester.RenderObject<RenderBox>(Find.Text("Tile 5"));
        Offset pointOnScreenStart = MatrixUtils.TransformPoint(
            PointerEvent.RemovePerspectiveTransform(tile5.GetTransformTo(null)),
            tile5.Size.Center(Offset.Zero));

        // Place the finger on the tracked point and move the finger upwards for
        // 50 pixels to scroll the ListView (the ListView's scroll offset will
        // move more then 50 pixels due to the perspective transform).
        tester.DragFrom(pointOnScreenStart, new Offset(0.0, -50.0));
        tester.Pump();

        // Get the new position of the tracked point in the screen's coordinate
        // system.
        Offset pointOnScreenEnd = MatrixUtils.TransformPoint(
            PointerEvent.RemovePerspectiveTransform(tile5.GetTransformTo(null)),
            tile5.Size.Center(Offset.Zero));

        // The tracked point (in the coordinate space of the screen) and the finger
        // should have moved the same vertical distance over the screen.
        Assert.Equal(50.0, pointOnScreenStart.Dy - pointOnScreenEnd.Dy, 0.00001);

        // While the point traveled the same distance as the finger in the
        // coordinate space of the screen, the scroll view actually moved far more
        // pixels in its local coordinate system due to the perspective transform.
        Assert.True(controller.Offset > 100);
    }
}
