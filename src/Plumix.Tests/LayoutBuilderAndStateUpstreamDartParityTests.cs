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

// Dart parity source: flutter/packages/flutter/test/widgets/layout_builder_and_state_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LayoutBuilderAndStateUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Calling setState on a widget that moves into a LayoutBuilder in the same frame")]
    public void CallingSetStateOnAWidgetThatMovesIntoALayoutBuilderInTheSameFrame()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget inner = new Wrapper(child: new StatefulWrapper(
            key: new LabeledGlobalKey<State>(null),
            child: new Container()));
        tester.PumpWidget(new FlipWidget(
            left: new LayoutBuilder(builder: (context, constraints) => inner),
            right: inner));
        StatefulWrapperState statefulWrapper = tester.State<StatefulWrapperState>(Find.ByType<StatefulWrapper>());
        Assert.True(statefulWrapper.Built);
        statefulWrapper.Built = false;

        statefulWrapper.Trigger();
        FlipStatefulWidget(tester);
        tester.Pump();
        Assert.True(statefulWrapper.Built);
        statefulWrapper.Built = false;

        statefulWrapper.Trigger();
        FlipStatefulWidget(tester);
        tester.Pump();
        Assert.True(statefulWrapper.Built);
        statefulWrapper.Built = false;

        statefulWrapper.Trigger();
        FlipStatefulWidget(tester);
        tester.Pump();
        Assert.True(statefulWrapper.Built);
        statefulWrapper.Built = false;
    }

    private sealed class StatefulWrapper : StatefulWidget
    {
        public Widget Child { get; }

        public StatefulWrapper(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new StatefulWrapperState();
    }

    private sealed class StatefulWrapperState : State<StatefulWrapper>
    {
        public bool Built { get; set; } = false;

        public void Trigger()
        {
            SetState(() => { });
        }

        public override Widget Build(BuildContext context)
        {
            Built = true;
            return Widget.Child;
        }
    }

    private sealed class Wrapper : StatelessWidget
    {
        public Widget Child { get; }

        public Wrapper(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context)
        {
            return Child;
        }
    }
}
