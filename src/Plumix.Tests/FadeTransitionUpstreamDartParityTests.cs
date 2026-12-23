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

// Dart parity source: flutter/packages/flutter/test/widgets/fade_transition_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FadeTransitionUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "FadeTransition")]
    public void FadeTransitionTest()
    {
        using FrameworkDartTester tester = CreateTester();
        DebugPrintCallback oldPrint = Print.DebugPrint;
        List<string> log = [];
        Print.DebugPrint = (message, wrapWidth) => log.Add(message!);
        WidgetsDebug.DebugPrintBuildScope = true;
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromSeconds(2));
        tester.PumpWidget(new FadeTransition(opacity: controller, child: new Placeholder()));
        Assert.Equal(2, log.Count);
        Assert.Equal("buildScope finished", log[^1]);
        tester.Pump();
        Assert.Equal(2, log.Count);
        controller.Forward();
        tester.PumpAndSettle();
        Assert.Equal(2, log.Count);
        Print.DebugPrint = oldPrint;
        WidgetsDebug.DebugPrintBuildScope = false;
    }

    [Fact(DisplayName = "No exception when calling markNeedsPaint during opacity changes")]
    public void NoExceptionWhenCallingMarkNeedsPaintDuringOpacityChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        tester.PumpWidget(new FadeTransition(opacity: controller, child: new Placeholder(key: key)));
        controller.SetValue(0.5);
        key.CurrentContext?.FindRenderObject()?.MarkNeedsPaint();
        controller.SetValue(0.0);
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "FadeTransition does not crash at zero area")]
    public void FadeTransitionDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new AnimationController(
            vsync: new TestVSync(),
            value: 1.0,
            duration: TimeSpan.FromSeconds(2));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FadeTransition(opacity: controller, child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FadeTransition>()));
    }
}
