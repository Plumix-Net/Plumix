using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/hit_testing_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class HitTestingUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "toString control test")]
    public void ToStringControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Center(child: new Text("Hello", textDirection: TextDirection.Ltr)));
        HitTestResult result = tester.HitTestOnBinding(Offset.Zero);
        DartMatchers.HasOneLineDescription(result.ToString());
        DartMatchers.HasOneLineDescription(result.Path.First().ToString());
    }

    [Fact(DisplayName = "A mouse click should only cause one hit test")]
    public void AMouseClickShouldOnlyCauseOneHitTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int hitCount = 0;
        tester.PumpWidget(new HitTestCounter(onHitTestCallback: () => hitCount += 1, child: new Container()));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<HitTestCounter>()),
            kind: PointerDeviceKind.Mouse);
        gesture.Up();

        Assert.Equal(1, hitCount);
    }

    [Fact(DisplayName = "Non-mouse events should not cause movement hit tests")]
    public void NonMouseEventsShouldNotCauseMovementHitTests()
    {
        using FrameworkDartTester tester = CreateTester();
        int hitCount = 0;
        tester.PumpWidget(new HitTestCounter(onHitTestCallback: () => hitCount += 1, child: new Container()));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<HitTestCounter>()),
            kind: PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(1.0, 1.0));
        gesture.Up();

        Assert.Equal(1, hitCount);
    }

    private sealed class HitTestCounter : SingleChildRenderObjectWidget
    {
        public Action? OnHitTestCallback { get; }

        public HitTestCounter(Widget child, Action? onHitTestCallback) : base(child: child)
        {
            OnHitTestCallback = onHitTestCallback;
        }

        public override RenderHitTestCounter CreateRenderObject(BuildContext context)
        {
            return new RenderHitTestCounter() { OnHitTestCallback = OnHitTestCallback };
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderHitTestCounter)renderObject).OnHitTestCallback = OnHitTestCallback;
        }
    }

    private sealed class RenderHitTestCounter : RenderProxyBox
    {
        public Action? OnHitTestCallback;

        protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
        {
            OnHitTestCallback?.Invoke();
            return base.HitTestChildren(result, position: position);
        }
    }
}
