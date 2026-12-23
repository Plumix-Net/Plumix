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

// Dart parity source: flutter/packages/flutter/test/widgets/disposable_build_context_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DisposableBuildContextUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "DisposableBuildContext asserts on disposed state")]
    public void DisposableBuildContextAssertsOnDisposedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TestWidgetState>(null);
        tester.PumpWidget(new TestWidget(key));

        TestWidgetState state = key.CurrentState!;
        Assert.True(state.Mounted);

        var context = new DisposableBuildContext<State>(state);
        Assert.Equal(state.Context, context.Context);

        tester.PumpWidget(new TestWidget(null));

        Assert.False(state.Mounted);

        Assert.ThrowsAny<AssertionError>(() => context.Context);

        context.Dispose();
        Assert.Null(context.Context);
        Assert.ThrowsAny<FlutterError>(() => state.Context);

        Assert.ThrowsAny<AssertionError>(() => new DisposableBuildContext<TestWidgetState>(state));
    }

    private sealed class TestWidget : StatefulWidget
    {
        public TestWidget(Key? key) : base(key: key)
        {
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        public override Widget Build(BuildContext context) => new SizedBox(height: 50.0);
    }
}
