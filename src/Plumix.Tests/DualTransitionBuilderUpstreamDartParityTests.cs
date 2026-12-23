using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/dual_transition_builder_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DualTransitionBuilderUpstreamDartParityTests
{
    [Fact(DisplayName = "runs animations")]
    public void RunsAnimations()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromMilliseconds(300));
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new Center(child: new DualTransitionBuilder(
            animation: controller,
            forwardBuilder: (context, animation, child) => new ScaleTransition(scale: animation, child: child),
            reverseBuilder: (context, animation, child) => new FadeTransition(
                opacity: new Tween<double>(begin: 1.0, end: 0.0).Animate(animation),
                child: child),
            child: new Container(color: new Color(0xFF00FF00), height: 100.0, width: 100.0))));
        Assert.Equal(0.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        controller.Forward();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.5, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        tester.PumpAndSettle();
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        controller.Reverse();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(0.5, GetOpacity(tester));

        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(0.0, GetOpacity(tester));

        tester.PumpAndSettle();
        Assert.Equal(0.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));
    }

    [Fact(DisplayName = "keeps state")]
    public void KeepsState()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromMilliseconds(300));
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new DualTransitionBuilder(
                animation: controller,
                forwardBuilder: (context, animation, child) => new ScaleTransition(scale: animation, child: child),
                reverseBuilder: (context, animation, child) => new FadeTransition(
                    opacity: new Tween<double>(begin: 1.0, end: 0.0).Animate(animation),
                    child: child),
                child: new StatefulTestWidget(name: "Foo")))));
        State state = tester.State<State>(Find.ByType<StatefulTestWidget>());
        Assert.NotNull(state);

        controller.Forward();
        tester.Pump();
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);

        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);

        tester.PumpAndSettle();
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);

        controller.Reverse();
        tester.Pump();
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);

        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);

        tester.PumpAndSettle();
        Assert.Same(tester.State<State>(Find.ByType<StatefulTestWidget>()), state);
    }

    [Fact(DisplayName = "does not jump when interrupted - forward")]
    public void DoesNotJumpWhenInterruptedForward()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(vsync: new TestVSync(), duration: TimeSpan.FromMilliseconds(300));
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new Center(child: new DualTransitionBuilder(
            animation: controller,
            forwardBuilder: (context, animation, child) => new ScaleTransition(scale: animation, child: child),
            reverseBuilder: (context, animation, child) => new FadeTransition(
                opacity: new Tween<double>(begin: 1.0, end: 0.0).Animate(animation),
                child: child),
            child: new Container(color: new Color(0xFF00FF00), height: 100.0, width: 100.0))));
        Assert.Equal(0.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        controller.Forward();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Equal(0.5, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        controller.Reverse();
        Assert.Equal(0.5, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));
        tester.Pump();
        Assert.Equal(0.5, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        tester.Pump(TimeSpan.FromMilliseconds(75));
        Assert.Equal(0.25, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        tester.Pump(TimeSpan.FromMilliseconds(75));
        Assert.Equal(0.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        tester.PumpAndSettle();
        Assert.Equal(0.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));
    }

    [Fact(DisplayName = "does not jump when interrupted - reverse")]
    public void DoesNotJumpWhenInterruptedReverse()
    {
        using var tester = new FrameworkDartTester();
        var controller = new AnimationController(
            value: 1.0,
            vsync: new TestVSync(),
            duration: TimeSpan.FromMilliseconds(300));
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new Center(child: new DualTransitionBuilder(
            animation: controller,
            forwardBuilder: (context, animation, child) => new ScaleTransition(scale: animation, child: child),
            reverseBuilder: (context, animation, child) => new FadeTransition(
                opacity: new Tween<double>(begin: 1.0, end: 0.0).Animate(animation),
                child: child),
            child: new Container(color: new Color(0xFF00FF00), height: 100.0, width: 100.0))));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        controller.Reverse();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(150));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(0.5, GetOpacity(tester));

        controller.Forward();
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(0.5, GetOpacity(tester));
        tester.Pump();
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(0.5, GetOpacity(tester));

        tester.Pump(TimeSpan.FromMilliseconds(75));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(0.75, GetOpacity(tester));

        tester.Pump(TimeSpan.FromMilliseconds(75));
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));

        tester.PumpAndSettle();
        Assert.Equal(1.0, GetScale(tester));
        Assert.Equal(1.0, GetOpacity(tester));
    }

    private static double GetScale(FrameworkDartTester tester)
    {
        ScaleTransition scale = tester.Widget<ScaleTransition>(Find.ByType<ScaleTransition>());
        return scale.Scale.Value;
    }

    private static double GetOpacity(FrameworkDartTester tester)
    {
        FadeTransition scale = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>());
        return scale.Opacity.Value;
    }

    private sealed class StatefulTestWidget : StatefulWidget
    {
        public string Name { get; }

        public StatefulTestWidget(string name)
        {
            Name = name;
        }

        public override State CreateState() => new StatefulTestWidgetState();
    }

    private sealed class StatefulTestWidgetState : State<StatefulTestWidget>
    {
        public override Widget Build(BuildContext context)
        {
            return new Text(Widget.Name);
        }
    }
}
