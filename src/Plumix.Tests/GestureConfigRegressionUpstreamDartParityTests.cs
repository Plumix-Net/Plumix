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

// Dart parity source: flutter/packages/flutter/test/gestures/gesture_config_regression_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GestureConfigRegressionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Scroll Views get the same ScrollConfiguration as GestureDetectors")]
    public void ScrollViewsGetTheSameScrollConfigurationAsGestureDetectors()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.GestureSettings = new DeviceGestureSettings(4.0 / tester.View.DevicePixelRatio);

        var result = new TestResult();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new NestedScrollableCase(testResult: result)));

        // By dragging the scroll view more than the configured touch slop above but less than
        // the framework default value, we demonstrate that this causes gesture detectors
        // that do not receive the same gesture settings to fire at different times than would
        // be expected.
        Offset start = tester.GetCenter(Find.ByKey(new ValueKey<int>(1)));
        tester.TimedDragFrom(start, new Offset(0.0, 5.0), TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle();

        Assert.True(result.DragStarted);
        Assert.True(result.DragUpdate);
    }

    [Fact(DisplayName = "Scroll Views get the same ScrollConfiguration as Draggables")]
    public void ScrollViewsGetTheSameScrollConfigurationAsDraggables()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.GestureSettings = new DeviceGestureSettings(4.0 / tester.View.DevicePixelRatio);

        var result = new TestResult();

        tester.PumpWidget(new TestWidgetsApp(home: new NestedDraggableCase(testResult: result)));

        // By dragging the scroll view more than the configured touch slop above but less than
        // the framework default value, we demonstrate that this causes gesture detectors
        // that do not receive the same gesture settings to fire at different times than would
        // be expected.
        Offset start = tester.GetCenter(Find.ByKey(new ValueKey<int>(1)));
        tester.TimedDragFrom(start, new Offset(0.0, 5.0), TimeSpan.FromMilliseconds(50));
        tester.PumpAndSettle();

        Assert.True(result.DragStarted);
        Assert.True(result.DragUpdate);
        Assert.True(result.DragEnd);
    }

    private sealed class TestResult
    {
        public bool DragStarted { get; set; } = false;

        public bool DragUpdate { get; set; } = false;

        public bool DragEnd { get; set; } = false;
    }

    private sealed class NestedScrollableCase : StatelessWidget
    {
        public TestResult TestResult { get; }

        public NestedScrollableCase(TestResult testResult, Key? key = null) : base(key: key)
        {
            TestResult = testResult;
        }

        public override Widget Build(BuildContext context)
        {
            return new CustomScrollView(
                slivers:
                [
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemBuilder: (context, index) => new Container(
                            alignment: Alignment.Center,
                            child: new GestureDetector(
                                behavior: HitTestBehavior.Opaque,
                                onVerticalDragDown: details => TestResult.DragStarted = true,
                                onVerticalDragUpdate: details => TestResult.DragUpdate = true,
                                onVerticalDragEnd: _ => { },
                                child: new Text($"List Item {index}", key: new ValueKey<int>(index))))),
                ]);
        }
    }

    private sealed class NestedDraggableCase : StatelessWidget
    {
        public TestResult TestResult { get; }

        public NestedDraggableCase(TestResult testResult, Key? key = null) : base(key: key)
        {
            TestResult = testResult;
        }

        public override Widget Build(BuildContext context)
        {
            return new CustomScrollView(
                slivers:
                [
                    SliverFixedExtentList.Builder(
                        itemExtent: 50.0,
                        itemBuilder: (context, index) => new Container(
                            alignment: Alignment.Center,
                            child: new Draggable<object>(
                                key: new ValueKey<int>(index),
                                feedback: new Text("Dragging"),
                                child: new Text($"List Item {index}"),
                                onDragStarted: () => TestResult.DragStarted = true,
                                onDragUpdate: details => TestResult.DragUpdate = true,
                                onDragEnd: _ => TestResult.DragEnd = true))),
                ]);
        }
    }
}
