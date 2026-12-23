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

// Dart parity source: flutter/packages/flutter/test/widgets/notification_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NotificationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Notification basics - toString")]
    public void NotificationBasicsToString()
    {
        using FrameworkDartTester tester = CreateTester();
        DartMatchers.HasOneLineDescription(new MyNotification().ToString());
    }

    [Fact(DisplayName = "Notification basics - cancel")]
    public void NotificationBasicsCancel()
    {
        using FrameworkDartTester tester = CreateTester();
        List<object> log = [];
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new NotificationListener<MyNotification>(
            onNotification: value =>
            {
                log.Add("a - error");
                log.Add(value);
                return true;
            },
            child: new NotificationListener<MyNotification>(
                onNotification: value =>
                {
                    log.Add("b");
                    log.Add(value);
                    return true;
                },
                child: new Container(key: key))));
        Assert.Empty(log);
        Notification notification = new MyNotification();
        notification.Dispatch(key.CurrentContext);
        Assert.Equal((object[])["b", notification], log);
    }

    [Fact(DisplayName = "Notification basics - listener null return value")]
    public void NotificationBasicsListenerNullReturnValue()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Type> log = [];
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new NotificationListener<MyNotification>(
            onNotification: value =>
            {
                log.Add(value.GetType());
                return false;
            },
            child: new NotificationListener<MyNotification>(
                onNotification: value => false,
                child: new Container(key: key))));
        new MyNotification().Dispatch(key.CurrentContext);
        Assert.Equal((Type[])[typeof(MyNotification)], log);
    }

    [Fact(DisplayName = "Notification basics - listener null return value")]
    public void NotificationBasicsListenerNullReturnValue2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Placeholder());
        var n1 = new ScrollMetricsNotification(
            metrics: new FixedScrollMetrics(
                minScrollExtent: 1.0,
                maxScrollExtent: 2.0,
                pixels: 3.0,
                viewportDimension: 4.0,
                axisDirection: AxisDirection.Down,
                devicePixelRatio: 5.0),
            context: tester.AllElements().First());
        Assert.Equal(3.0, n1.Metrics.Pixels);
        ScrollUpdateNotification n2 = n1.AsScrollUpdate();
        Assert.Equal(3.0, n2.Metrics.Pixels);
    }

    private sealed class MyNotification : Notification
    {
    }
}
