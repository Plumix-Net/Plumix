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

// Dart parity source: flutter/packages/flutter/test/widgets/size_changed_layout_notification_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SizeChangedLayoutNotificationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SizeChangedLayoutNotification test")]
    public void SizeChangedLayoutNotificationTest()
    {
        using FrameworkDartTester tester = CreateTester();
        bool notified = false;

        tester.PumpWidget(new Center(child: new NotificationListener<LayoutChangedNotification>(
            onNotification: notification => throw new Exception("Should not reach this point."),
            child: new SizeChangedLayoutNotifier(child: new SizedBox(width: 100.0, height: 100.0)))));

        tester.PumpWidget(new Center(child: new NotificationListener<LayoutChangedNotification>(
            onNotification: notification =>
            {
                Assert.IsAssignableFrom<SizeChangedLayoutNotification>(notification);
                notified = true;
                return true;
            },
            child: new SizeChangedLayoutNotifier(child: new SizedBox(width: 200.0, height: 100.0)))));

        Assert.True(notified);
    }

    [Fact(DisplayName = "SizeChangedLayoutNotifier does not crash at zero area")]
    public void SizeChangedLayoutNotifierDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizeChangedLayoutNotifier(
            child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SizeChangedLayoutNotifier>()));
    }
}
