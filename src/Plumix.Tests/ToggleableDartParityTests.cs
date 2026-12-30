using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/widgets/toggleable_test.dart

[Collection(SchedulerTestCollection.Name)]
public sealed class ToggleableDartParityTests
{
    [Fact]
    public void Toggleable_ReactionAnimationDurationIsReadWhenTheStateInitializes()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new TestToggleable()));
        Assert.Equal(
            TimeSpan.FromMilliseconds(100),
            tester.State<TestToggleableState>(Find.ByType<TestToggleable>()).ReactionController.Duration);

        Key key = new ValueKey<string>("toggleable");
        tester.PumpWidget(new TestWidgetsApp(home: new TestToggleable(TimeSpan.FromMilliseconds(250), key)));
        TestToggleableState state = tester.State<TestToggleableState>(Find.ByType<TestToggleable>());
        Assert.Equal(TimeSpan.FromMilliseconds(250), state.ReactionController.Duration);

        tester.PumpWidget(new TestWidgetsApp(home: new TestToggleable(TimeSpan.FromMilliseconds(400), key)));
        Assert.Same(state, tester.State<TestToggleableState>(Find.ByType<TestToggleable>()));
        Assert.Equal(TimeSpan.FromMilliseconds(250), state.ReactionController.Duration);
    }

    [Fact]
    public void ToggleablePainter_ExistsInWidgetLayer()
    {
        var testPainter = new TestPainter();
        Assert.IsAssignableFrom<ToggleablePainter>(testPainter);
        testPainter.Dispose();
    }

    [Fact]
    public void Toggleable_CyclesThroughItsValues()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xFFFFFFFF),
            home: new TestToggleable(),
            pageRouteBuilder: (settings, builder) => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (context, _, _) => builder(context))));
        TestToggleableState state = tester.State<TestToggleableState>(Find.ByType<TestToggleable>());

        Assert.Single(Find.Text("child").Evaluate());
        Assert.True(state.Value);

        tester.Tap(Find.ByType<TestToggleable>());
        tester.PumpAndSettle();
        Assert.Null(state.Value);

        tester.Tap(Find.ByType<TestToggleable>());
        tester.PumpAndSettle();
        Assert.False(state.Value);
    }

    private sealed class TestPainter : ToggleablePainter
    {
        public override void Paint(Canvas canvas, Size size)
        {
        }
    }

    private sealed class TestToggleable(TimeSpan? reactionAnimationDuration = null, Key? key = null)
        : StatefulWidget(key)
    {
        public TimeSpan? ReactionAnimationDuration { get; } = reactionAnimationDuration;

        public override State CreateState() => new TestToggleableState();
    }

    private sealed class TestToggleableState : ToggleableState<TestToggleable>
    {
        private bool? _value = true;

        public override Action<bool?>? OnChanged => value => _value = value;

        public override bool Tristate => true;

        public override TimeSpan? ReactionAnimationDuration => Widget.ReactionAnimationDuration;

        public override bool? Value => _value;

        public override Widget Build(BuildContext context) => BuildToggleableWithChild(child: new Text("child"));
    }
}
