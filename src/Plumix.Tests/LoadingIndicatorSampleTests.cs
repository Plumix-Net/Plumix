using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: dart_sample/lib/demos/material/loading_indicator_demo_page.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LoadingIndicatorSampleTests : UpstreamDartTestBase
{
    private static Finder PullIndicator => Find.ByWidgetPredicate(widget =>
        widget is LoadingIndicator { SemanticsLabel: "Pull to refresh" or "Refreshing" });

    [Fact]
    public void TheDemoPage_ShowsEveryVariantAndSwitchesModes()
    {
        using FrameworkDartTester tester = PumpDemo();
        Assert.Null(tester.Widget<LoadingIndicator>(Find.ByType<LoadingIndicator>().First).Value);

        tester.Tap(Find.Text("Indeterminate"));
        tester.Tap(Find.Text("Theme off"));
        tester.Tap(Find.Text("Widget off"));
        tester.Tap(Find.Text("Polygons: default"));
        tester.Pump();

        LoadingIndicator indicator = tester.Widget<LoadingIndicator>(Find.ByType<LoadingIndicator>().First);
        Assert.Equal(0.35, indicator.Value);
        Assert.Equal(3, indicator.Polygons!.Count);
        Assert.Equal(new Size(80, 80), tester.GetSize(Find.ByType<LoadingIndicator>().First));
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void PullingTheListPastTheRefreshDistance_TurnsTheIndicatorIndeterminate()
    {
        using FrameworkDartTester tester = PumpDemo();
        Assert.Equal(0.0, tester.Widget<LoadingIndicator>(PullIndicator).Value);

        TestGesture gesture = tester.CreateGesture();
        gesture.Down(tester.GetCenter(Find.ByType<ListView>()));
        for (int i = 0; i < 10; i++)
        {
            gesture.MoveBy(new Offset(0, 30));
            tester.Pump(TimeSpan.FromMilliseconds(16));
        }

        Assert.True(tester.Widget<LoadingIndicator>(PullIndicator).Value > 1.0);

        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(16));
        Assert.Null(tester.Widget<LoadingIndicator>(PullIndicator).Value);
        Assert.Null(tester.TakeException());
    }

    private static FrameworkDartTester PumpDemo()
    {
        FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = new Size(800, 1400);
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new LoadingIndicatorDemoPage())));
        return tester;
    }
}
