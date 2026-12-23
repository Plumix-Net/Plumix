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

// Dart parity source: flutter/packages/flutter/test/widgets/build_context_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BuildContextUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "StatefulWidget BuildContext.mounted")]
    public void StatefulWidgetBuildContextMounted()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new TestStatefulWidget(onBuild: context => capturedContext = context));
        Assert.True(capturedContext.Mounted);
        tester.PumpWidget(new Container());
        Assert.False(capturedContext.Mounted);
    }

    [Fact(DisplayName = "StatelessWidget BuildContext.mounted")]
    public void StatelessWidgetBuildContextMounted()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new TestStatelessWidget(onBuild: context => capturedContext = context));
        Assert.True(capturedContext.Mounted);
        tester.PumpWidget(new Container());
        Assert.False(capturedContext.Mounted);
    }

    private sealed class TestStatelessWidget : StatelessWidget
    {
        public Action<BuildContext> OnBuild { get; }

        public TestStatelessWidget(Action<BuildContext> onBuild, Key? key = null) : base(key: key)
        {
            OnBuild = onBuild;
        }

        public override Widget Build(BuildContext context)
        {
            OnBuild(context);
            return new Container();
        }
    }

    private sealed class TestStatefulWidget : StatefulWidget
    {
        public Action<BuildContext> OnBuild { get; }

        public TestStatefulWidget(Action<BuildContext> onBuild, Key? key = null) : base(key: key)
        {
            OnBuild = onBuild;
        }

        public override State CreateState() => new TestStatefulWidgetState();
    }

    private sealed class TestStatefulWidgetState : State<TestStatefulWidget>
    {
        public override Widget Build(BuildContext context)
        {
            Widget.OnBuild(context);
            return new Container();
        }
    }
}
