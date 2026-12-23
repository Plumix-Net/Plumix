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

// Dart parity source: flutter/packages/flutter/test/widgets/mark_needs_build_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MarkNeedsBuildUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "setState can be called from build, initState, didChangeDependencies, and didUpdateWidget")]
    public void SetStateCanBeCalledFromBuildInitStateDidChangeDependenciesAndDidUpdateWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        // Initial build.
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new TestWidget(value: 1)));
        TestWidgetState state = tester.State<TestWidgetState>(Find.ByType<TestWidget>());
        Assert.Equal(1, state.CalledDuringBuild);
        Assert.Equal(1, state.CalledDuringInitState);
        Assert.Equal(1, state.CalledDuringDidChangeDependencies);
        Assert.Equal(0, state.CalledDuringDidUpdateWidget);

        // Update Widget.
        Widget child = null!;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: child = new TestWidget(value: 2)));
        Assert.Equal(2, state.CalledDuringBuild);
        // Increased.
        Assert.Equal(1, state.CalledDuringInitState);
        Assert.Equal(1, state.CalledDuringDidChangeDependencies);
        Assert.Equal(1, state.CalledDuringDidUpdateWidget);
        // Increased.
        // Build after state is dirty.
        state.MarkNeedsBuild();
        tester.Pump();
        Assert.Equal(3, state.CalledDuringBuild);
        // Increased.
        Assert.Equal(1, state.CalledDuringInitState);
        Assert.Equal(1, state.CalledDuringDidChangeDependencies);
        Assert.Equal(1, state.CalledDuringDidUpdateWidget);

        // Change dependency.
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: child));
        Assert.Equal(4, state.CalledDuringBuild);
        // Increased.
        Assert.Equal(1, state.CalledDuringInitState);
        Assert.Equal(2, state.CalledDuringDidChangeDependencies);
        // Increased.
        Assert.Equal(1, state.CalledDuringDidUpdateWidget);
    }

    private sealed class TestWidget : StatefulWidget
    {
        public int Value { get; }

        public TestWidget(int value, Key? key = null) : base(key: key)
        {
            Value = value;
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        public int CalledDuringBuild { get; set; } = 0;

        public int CalledDuringInitState { get; set; } = 0;

        public int CalledDuringDidChangeDependencies { get; set; } = 0;

        public int CalledDuringDidUpdateWidget { get; set; } = 0;

        public void MarkNeedsBuild()
        {
            SetState(() => { });
        }

        public override void InitState()
        {
            base.InitState();
            SetState(() => CalledDuringInitState++);
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            SetState(() => CalledDuringDidChangeDependencies++);
        }

        public override void DidUpdateWidget(TestWidget oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            SetState(() => CalledDuringDidUpdateWidget++);
        }

        public override Widget Build(BuildContext context)
        {
            SetState(() => CalledDuringBuild++);
            return SizedBox.Expand(child: new Text($"{Widget.Value}: {DartName(Directionality.Of(context))}"));
        }
    }
}
