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

// Dart parity source: flutter/packages/flutter/test/widgets/status_transitions_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class StatusTransitionsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Status transition control test")]
    public void StatusTransitionControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didBuild = false;
        var controller = new AnimationController(duration: TimeSpan.FromSeconds(1), vsync: new TestVSync());

        tester.PumpWidget(new TestStatusTransitionWidget(
            animation: controller,
            builder: context =>
            {
                Assert.False(didBuild);
                didBuild = true;
                return new Container();
            }));

        Assert.True(didBuild);
        didBuild = false;

        controller.Forward();

        Assert.False(didBuild);
        tester.Pump();
        Assert.True(didBuild);
        didBuild = false;
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.False(didBuild);
        tester.Pump(TimeSpan.FromMilliseconds(850));
        Assert.False(didBuild);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(didBuild);
        didBuild = false;
        controller.Forward();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.False(didBuild);
        controller.Stop();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.False(didBuild);

        var anotherController = new AnimationController(duration: TimeSpan.FromSeconds(1), vsync: new TestVSync());

        tester.PumpWidget(new TestStatusTransitionWidget(
            animation: anotherController,
            builder: context =>
            {
                Assert.False(didBuild);
                didBuild = true;
                return new Container();
            }));

        Assert.True(didBuild);
        didBuild = false;
        controller.Reverse();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.False(didBuild);
        anotherController.Forward();
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(didBuild);
        didBuild = false;

        controller.Stop();
        anotherController.Stop();
    }

    private sealed class TestStatusTransitionWidget : StatusTransitionWidget
    {
        public WidgetBuilder Builder { get; }

        public TestStatusTransitionWidget(WidgetBuilder builder, Animation<double> animation,
            Key? key = null) : base(key: key, animation: animation)
        {
            Builder = builder;
        }

        public override Widget Build(BuildContext context) => Builder(context);
    }
}
