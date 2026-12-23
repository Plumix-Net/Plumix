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

// Dart parity source: flutter/packages/flutter/test/widgets/list_wheel_scroll_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ListWheelScrollViewUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "viewport transformation Center child is magnified")]
    public void CenterChildIsMagnified()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RepaintBoundary(
                key: new ValueKey<string>("list_wheel_scroll_view"),
                child: new ListWheelScrollView(
                    useMagnifier: true,
                    magnification: 2.0,
                    itemExtent: 50.0,
                    children: Enumerable.Range(0, 10).Select<int, Widget>(index => new Placeholder()).ToList()))));

        _ = 0 /* golden 'list_wheel_scroll_view.center_child.magnified.png' */;
    }

    [Fact(DisplayName = "viewport transformation Curve the wheel to the left")]
    public void CurveTheWheelToTheLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController(initialScrollOffset: 300.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RepaintBoundary(
                key: new ValueKey<string>("list_wheel_scroll_view"),
                child: new ListWheelScrollView(
                    controller: controller,
                    offAxisFraction: 0.5,
                    itemExtent: 50.0,
                    children: Enumerable.Range(0, 32).Select<int, Widget>(index => new Placeholder()).ToList()))));

        _ = 0 /* golden 'list_wheel_scroll_view.curved_wheel.left.png' */;
    }

    [Fact(DisplayName = "scroll notifications onSelectedItemChanged with new change reporting behavior")]
    public void OnSelectedItemChangedWithNewChangeReportingBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> selectedItems = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListWheelScrollView(
                itemExtent: 100.0,
                onSelectedItemChanged: index => selectedItems.Add(index),
                changeReportingBehavior: ChangeReportingBehavior.OnScrollEnd,
                children: Enumerable.Range(0, 10).Select<int, Widget>(index => new Placeholder()).ToList())));

        TestGesture scrollGesture = tester.StartGesture(new Offset(10.0, 10.0), kind: PointerDeviceKind.Touch);
        // Item 0 is still closest to the center. No updates.
        scrollGesture.MoveBy(new Offset(0.0, -49.0));
        Assert.True(selectedItems.Count == 0);

        // Now item 1 is closest to the center.
        scrollGesture.MoveBy(new Offset(0.0, -1.0));
        Assert.Equal((int[])[], selectedItems);

        // Now item 1 is still closest to the center for another full itemExtent (100px).
        scrollGesture.MoveBy(new Offset(0.0, -99.0));
        Assert.Equal((int[])[], selectedItems);

        scrollGesture.MoveBy(new Offset(0.0, -1.0));
        scrollGesture.Up();
        Assert.Equal((int[])[2], selectedItems);

        scrollGesture.Down(new Offset(10.0, 10.0));
        scrollGesture.MoveBy(new Offset(0.0, 100.0));
        Assert.Equal((int[])[2], selectedItems);

        scrollGesture.Up();
        Assert.Equal((int[])[2, 1], selectedItems);
    }
}
