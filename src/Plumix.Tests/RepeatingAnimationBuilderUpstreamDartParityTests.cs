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

// Dart parity source: flutter/packages/flutter/test/widgets/repeating_animation_builder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RepeatingAnimationBuilderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RepeatingAnimationBuilder Repeats animation continuously")]
    public void RepeatsAnimationContinuously()
    {
        using FrameworkDartTester tester = CreateTester();
        List<double> values = [];
        var duration = TimeSpan.FromMilliseconds(100);

        tester.PumpWidget(new RepeatingAnimationBuilder<double>(
            duration: duration,
            animatable: new Tween<double>(begin: 0.0, end: 1.0),
            builder: (context, value, child) =>
            {
                values.Add(value);
                return new Placeholder();
            }));

        // Initial value should be 0.0.
        Assert.Equal(0.0, values[^1]);

        // Pump to a frame just before the end of the first cycle.
        tester.Pump(TimeSpan.FromMilliseconds(99));
        Assert.Equal(0.99, values[^1], 1e-10);

        // Pump past the cycle boundary (1ms to complete the cycle + 50ms into the next cycle).
        tester.Pump(TimeSpan.FromMilliseconds(51));
        Assert.Equal(0.5, values[^1], 1e-10);
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder Reverses animation when repeatMode is reverse")]
    public void ReversesAnimationWhenRepeatModeIsReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        List<double> values = [];

        tester.PumpWidget(new RepeatingAnimationBuilder<double>(
            duration: TimeSpan.FromMilliseconds(100),
            animatable: new Tween<double>(begin: 0.0, end: 1.0),
            repeatMode: RepeatMode.Reverse,
            builder: (context, value, child) =>
            {
                values.Add(value);
                return new Placeholder();
            }));

        for (int i = 0; i < 20; i++)
        {
            tester.Pump(TimeSpan.FromMilliseconds(20));
        }

        Assert.Equal(0.0, values[0]);
        Assert.True(values.Any(v => v == 1.0), "Should reach max");

        bool foundReverse = false;
        for (int i = 1; i < values.Count; i++)
        {
            if (values[i] < values[i - 1] && values[i - 1] > 0.5 && values[i] < 0.9)
            {
                foundReverse = true;
                break;
            }
        }
        Assert.True(foundReverse, "Should have reversing motion");
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder Handles pause and unpause correctly")]
    public void HandlesPauseAndUnpauseCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> values = [];
        Widget BuildWidget(bool paused)
        {
            return new RepeatingAnimationBuilder<int>(
                duration: TimeSpan.FromSeconds(1),
                animatable: new IntTween(begin: 0, end: 100),
                paused: paused,
                builder: (context, value, child) =>
                {
                    values.Add(value);
                    return new Placeholder();
                });
        }

        tester.PumpWidget(BuildWidget(paused: false));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Assert.Equal((int[])[0, 50], values);

        tester.PumpWidget(BuildWidget(paused: true));
        int pausedValue = values[^1];
        tester.Pump(TimeSpan.FromSeconds(2));
        Assert.Equal(pausedValue, values[^1]);

        tester.PumpWidget(BuildWidget(paused: false));
        tester.Pump(TimeSpan.FromMilliseconds(400));
        Assert.True(values[^1] > pausedValue);
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder Animates even when begin equals end")]
    public void AnimatesEvenWhenBeginEqualsEnd()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> values = [];
        tester.PumpWidget(new RepeatingAnimationBuilder<int>(
            duration: TimeSpan.FromSeconds(1),
            animatable: new IntTween(begin: 100, end: 100),
            builder: (context, value, child) =>
            {
                values.Add(value);
                return new Placeholder();
            }));
        Assert.Equal(100, values[^1]);

        tester.Pump(TimeSpan.FromMilliseconds(16));
        Assert.True(values.Count > 1);
        Assert.True(values.All(value => value == 100));
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder Animates when endpoints match but intermediate values change")]
    public void AnimatesWhenEndpointsMatchButIntermediateValuesChange()
    {
        using FrameworkDartTester tester = CreateTester();
        List<double> values = [];

        tester.PumpWidget(new RepeatingAnimationBuilder<double>(
            duration: TimeSpan.FromMilliseconds(120),
            animatable: new TweenSequence<double>(
                [
                    new TweenSequenceItem<double>(tween: new Tween<double>(begin: 0.0, end: 1.0), weight: 1.0),
                    new TweenSequenceItem<double>(tween: new Tween<double>(begin: 1.0, end: 0.0), weight: 1.0),
                ]),
            builder: (context, value, child) =>
            {
                values.Add(value);
                return new Placeholder();
            }));

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.True(values[^1] > 0.0);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.True(values[^1] > 0.5);

        tester.Pump(TimeSpan.FromMilliseconds(40));
        Assert.True(values[^1] < 0.6);
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder Passes child to builder correctly")]
    public void PassesChildToBuilderCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget childWidget = new Text("Child");
        Widget? receivedChild = null;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RepeatingAnimationBuilder<double>(
                duration: TimeSpan.FromSeconds(1),
                animatable: new Tween<double>(begin: 0.0, end: 1.0),
                builder: (context, value, child) =>
                {
                    receivedChild = child;
                    return child ?? new Placeholder();
                },
                child: childWidget)));

        Assert.Equal(childWidget, receivedChild);
        Finds.OneWidget(Find.Text("Child"));
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder Supports animatables without explicit begin/end")]
    public void SupportsAnimatablesWithoutExplicitBeginEnd()
    {
        using FrameworkDartTester tester = CreateTester();
        List<double> values = [];

        tester.PumpWidget(new RepeatingAnimationBuilder<double>(
            duration: TimeSpan.FromMilliseconds(100),
            animatable: new CurveTween(curve: Curves.EaseIn),
            builder: (context, value, child) =>
            {
                values.Add(value);
                return new Placeholder();
            }));

        Assert.NotEmpty(values);
        Assert.Equal(0.0, values[0]);

        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(values[^1] > 0.0);

        tester.Pump(TimeSpan.FromMilliseconds(49));
        Assert.True(values[^1] > 0.9);

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.True(values[^1] < 0.2);
    }

    [Fact(DisplayName = "RepeatingAnimationBuilder RepeatingAnimationBuilder does not crash at zero area")]
    public void RepeatingAnimationBuilderDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new RepeatingAnimationBuilder<double>(
            animatable: new CurveTween(curve: Curves.EaseIn),
            duration: TimeSpan.FromMilliseconds(100),
            builder: (_, _, _) => new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType(typeof(RepeatingAnimationBuilder<double>))));
    }
}
