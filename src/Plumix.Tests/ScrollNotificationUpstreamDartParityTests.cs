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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_notification_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollNotificationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ScrollNotifications bubble past app widget tree")]
    public void ScrollNotificationsBubblePastAppWidgetTree()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Type> notificationTypes = [];

        tester.PumpWidget(new TestWidgetsApp(home: new NotificationListener<ScrollNotification>(
            onNotification: value =>
            {
                notificationTypes.Add(value.GetType());
                return false;
            },
            child: SizedBox.Expand(child: new SingleChildScrollView(
                dragStartBehavior: DragStartBehavior.Down,
                child: new SizedBox(
                    height: 1200.0,
                    child: new Container(
                        padding: EdgeInsets.All(50.0),
                        child: new SingleChildScrollView(
                            dragStartBehavior: DragStartBehavior.Down,
                            child: new SizedBox(height: 1200.0)))))))));

        TestGesture gesture = tester.StartGesture(new Offset(100.0, 100.0), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.MoveBy(new Offset(-10.0, -40.0));
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.Up();
        tester.Pump(TimeSpan.FromSeconds(1));

        List<Type> types =
        [
            typeof(ScrollStartNotification),
            typeof(UserScrollNotification),
            typeof(ScrollUpdateNotification),
            typeof(ScrollEndNotification),
            typeof(UserScrollNotification),
        ];
        Assert.Equal(types, notificationTypes);
    }

    [Fact(DisplayName = "ScrollBar thumb drag triggers scroll start-update-end notifications")]
    public void ScrollBarThumbDragTriggersScrollStartUpdateEndNotifications()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        ScrollNotification? notification = null;

        bool HandleScrollNotification(ScrollNotification value)
        {
            if (value is ScrollStartNotification
                || value is ScrollUpdateNotification
                || value is ScrollEndNotification)
            {
                notification = value;
            }
            return true;
        }

        tester.PumpWidget(new TestWidgetsApp(home: SizedBox.Expand(child: new RawScrollbar(
            thumbVisibility: true,
            controller: scrollController,
            child: new NotificationListener<ScrollNotification>(
                onNotification: HandleScrollNotification,
                child: new SingleChildScrollView(
                    controller: scrollController,
                    child: new SizedBox(height: 1200.0)))))));

        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        Assert.Null(notification);

        TestGesture dragScrollbarGesture = tester.StartGesture(new Offset(797.0, 45.0), kind: PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        Assert.IsAssignableFrom<ScrollStartNotification>(notification);

        dragScrollbarGesture.MoveBy(new Offset(0.0, 10.0));
        tester.PumpAndSettle();
        Assert.IsAssignableFrom<ScrollUpdateNotification>(notification);
        Assert.Equal(20.0, scrollController.Offset);

        dragScrollbarGesture.MoveBy(new Offset(0.0, 10.0));
        tester.PumpAndSettle();
        Assert.IsAssignableFrom<ScrollUpdateNotification>(notification);
        Assert.Equal(40.0, scrollController.Offset);

        dragScrollbarGesture.Up();
        tester.PumpAndSettle();
        Assert.IsAssignableFrom<ScrollEndNotification>(notification);
    }
}
